---
title: "Производительность запросов: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Производительность запросов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Чтение MergeTree отсеивает данные последовательно: части по минимуму и максимуму ключа партиционирования, затем гранулы по разреженному первичному индексу, затем блоки по индексам пропуска. Оставшиеся гранулы читают потоки, сначала колонки `PREWHERE`, потом остальные.

Запрос выполняется конвейером процессоров, обрабатывающих блоки колонок векторно. `EXPLAIN PIPELINE` показывает ступени и степень параллелизма.

```sql
CREATE TABLE p (k UInt8) ENGINE = MergeTree ORDER BY tuple();
INSERT INTO p SELECT number % 10 FROM numbers(100000);

SELECT * FROM (EXPLAIN PIPELINE SELECT k, count() FROM p GROUP BY k SETTINGS max_threads = 2)
FORMAT TSVRaw;
```

```text
(Expression)
ExpressionTransform
  (Aggregating)
  AggregatingTransform
    (Expression)
    ExpressionTransform
      (ReadFromMergeTree)
      MergeTreeSelect(pool: ReadPoolInOrder, algorithm: InOrder) 0 → 1
```

Агрегация строит хеш-таблицу состояний в каждом потоке, затем объединяет их. При внешней агрегации промежуточные состояния пишутся на диск и сливаются по корзинам.

Индекс пропуска работает только при корреляции значения с физическим порядком. Если искомое значение встречается в каждом блоке, индекс отсеет ноль гранул, но будет читаться и проверяться.

## Справочник

### Инструменты

| Инструмент | Что показывает |
|---|---|
| `EXPLAIN` | план шагов |
| `EXPLAIN indexes = 1` | отсев по партициям и индексам |
| `EXPLAIN projections = 1` | выбор проекций |
| `EXPLAIN ESTIMATE` | части, строки, засечки к чтению |
| `EXPLAIN PIPELINE` | конвейер и потоки |
| `EXPLAIN SYNTAX` | запрос после переписывания |
| `system.query_log` | факты о выполненных запросах |
| `system.processes` | что выполняется сейчас |
| `KILL QUERY WHERE query_id = …` | прервать запрос |
| `clickhouse-benchmark` | многократный прогон с перцентилями |

### Настройки

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `max_threads` | `auto` (число ядер) | потоков на запрос |
| `max_memory_usage` | 0 | лимит памяти запроса |
| `max_bytes_ratio_before_external_group_by` | 0.5 | порог сброса агрегации |
| `max_bytes_ratio_before_external_sort` | 0.5 | порог сброса сортировки |
| `max_execution_time` | 0 | лимит времени, с |
| `max_rows_to_read` | 0 | лимит чтения |
| `optimize_move_to_prewhere` | 1 | перенос в `PREWHERE` |
| `optimize_read_in_order` | 1 | читать в порядке ключа |
| `use_skip_indexes` | 1 | использовать индексы пропуска |
| `use_query_condition_cache` | 1 | кеш условий |
| `use_query_cache` | 0 | кеш результатов |
| `force_primary_key` | 0 | ошибка, если ключ не используется |
| `force_data_skipping_indices` | пусто | ошибка, если названный индекс не используется |

### Полнотекстовый индекс

Индекс `text` — инвертированный: «слово → номера строк». Для подсчёта по одному слову 26.8 может вообще не читать колонку:

```sql
CREATE TABLE messages (id UInt64, msg String,
    INDEX msg_text msg TYPE text(tokenizer = splitByNonAlpha))
ENGINE = MergeTree ORDER BY id;
INSERT INTO messages
SELECT number, concat('user ', toString(number % 1000), ' logged in') FROM numbers(100000);

SELECT count() AS found FROM messages WHERE hasToken(msg, '777');

SELECT * FROM (EXPLAIN SELECT count() FROM messages WHERE hasToken(msg, '777'))
FORMAT TSVRaw;
```

```text
┌─found─┐
│   100 │
└───────┘
Output: count()

Aggregating
│  Keys:
│  Aggregates: count()
│  Skip merging: 0
└──ReadFromTextIndexCount (Trivial count from text index (msg_text, token = '777'))
```

## Подвохи

### Функция над колонкой ключа

```sql
CREATE TABLE f (id UInt64) ENGINE = MergeTree ORDER BY id;
INSERT INTO f SELECT number FROM numbers(1000000);

SELECT sum(rows) AS plain FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM f WHERE id = 500000);
SELECT sum(rows) AS wrapped
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM f WHERE cityHash64(id) = cityHash64(500000));
```

```text
┌─plain─┐
│  8192 │
└───────┘
┌─wrapped─┐
│ 1000000 │
└─────────┘
```

Через произвольную функцию индекс не «видит» колонку. Некоторые монотонные функции (например `toDate` над временем в ключе) он понимает, но это надо проверять через `EXPLAIN`.

### Индекс пропуска, который не пропускает

```sql
CREATE TABLE s (id UInt64, bucket UInt8, INDEX bucket_set bucket TYPE set(100) GRANULARITY 1)
ENGINE = MergeTree ORDER BY id;
INSERT INTO s SELECT number, number % 10 FROM numbers(1000000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM s WHERE bucket = 3);
```

```text
┌─rows_to_read─┐
│      1000000 │
└──────────────┘
```

Каждое из десяти значений есть в каждой грануле — отсеивать нечего.

### Кеш результатов и недетерминированные функции

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.query("SELECT count() FROM numbers(1) WHERE now() > 0", settings={"use_query_cache": 1})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
QUERY_CACHE_USED_WITH_NONDETERMINISTIC_FUNCTIONS
```

Запрос с `now()` по умолчанию вызывает ошибку, а не тихо кешируется. Передавай границу времени константой.

### Подстрока не использует индекс слов

```sql
SELECT count() AS substring FROM messages WHERE msg LIKE '%ser 7%';
SELECT count() AS token FROM messages WHERE hasToken(msg, 'ser');
```

```text
┌─substring─┐
│     11100 │
└───────────┘
┌─token─┐
│     0 │
└───────┘
```

Поиск по слову и по подстроке — разные запросы с разными результатами. `hasToken` находит только целые слова.

## Компромиссы и альтернативы

- Индексы пропуска почти не занимают места, но их польза зависит от данных и не гарантирована.
- Больше потоков ускоряют один запрос и отнимают ресурсы у остальных.
- Сброс на диск спасает запрос ценой скорости.
- Предагрегация даёт самый большой выигрыш, но отвечает только на заранее известные вопросы.

## Вопросы с собеседований

**1. С чего начать разбор медленного запроса?**

<details><summary>Ответ</summary>

С `system.query_log` (строки, байты, память) и `EXPLAIN indexes = 1`: понять, что читается и почему.

</details>

**2. Чем индекс пропуска отличается от B-дерева?**

<details><summary>Ответ</summary>

Он не указывает на строки, а позволяет исключить блоки гранул.

</details>

**3. Когда фильтр Блума ошибается?**

<details><summary>Ответ</summary>

Даёт ложноположительные ответы: блок читается зря. Ложноотрицательных нет, поэтому результат запроса верен.

</details>

**4. Что делает `PREWHERE`?**

<details><summary>Ответ</summary>

Сначала читает колонки условия и фильтрует, затем читает остальные колонки только для нужных гранул.

</details>

**5. Запрос превысил память на `GROUP BY`. Варианты?**

<details><summary>Ответ</summary>

Уменьшить число групп или колонок, включить сброс на диск, предагрегировать, группировать по префиксу ключа сортировки (`optimize_aggregation_in_order`).

</details>

**6. Почему первый запуск медленнее второго?**

<details><summary>Ответ</summary>

Данные читаются с диска; затем они в кеше страниц ОС. Влияют и кеши засечек и условий.

</details>

**7. Когда помогает `optimize_read_in_order`?**

<details><summary>Ответ</summary>

`ORDER BY` совпадает с префиксом ключа и есть `LIMIT`: можно не сортировать всё.

</details>

**8. Как найти запросы, нагружающие сервер сильнее всего?**

<details><summary>Ответ</summary>

Сгруппировать `query_log` по `normalized_query_hash` и отсортировать по сумме байт, времени или памяти.

</details>

**9. Как не дать пользователю положить сервер?**

<details><summary>Ответ</summary>

Профиль с лимитами памяти, времени и чтения; квоты; отдельные пользователи для дашбордов и разовых запросов.

</details>

**10. Что проверить после добавления индекса?**

<details><summary>Ответ</summary>

Материализован ли он, используется ли в `EXPLAIN` и сколько гранул отсеивает на настоящих данных.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Что прочитал запрос | `system.query_log` |
| Что прочтёт | `EXPLAIN ESTIMATE` |
| Какие индексы помогли | `EXPLAIN indexes = 1` |
| Редкое значение вне ключа | `ADD INDEX … TYPE bloom_filter` + `MATERIALIZE` |
| Поиск слов | `INDEX … TYPE text(tokenizer = splitByNonAlpha)` |
| Не хватает памяти | `max_bytes_before_external_group_by` |
| Прервать | `KILL QUERY WHERE query_id = …` |

## Связанные материалы

- [Колоночное хранение и кеши процессора](../../../computer-architecture/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [ClickHouse: Text indexes](https://clickhouse.com/docs/engines/table-engines/mergetree-family/textindexes)
- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: Query cache](https://clickhouse.com/docs/operations/query-cache)

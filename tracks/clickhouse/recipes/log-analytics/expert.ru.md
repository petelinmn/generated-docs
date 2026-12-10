---
title: "Аналитика логов: экспертная теория"
lang: ru
track: clickhouse
kind: recipe
doc: expert
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics, skip-index, ttl, partitioning, observability]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Аналитика логов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md) · **Время:** ~1,5 ч

Масштаб, пограничные случаи и альтернативы. Запросы выполнены на ClickHouse 26.8; часовой пояс сервера — UTC.

```sql
CREATE TABLE logs
(
    ts      DateTime64(3, 'UTC') CODEC(Delta, ZSTD(1)),
    service LowCardinality(String),
    level   LowCardinality(String),
    status  UInt16,
    ms      UInt32 CODEC(T64, ZSTD(1)),
    message String CODEC(ZSTD(3))
)
ENGINE = MergeTree
PARTITION BY toDate(ts)
ORDER BY (service, level, ts);

INSERT INTO logs
SELECT
    addSeconds(toDateTime64('2026-12-07 00:00:00', 3, 'UTC'), number),
    ['orders', 'catalog', 'auth'][number % 3 + 1],
    if(number % 97 = 0, 'warn', 'info'),
    if(number % 97 = 0, 404, 200),
    20 + number % 50,
    'ok'
FROM numbers(86400);
```

## Справочник решений

| Решение | Варианты | Рекомендация для логов |
|---|---|---|
| Ключ сортировки | поля фильтров от малого числа значений к большому, затем время | `(service, level, ts)` или `(service, toStartOfHour(ts), ts)` |
| Партиционирование | `toDate`, `toYYYYMM`, `toMonday` | день при сроке хранения до нескольких недель, месяц — при годах |
| Время | `DateTime` (секунды), `DateTime64(3)` (мс), `DateTime64(6)` | `DateTime64(3, 'UTC')` |
| Кодеки | `Delta`, `DoubleDelta`, `T64`, `Gorilla`, `ZSTD(n)`, `LZ4` (по умолчанию) | `Delta + ZSTD` для времени, `ZSTD(3)` для текста |
| Индексы пропуска | `minmax`, `set(N)`, `bloom_filter`, `tokenbf_v1`, `ngrambf_v1`, `text` | `text` для слов в сообщениях, `bloom_filter` для `trace_id` |
| Произвольные поля | `JSON`, `Map(String, String)`, отдельные колонки | `JSON` для контекста, колонки для частых фильтров |
| TTL | `DELETE`, `DELETE WHERE`, `TO DISK`/`TO VOLUME`, `RECOMPRESS`, `GROUP BY` | сроки по уровню, перенос старого на дешёвый диск |
| Сводки | материализованное представление → `AggregatingMergeTree`/`SummingMergeTree`, проекции | поминутные агрегаты для дашбордов |

## Как запрос находит нужные строки

Запрос `WHERE service = 'orders' AND level = 'error' AND ts >= … AND hasToken(message, 'timeout')` отсекает данные в четыре шага:

1. **Партиции** по `toDate(ts)` и minmax-индексу: дни вне интервала не открываются.
2. **Первичный индекс**: в каждой части отметки ключа `(service, level, ts)` хранятся для каждой гранулы (8192 строки); бинарный поиск оставляет диапазоны гранул с нужным сервисом, уровнем и временем.
3. **Индексы пропуска**: `text` проверяет оставшиеся гранулы на наличие слова.
4. **PREWHERE**: сначала читаются колонки условия, а остальные — только для подходящих строк.

Поэтому порядок колонок ключа важен: фильтр по полю, которого нет в начале ключа, не сужает диапазон по первичному индексу.

## Подвохи

### 1. Сутки в другом часовом поясе

```sql
SELECT toDate(ts) AS utc_day, toDate(ts, 'America/New_York') AS ny_day, count() AS rows
FROM logs
GROUP BY ALL
ORDER BY ALL;
```

```text
┌────utc_day─┬─────ny_day─┬──rows─┐
│ 2026-12-07 │ 2026-12-06 │ 18000 │
│ 2026-12-07 │ 2026-12-07 │ 68400 │
└────────────┴────────────┴───────┘
```

**Почему:** `toDate(ts)` берёт дату в поясе колонки (UTC), а сутки в Нью-Йорке начинаются на 5 часов позже. Отчёт «за вчера по местному времени» должен считать дату в нужном поясе явно, иначе первые часы суток попадут в предыдущий день. Партиции при этом остаются по UTC — фильтр по местной дате затронет две партиции.

### 2. Загрузка архива за полгода одним запросом

```sql
INSERT INTO logs (ts, service, level, status, ms, message)
SELECT addDays(toDateTime64('2026-06-01 00:00:00', 3, 'UTC'), number), 'orders', 'info', 200, 1, 'ok'
FROM numbers(150);
```

```text
Received exception from server (version 26.8.54):
Code: 252. DB::Exception: Received from localhost:9000. DB::Exception: Too many partitions for single INSERT block (more than 100). The limit is controlled by 'max_partitions_per_insert_block' setting. Large number of partitions is a common misconception. It will lead to severe negative performance impact, including slow server startup, slow INSERT queries and slow SELECT queries. Recommended total number of partitions for a table is under 1000..10000. Please note, that partitioning is not intended to speed up SELECT queries (ORDER BY key is sufficient to make range queries fast). Partitions are intended for data manipulation (DROP PARTITION, etc).. (TOO_MANY_PARTS)
(query: INSERT INTO logs (ts, service, level, status, ms, message)
SELECT addDays(toDateTime64('2026-06-01 00:00:00', 3, 'UTC'), number), 'orders', 'info', 200, 1, 'ok'
FROM numbers(150);)
```

**Почему:** один блок вставки попал в 150 дневных партиций, а лимит `max_partitions_per_insert_block` — 100. Каждая партиция — отдельная часть, и такая вставка создаёт сотни мелких частей. Загружайте архив кусками по дням или неделям; лимит можно поднять для разовой загрузки, но не отключать насовсем.

### 3. Слишком много частей

Каждая синхронная вставка создаёт часть в каждой затронутой партиции. При 1000 активных частей в партиции (`parts_to_delay_insert`) сервер начинает замедлять вставки, при 3000 (`parts_to_throw_insert`) — отклоняет их с `TOO_MANY_PARTS`. Сотни агентов, присылающих по десять строк, создают именно такую нагрузку. Защита — пакеты на стороне агента и асинхронные вставки (по умолчанию в 26.8).

### 4. `LowCardinality` не для всего

`LowCardinality(String)` выгоден, пока различных значений немного (до десятков тысяч). Путь с идентификаторами `/api/orders/81723` или `trace_id` превращает словарь в копию данных и замедляет вставку. Такие поля — обычный `String`, а для поиска по `trace_id` — индекс `bloom_filter`.

### 5. `FINAL` и `OPTIMIZE` в логах не нужны

Логи только дописываются, дубликаты от повторной отправки обычно допустимы. `ReplacingMergeTree` с `FINAL` на каждом запросе или регулярный `OPTIMIZE ... FINAL` переписывают терабайты ради редких дублей. Если дубли критичны, используйте идемпотентные вставки (`insert_deduplication_token`) на стороне доставки.

### 6. Старые логи исчезают сразу после загрузки

```sql
CREATE TABLE logs_ttl (ts DateTime, message String)
ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 30 DAY;

INSERT INTO logs_ttl VALUES (now() - INTERVAL 40 DAY, 'backfill'), (now() - INTERVAL 1 DAY, 'fresh');
OPTIMIZE TABLE logs_ttl FINAL;   -- the server does the same in the background within seconds

SELECT message FROM logs_ttl;
```

```text
┌─message─┐
│ fresh   │
└─────────┘
```

**Почему:** для новой части с просроченными строками сервер почти сразу назначает слияние по TTL, и строки, чей срок истёк, исчезают через секунды после «успешной» вставки. Загрузка архива старше срока хранения фактически ничего не загружает. Для разовой загрузки архива TTL временно меняют (`ALTER TABLE ... MODIFY TTL`) или грузят архив в отдельную таблицу без TTL.

## Оценка объёмов

```sql
SELECT
    formatReadableSize(sum(data_uncompressed_bytes) / sum(rows)) AS raw_per_row,
    formatReadableSize(sum(data_compressed_bytes) / sum(rows)) AS disk_per_row
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active;
```

```text
┌─raw_per_row─┬─disk_per_row─┐
│ 26.01 B     │ 0.33 B       │
└─────────────┴──────────────┘
```

Расчёт для продакшена делают на своих данных: загружают час реальных логов и берут `disk_per_row`. Например, 2 млрд строк в сутки по 25 байт на диске — около 50 ГБ в сутки и 1,5 ТБ за 30 дней на одну реплику. Синтетические логи здесь сжимаются намного лучше реальных.

## Компромиссы и альтернативы

| Система | Сильные стороны | Слабые стороны |
|---|---|---|
| ClickHouse | агрегаты по миллиардам строк за секунды, сжатие 10–20×, SQL | полнотекстовый поиск проще, чем в поисковых движках; нет релевантности |
| [OpenSearch](../../../opensearch/recipes/log-analytics/overview.ru.md) | полнотекстовый поиск с релевантностью, Dashboards | индексы занимают больше места, агрегаты по огромным объёмам дороже |
| Grafana Loki | дешёвое хранение, индексируются только метки | поиск по тексту — полный перебор потоков; слабая аналитика |
| Объектное хранилище (S3) + Parquet | самый дешёвый архив | нет быстрых запросов; читать через ClickHouse `s3()` или движки озера данных |

Частая схема: горячие данные в ClickHouse на SSD, старше N дней — `TTL ... TO VOLUME 'cold'` на HDD или S3-диск.

## Вопросы с собеседований

<details><summary>1. Почему ключ сортировки логов начинают с сервиса, а не со времени?</summary>

Почти все запросы фильтруют по сервису (и уровню), а время — диапазон. С `(service, ts)` первичный индекс сразу сужает чтение до диапазона одного сервиса; с `(ts, service)` фильтр по сервису внутри интервала почти не помогает. Кроме того, строки одного сервиса похожи и лучше сжимаются.

</details>

<details><summary>2. Зачем партиции, если есть первичный индекс?</summary>

Для управления данными: удалить или перенести день целиком (`DROP PARTITION`, TTL на уровне частей). Для ускорения запросов достаточно ключа сортировки; мелкие партиции вредят.

</details>

<details><summary>3. Как удалять логи старше 30 дней?</summary>

`TTL ts + INTERVAL 30 DAY` в таблице или `DROP PARTITION` по расписанию. Не `DELETE`: построчное удаление переписывает части.

</details>

<details><summary>4. Как хранить `info` неделю, а ошибки — месяц?</summary>

Два правила TTL: `ts + INTERVAL 7 DAY DELETE WHERE level IN ('debug', 'info'), ts + INTERVAL 30 DAY`.

</details>

<details><summary>5. Как ускорить поиск слова в сообщениях?</summary>

Индекс `text` по колонке сообщения и `hasToken`/`hasAnyTokens`. До его появления использовали `tokenbf_v1` (блум-фильтр токенов) — он даёт ложные срабатывания и требует подбора размеров.

</details>

<details><summary>6. Почему дашборд по сырым логам тормозит и что делать?</summary>

Каждое обновление сканирует миллиарды строк. Нужна сводная таблица: материализованное представление складывает поминутные `-State`-агрегаты в `AggregatingMergeTree`, а дашборд читает их через `-Merge`.

</details>

<details><summary>7. Материализованное представление создали, а в сводной таблице нет вчерашних данных. Почему?</summary>

Представление обрабатывает только новые вставки. Историю переносят вручную `INSERT ... SELECT` из исходной таблицы.

</details>

<details><summary>8. Что будет, если 500 агентов шлют по 10 строк в секунду?</summary>

Без буферизации — тысячи мелких частей и `TOO_MANY_PARTS`. Решения: пакеты в агенте, асинхронные вставки (по умолчанию в 26.8), промежуточная Kafka.

</details>

<details><summary>9. Как хранить произвольный контекст запроса?</summary>

Колонка `JSON`: каждый путь хранится отдельной подколонкой с выведенным типом, `max_dynamic_paths` ограничивает их число. Частые фильтры выносят в обычные колонки.

</details>

<details><summary>10. Ловушка: отчёт за сутки по местному времени не сходится с UTC. Почему?</summary>

`toDate(ts)` считает дату в поясе колонки. Для местных суток нужно `toDate(ts, 'Europe/…')`, и такой фильтр затронет две UTC-партиции.

</details>

<details><summary>11. Когда выбрать OpenSearch вместо ClickHouse для логов?</summary>

Когда главное — полнотекстовый поиск с релевантностью и разбор инцидентов по тексту. Когда главное — агрегаты, метрики из логов и долгое дешёвое хранение, — ClickHouse.

</details>

<details><summary>12. Как оценить, сколько места займут логи?</summary>

Загрузить репрезентативный объём реальных логов, взять `data_compressed_bytes / rows` из `system.parts` и умножить на поток строк, срок хранения и число реплик.

</details>

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [03 · MergeTree и первичный ключ](../../modules/03-mergetree-and-primary-key/overview.ru.md); [09 · Партиционирование, TTL и хранение](../../modules/09-partitioning-ttl-and-storage/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).
- [OpenSearch: аналитика логов](../../../opensearch/recipes/log-analytics/overview.ru.md).

## Источники

- [Choosing a primary key](https://clickhouse.com/docs/best-practices/choosing-a-primary-key)
- [Choosing a partitioning key](https://clickhouse.com/docs/best-practices/choosing-a-partitioning-key)
- [Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [max_partitions_per_insert_block](https://clickhouse.com/docs/operations/settings/settings#max_partitions_per_insert_block)
- [MergeTree settings: parts_to_throw_insert](https://clickhouse.com/docs/operations/settings/merge-tree-settings#parts_to_throw_insert)

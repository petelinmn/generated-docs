---
title: "Загрузка данных: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Загрузка данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Путь вставки: разбор данных в блоки → применение выражений по умолчанию → разбиение по партициям → сортировка по ключу → сжатие и запись временной части → атомарное переименование в активную → передача блока зависимым материализованным представлениям. Мелкие блоки перед записью склеиваются до `min_insert_block_size_rows` или `min_insert_block_size_bytes`.

Хеш блока считается от его содержимого после разбора. Хеши хранятся в окне последних блоков: в Keeper для реплицируемых таблиц, на диске таблицы — для обычных. Повтор после выхода хеша из окна запишется снова.

## Справочник

### Настройки вставки по умолчанию

| Настройка | Значение | Смысл |
|---|---|---|
| `async_insert` | 1 | буферизация на сервере |
| `wait_for_async_insert` | 1 | ждать записи |
| `async_insert_max_data_size` | 10 485 760 | порог сброса по объёму |
| `async_insert_max_query_number` | 450 | порог по числу запросов |
| `async_insert_busy_timeout_min_ms` / `max_ms` | 50 / 200 | адаптивный таймаут |
| `max_insert_block_size` | 1 048 449 | строк в блоке при разборе |
| `min_insert_block_size_rows` | 1 048 449 | склейка мелких блоков |
| `deduplicate_insert` | `enable` | дедупликация вставок |
| `input_format_skip_unknown_fields` | 1 | пропуск лишних полей |
| `input_format_null_as_default` | 1 | `null` → значение по умолчанию |
| `input_format_allow_errors_num` | 0 | допустимое число битых строк |
| `date_time_input_format` | `best_effort` | разбор разных записей времени |

### Откуда брать данные

| Источник | Как |
|---|---|
| Файл на сервере | `file('path', format)` |
| URL | `url('http://…', format)` |
| Объектное хранилище | `s3(…)`, `azureBlobStorage(…)` |
| Другая СУБД | `postgresql(…)`, `mysql(…)` |
| Другой ClickHouse | `remote(…)` |
| Kafka | движок `Kafka` и материализованное представление, коннекторы |

## Подвохи

### insert_deduplicate = 0 больше не отключает

Во многих инструкциях дедупликацию отключают так. В 26.8 действует настройка `deduplicate_insert`, которая главнее старой:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
for settings in [{"insert_deduplicate": 0}, {"deduplicate_insert": "disable"}]:
    client.command("CREATE OR REPLACE TABLE demo_off (x UInt8) ENGINE = MergeTree "
                   "ORDER BY x SETTINGS non_replicated_deduplication_window = 100")
    client.insert("demo_off", [[1]], column_names=["x"], settings=settings)
    client.insert("demo_off", [[1]], column_names=["x"], settings=settings)
    print(settings, client.query("SELECT count() FROM demo_off").result_rows[0][0])
```

```text
{'insert_deduplicate': 0} 1
{'deduplicate_insert': 'disable'} 2
```

Старая настройка учитывается, только если `deduplicate_insert = 'backward_compatible_choice'`. Это важно, когда одинаковые пакеты — настоящие разные события: без отключения они пропадут.

### Колонки INSERT SELECT идут по позиции

```sql
CREATE TABLE people (first String, last String) ENGINE = MergeTree ORDER BY last;
INSERT INTO people SELECT 'Smith' AS last, 'Ann' AS first;
SELECT first, last FROM people;
```

```text
┌─first─┬─last─┐
│ Smith │ Ann  │
└───────┴──────┘
```

Псевдонимы не участвуют в сопоставлении. Перечисляй колонки: `INSERT INTO people (last, first) SELECT …`.

### Повтор после другой вставки всё ещё отбрасывается

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_window (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

for value in [1, 2, 1]:
    client.insert("demo_window", [[value]], column_names=["x"])
print(client.query("SELECT count() FROM demo_window").result_rows[0][0])
```

```text
2
```

Сравнение идёт со всеми блоками окна, а не только с предыдущим. Для потока одинаковых событий нужны различающие поля (время, идентификатор).

## Компромиссы и альтернативы

- Крупные пакеты эффективнее, но дольше накапливаются: растёт задержка до появления данных.
- Асинхронные вставки переносят пакетирование на сервер ценой памяти и задержки ответа.
- Окно дедупликации защищает от повторов, но может отбросить настоящие одинаковые данные.
- Строгий разбор ловит ошибки раньше, снисходительный не останавливает поток из-за одной строки.

## Вопросы с собеседований

**1. Какого размера должны быть пакеты?**

<details><summary>Ответ</summary>

Не меньше тысячи строк, обычно 10 000–100 000 и больше.

</details>

**2. Когда сбрасывается буфер асинхронной вставки?**

<details><summary>Ответ</summary>

По объёму (10 МиБ), числу запросов (450) или адаптивному таймауту 50–200 мс.

</details>

**3. Чем опасен `wait_for_async_insert = 0`?**

<details><summary>Ответ</summary>

Клиент получает успех до записи и не узнаёт об ошибках; при падении сервера буфер теряется.

</details>

**4. Атомарен ли `INSERT`?**

<details><summary>Ответ</summary>

Атомарен блок в пределах партиции. Многоблочная вставка может записаться частично.

</details>

**5. Как работает дедупликация вставок?**

<details><summary>Ответ</summary>

Сервер хранит хеши (или токены) последних блоков и отбрасывает совпадающий. Для `Replicated` включена, для обычного `MergeTree` требует окна.

</details>

**6. Зачем `insert_deduplication_token`?**

<details><summary>Ответ</summary>

Задать идентичность пакета самому, не завися от точного содержимого и разбиения.

</details>

**7. Что будет с неизвестным полем в `JSONEachRow`?**

<details><summary>Ответ</summary>

По умолчанию оно пропускается без ошибки.

</details>

**8. Как загрузить файл с несколькими битыми строками?**

<details><summary>Ответ</summary>

Задать `input_format_allow_errors_num` или `_ratio` и проверить, сколько строк пропущено.

</details>

**9. Как сделать перенос истории повторяемым?**

<details><summary>Ответ</summary>

Грузить порцию в пустую временную таблицу, проверять и подключать партицию; при ошибке очищать и повторять.

</details>

**10. Что происходит с частями при многих партициях в пакете?**

<details><summary>Ответ</summary>

Создаётся по части на каждую партицию; свыше 100 партиций в блоке вставка отклоняется.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Защита от повтора | `non_replicated_deduplication_window` + `insert_deduplication_token` |
| Отключить дедупликацию | `deduplicate_insert = 'disable'` |
| Строгий JSON | `input_format_skip_unknown_fields = 0` |
| Допустить битые строки | `input_format_allow_errors_num = N` |
| Сбросить буфер | `SYSTEM FLUSH ASYNC INSERT QUEUE` |
| Ошибки асинхронных вставок | `system.asynchronous_insert_log` |

## Связанные материалы

- [Материализованные представления](../06-materialized-views-and-projections/overview.ru.md) — что происходит с блоком дальше
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Deduplicating inserts on retries](https://clickhouse.com/docs/guides/developer/deduplicating-inserts-on-retries)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: file table function](https://clickhouse.com/docs/sql-reference/table-functions/file)

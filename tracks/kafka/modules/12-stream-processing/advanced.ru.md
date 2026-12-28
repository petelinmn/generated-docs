---
title: "Потоковая обработка: продвинутая теория"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Потоковая обработка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Окна и опоздавшие события

```python
SECOND = 1000
produce("clicks", [("ann", {"n": 1}, 1_000 * SECOND), ("ann", {"n": 1}, 1_004 * SECOND),
                   ("ann", {"n": 1}, 1_012 * SECOND), ("ann", {"n": 1}, 1_007 * SECOND),   # arrives late
                   ("ann", {"n": 1}, 1_031 * SECOND), ("ann", {"n": 1}, 1_002 * SECOND)])  # arrives very late

size, grace = 10 * SECOND, 5 * SECOND
windows, stream_time, dropped = {}, 0, []
for key, _, ts in read_all("clicks"):
    stream_time = max(stream_time, ts)
    start = ts - ts % size
    if start + size + grace <= stream_time:
        dropped.append(ts // SECOND)
        continue
    windows[start // SECOND] = windows.get(start // SECOND, 0) + 1

print("tumbling windows:", dict(sorted(windows.items())))
print("dropped as too late:", dropped)
```

```text
tumbling windows: {1000: 3, 1010: 1, 1030: 1}
dropped as too late: [1002]
```

Окно определяется временем события из записи. Событие 1007 пришло после 1012, но уложилось в grace-период; 1002 пришло, когда время потока уже 1031, и отброшено. Больший grace — точнее результат, но позже он окончателен.

## Виды окон

```python
times = [1000, 1004, 1007, 1012, 1031]

hopping = {}                                    # size 10 s, advance 5 s
for t in times:
    for start in range(t - t % 5 - 5, t - t % 5 + 1, 5):
        hopping[start] = hopping.get(start, 0) + 1
print("hopping:", dict(sorted(hopping.items())))

sessions = []                                   # a gap of more than 6 s starts a new session
for t in times:
    if sessions and t - sessions[-1][1] <= 6:
        sessions[-1][1] = t
        sessions[-1][2] += 1
    else:
        sessions.append([t, t, 1])
print("sessions:", [tuple(s) for s in sessions])
```

```text
hopping: {995: 2, 1000: 3, 1005: 2, 1010: 1, 1025: 1, 1030: 1}
sessions: [(1000, 1012, 4), (1031, 1031, 1)]
```

| Окно | Особенность |
|---|---|
| Tumbling | фиксированный размер, без пересечений |
| Hopping | фиксированный размер, шаг меньше размера: событие попадает в несколько окон |
| Sliding | определяется разницей времён самих событий |
| Session | растёт, пока паузы меньше порога |

## Поток и таблица

```python
produce("customers", [("ann", {"city": "Riga"}), ("bob", {"city": "Oslo"}), ("ann", {"city": "Bern"})])

table = {key: value for key, value, _ in read_all("customers")}   # the latest value per key
for key, order, _ in read_all("orders"):
    print(key, order["total"], table.get(key, {}).get("city"))
```

```text
ann 40 Bern
bob 900 Oslo
ann 700 Bern
```

Таблица — это последнее значение по каждому ключу; сжатая (compacted) тема хранит именно это. Соединение берёт город на момент обработки: исторические заказы получат новый адрес.

Для соединения партиционированных потоков темы должны иметь одинаковое число партиций и один способ выбора партиции по ключу. Иначе Kafka Streams перераспределяет данные через repartition-тему, а `GlobalKTable` копирует всю таблицу на каждый экземпляр.

## Внутренние темы

После запуска WordCount в кластере появились темы:

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --list
streams-plaintext-input
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition
streams-wordcount-output
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --describe --entity-type topics --entity-name streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog
cleanup.policy=compact
```

`changelog` — журнал локального хранилища состояния: после сбоя другой экземпляр восстанавливает счётчики из него. Она сжимается, чтобы не расти бесконечно. `repartition` появилась из-за `groupBy`, меняющего ключ. Имя группы совпадает с `application.id`:

```console
$ kafka-groups.sh --bootstrap-server localhost:9092 --list
GROUP                  TYPE                   PROTOCOL              
streams-wordcount      Classic                consumer               
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- модуль 13 дорожной карты (Внутреннее устройство)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)

## Источники

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)

---
title: "Производительность: продвинутый уровень"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Производительность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md) (та же заготовка). Код запускался на Apache Kafka 4.3.1 с `confluent-kafka` 2.16.2.

## Сжатие

Производитель сжимает **пакет целиком**; брокер проверяет его (распаковывая), но **хранит сжатым** и отдаёт потребителям тоже сжатым (документация). Поддерживаются `gzip`, `snappy`, `lz4` и `zstd`. Опыт: 50 000 записей по 1 КБ, смесь повторяющегося текста и случайных значений:
```python
N = 50_000
raw = N * 1000
codecs = ("none", "gzip", "snappy", "lz4", "zstd")
for codec in codecs:
    fresh(f"perf-{codec}", 3)
seconds = compare(lambda cfg: send(f"perf-{cfg['compression.type']}", N, **cfg, **{"linger.ms": 20})[0],
                  {c: {"compression.type": c} for c in codecs}, reps=3)
for codec in codecs:
    stored = topic_bytes(f"perf-{codec}") / 3                  # three runs wrote into each topic
    print(f"{codec:<7} {rate(N, seconds[codec]):<26} stored {stored / 1e6:5.1f} MB  ({stored / raw:.0%} of the {raw / 1e6:.0f} MB sent)")
```

```text
none    312,386 msg/s = 312 MB/s   stored  50.5 MB  (101% of the 50 MB sent)
gzip    54,511 msg/s = 55 MB/s     stored  14.3 MB  (29% of the 50 MB sent)
snappy  303,029 msg/s = 303 MB/s   stored  24.1 MB  (48% of the 50 MB sent)
lz4     428,410 msg/s = 428 MB/s   stored  22.7 MB  (45% of the 50 MB sent)
zstd    205,083 msg/s = 205 MB/s   stored  12.9 MB  (26% of the 50 MB sent)
```

- **Размер на диске** — устойчивый результат: gzip и zstd оставили 29 и 26 %, lz4 и snappy — 45 и 48 %; без сжатия на диске чуть больше отправленного (служебные поля).
- **Цена в процессоре** — gzip в пять раз медленнее без сжатия (55 против 312 тыс. записей/с) во всех запусках; zstd заметно быстрее gzip и сжимает лучше lz4, а lz4 и snappy почти не замедляют производителя. Скорости остальных кодеков между запусками колебались.
- Эффект зависит от данных: на уже сжатых или случайных данных выигрыша не будет, на повторяющемся JSON он велик.
- Уровень задают `compression.level` (librdkafka) и `compression.gzip.level`, `compression.lz4.level`, `compression.zstd.level` (Java, по умолчанию −1 / 9 / 3).
- Сжатие брокером (`compression.type` темы или брокера) по умолчанию равно `producer`: сохраняется кодек производителя. Если кодек темы другой, брокер перепаковывает пакеты и тратит процессор.

## Число партиций

Опыт: те же записи в темы с 1, 3 и 12 партициями:
```python
N = 100_000
for parts in (1, 3, 12):
    fresh(f"perf-p{parts}", parts)
seconds = compare(lambda cfg: send(f"perf-p{cfg['parts']}", N, **{"linger.ms": 20})[0],
                  {parts: {"parts": parts} for parts in (1, 3, 12)})
for parts, s in seconds.items():
    print(f"{parts:>2} partitions  {rate(N, s)}")
```

```text
 1 partitions  425,999 msg/s = 426 MB/s
 3 partitions  375,550 msg/s = 376 MB/s
12 partitions  386,480 msg/s = 386 MB/s
```

Партиции не ускорили запись: клиент Python и один локальный брокер упираются не в них. Это не значит, что партиции бесполезны: они дают **параллелизм** потребителей (одна партиция — один потребитель группы, [модуль 03](../03-consumers-and-groups/basics.ru.md)) и распределяют нагрузку по брокерам и дискам в кластере. Каждая партиция стоит файловых дескрипторов и памяти брокера (по документации, минимум две области `mmap` на партицию), поэтому число партиций не наращивают без нужды.

## Выборка потребителя

Опыт: чтение 190 000 записей разными настройками выборки (чередование, лучший из пяти):
```python
def consume(topic, n, **config):
    c = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": f"g-{time.time_ns()}", "auto.offset.reset": "earliest",
                  "enable.auto.commit": False, **config})
    c.subscribe([topic])
    got, start, idle = 0, None, 0
    while got < n and idle < 30:
        batch = c.consume(500, timeout=1.0)
        if not batch:
            idle += 1                                       # the group join can take a few seconds
            continue
        if start is None:
            start = time.perf_counter()                     # skip the join and the first fetch
        got += sum(1 for m in batch if not m.error())
    seconds = time.perf_counter() - start
    c.close()
    return got, seconds

fresh("perf-read", 3)
send("perf-read", 200_000, **{"linger.ms": 20})
configs = {"defaults": {},
           "fetch.min.bytes=1 MB": {"fetch.min.bytes": 1_000_000},
           "fetch.min.bytes=1 MB, wait 100 ms": {"fetch.min.bytes": 1_000_000, "fetch.wait.max.ms": 100},
           "max.partition.fetch.bytes=64 KB": {"max.partition.fetch.bytes": 65_536}}
for label, seconds in compare(lambda cfg: consume("perf-read", 190_000, **cfg)[1], configs).items():
    print(f"{label:<36} {rate(190_000, seconds)}")
```

```text
defaults                             793,084 msg/s = 793 MB/s
fetch.min.bytes=1 MB                 830,156 msg/s = 830 MB/s
fetch.min.bytes=1 MB, wait 100 ms    840,117 msg/s = 840 MB/s
max.partition.fetch.bytes=64 KB      784,225 msg/s = 784 MB/s
```

Все четыре настройки в пределах шума: чтение быстрее записи (≈800 тыс. записей/с), а данные лежат в страничном кэше брокера и приходят по локальной сети. Настройки `fetch.min.bytes` и `fetch.wait.max.ms` (в Java — `fetch.max.wait.ms`) управляют тем же компромиссом, что `linger.ms`: брокер ждёт, пока накопится нужный объём, ценой задержки; они важны на медленной сети и при редких записях. Значения по умолчанию в librdkafka: `fetch.min.bytes` 1, `fetch.wait.max.ms` 500, `fetch.message.max.bytes` (псевдоним `max.partition.fetch.bytes`) 1 МиБ.

## Утилиты для замера

В образе есть `kafka-producer-perf-test.sh` и `kafka-consumer-perf-test.sh`: они работают на Java и нагружают брокер сильнее клиента Python:
```python
out = kafka("kafka-producer-perf-test.sh", "--topic", "perf", "--num-records", "200000", "--record-size", "1000",
            "--throughput", "-1", "--producer-props", "bootstrap.servers=localhost:9092", "linger.ms=20")
print(out.splitlines()[-1])
print(kafka("kafka-consumer-perf-test.sh", "--topic", "perf", "--messages", "200000", "--group", "perf-tool").splitlines()[-2:])
```

```text
200000 records sent, 131752.305665 records/sec (125.65 MB/sec), 150.51 ms avg latency, 269.00 ms max latency, 152 ms 50th, 174 ms 95th, 184 ms 99th, 186 ms 99.9th.
['start.time, end.time, data.consumed.in.MB, MB.sec, data.consumed.in.nMsg, nMsg.sec, rebalance.time.ms, fetch.time.ms, fetch.MB.sec, fetch.nMsg.sec', '2026-12-02 13:41:48:621, 2026-12-02 13:41:52:417, 190.7959, 50.2624, 200064, 52703.8988, 3309, 487, 391.7780, 410809.0349']
```

Производитель: 131 тыс. записей/с и средняя задержка 150 мс (она включает ожидание пакета). Потребитель печатает две пары чисел: общую скорость, в которую входит перебалансировка (3309 мс), и скорость чтения после неё — `fetch.MB.sec` 392 МБ/с, `fetch.nMsg.sec` 410 тыс. записей/с. Сравнивать нужно вторую пару.

## Брокер: потоки, диск, память

Настройки по умолчанию, которые чаще всего трогают (документация 4.3): `num.network.threads` 3 (на каждый слушатель), `num.io.threads` 8, `num.replica.fetchers` 1. Не настраивайте `log.flush.*`: документация советует настройки по умолчанию, при которых Kafka не вызывает `fsync` сама, а полагается на репликацию и ОС. Брокер читает с диска через страничный кэш ОС, поэтому свободная память важна не меньше кучи JVM. Простой потоков запросов и сети ниже 0,3 ([модуль 09](../09-monitoring/advanced.ru.md#метрики-брокера-по-jmx)) говорит о нехватке потоков.

## Лучшие практики

- Измеряйте на целевом железе, повторяйте замеры, сравнивайте по кругу.
- Включайте пакетирование (`linger.ms` 5–50) и сжатие `lz4` или `zstd` для крупных однотипных записей.
- Не переносите значения по умолчанию между клиентами: у Java и librdkafka они разные.
- Число партиций выбирайте от параллелизма потребителей и пропускной способности, а не «с запасом».
- Память брокера — на кучу и на страничный кэш; диски — быстрые, файловая система XFS (документация).
- Мониторьте простой потоков, задержки запросов и lag ([модуль 09](../09-monitoring/basics.ru.md)).

## Частые ошибки

- ❌ Выводить скорость брокера из скорости клиента Python → ✅ нагрузочные утилиты Java или несколько клиентов.
- ❌ `compression.type=gzip` на горячем пути без измерения → ✅ lz4 или zstd, замер процессора.
- ❌ Ждать выигрыша от партиций на одном потребителе → ✅ партиции дают параллелизм только с несколькими потребителями.
- ❌ Тонкая настройка `fetch.*` без замеров → ✅ значения по умолчанию подходят, пока замер не покажет иное.
- ❌ Менять `log.flush.*` → ✅ оставить значения по умолчанию.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [04 · Темы, хранение и компактация](../04-topics-and-retention/basics.ru.md) — сегменты и размер на диске
- Следующий модуль: [11 · Безопасность](../11-security/overview.ru.md)

## Источники

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Consumer configs](https://kafka.apache.org/43/configuration/consumer-configs/)
- [Apache Kafka: Hardware and OS](https://kafka.apache.org/43/operations/hardware-and-os/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)

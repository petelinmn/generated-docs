---
title: "Производительность: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Производительность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Производители](../02-producers/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Один брокер Apache Kafka 4.3.1 в Docker (`apache/kafka:4.3.1`, контейнер `kafka`) и `confluent-kafka` 2.16.2 (librdkafka 2.16.0) на той же машине (Docker Desktop под Windows); выводы скопированы из запусков. **Абсолютные цифры не переносятся на ваше железо:** брокер и клиент делят машину, клиент — один процесс Python, который сам упирается в предел около 300–400 тыс. записей в секунду. Полезны **соотношения**, и далеко не все: скорость одной и той же настройки менялась вдвое между запусками, пока на машине работали посторонние контейнеры. Поэтому сравнения ниже делаются так: настройки запускаются по кругу, из пяти замеров берётся лучший. Общая заготовка:
```python
import json, random, subprocess, threading, time
from confluent_kafka import Consumer, Producer
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

def kafka(tool, *args):
    """Run a Kafka CLI tool inside the container and return its output."""
    cmd = ["docker", "exec", "kafka", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9092", *args]
    r = subprocess.run(cmd, capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def fresh(topic, partitions=3, **config):
    if topic in admin.list_topics().topics:
        admin.delete_topics([topic])[topic].result()
        time.sleep(1)
    admin.create_topics([NewTopic(topic, partitions, 1, config=config)])[topic].result()
    time.sleep(1)

random.seed(7)
def record(i):
    """A JSON-like record of about 1 KB: realistic, compressible text."""
    body = {"id": i, "user": f"user-{random.randint(1, 5000)}", "event": random.choice(["view", "click", "buy"]),
            "path": f"/shop/item/{random.randint(1, 900)}", "ua": "Mozilla/5.0 (X11; Linux x86_64)",
            "session": "%032x" % random.getrandbits(128), "trace": "%0400x" % random.getrandbits(1600),
            "note": "customer viewed the product page and added it to the basket " * 6}
    return json.dumps(body).encode()[:1000].ljust(1000, b" ")

PAYLOAD = [record(i) for i in range(2000)]               # reused, so generation costs nothing

def topic_bytes(topic):
    """Bytes the broker stored for a topic (kafka-log-dirs)."""
    out = kafka("kafka-log-dirs.sh", "--describe", "--topic-list", topic)
    data = json.loads(out[out.index("{"):])
    return sum(p["size"] for d in data["brokers"][0]["logDirs"] for p in d["partitions"])

def send(topic, n, **config):
    """Produce n records, wait for every delivery report, return (seconds, errors)."""
    errors = []
    p = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    start = time.perf_counter()
    for i in range(n):
        while True:
            try:
                p.produce(topic, PAYLOAD[i % len(PAYLOAD)], on_delivery=lambda err, msg: errors.append(err) if err else None)
                break
            except BufferError:
                p.poll(0.01)
        if i % 1000 == 0:
            p.poll(0)
    p.flush()
    return time.perf_counter() - start, len(errors)

def compare(measure, configs, reps=5):
    """Run every configuration `reps` times in turn and keep the best run of each.

    One run on a laptop is too noisy to compare; interleaving cancels slow drift."""
    best = {label: float("inf") for label in configs}
    for _ in range(reps):
        for label, cfg in configs.items():
            best[label] = min(best[label], measure(cfg))
    return best

def rate(n, seconds):
    return f"{n / seconds:,.0f} msg/s = {n * 1000 / seconds / 1e6:.0f} MB/s"
```

## Из чего складывается скорость записи

Производитель не отправляет записи по одной. Метод `produce` кладёт запись в очередь, а фоновый поток собирает записи одной партиции в **пакет** (batch) и отправляет его одним запросом. Пакет закрывается, когда набрался нужный размер (`batch.size`, `batch.num.messages`) или истекло время ожидания `linger.ms`. Пакет — единица всего: сжатия, записи в журнал, репликации и чтения.

| Что | Влияние |
|---|---|
| `linger.ms` | сколько ждать, пока наберётся пакет: больше — крупнее пакеты и выше задержка |
| `batch.size`, `batch.num.messages` | предел размера пакета |
| `compression.type` | сжатие пакета: меньше сети и диска, больше процессора |
| `acks` | сколько реплик подтверждают запись ([модуль 07](../07-replication-and-availability/basics.ru.md)) |
| число партиций | параллелизм записи и чтения |

## Пакетирование

Опыт: 50 000 записей по 1 КБ, четыре настройки по кругу:
```python
N = 50_000
fresh("perf")
send("perf", 20_000)                                        # warm-up
configs = {"defaults": {}, "linger.ms=0": {"linger.ms": 0}, "linger.ms=50": {"linger.ms": 50},
           "no batching (1 record per batch)": {"batch.num.messages": 1, "linger.ms": 0}}
for label, seconds in compare(lambda cfg: send("perf", N, **cfg)[0], configs).items():
    print(f"{label:<32} {rate(N, seconds)}")
```

```text
defaults                         295,400 msg/s = 295 MB/s
linger.ms=0                      231,353 msg/s = 231 MB/s
linger.ms=50                     297,363 msg/s = 297 MB/s
no batching (1 record per batch) 8,217 msg/s = 8 MB/s
```

- **Без пакетирования** (одна запись на пакет) скорость упала в 35 раз: каждая запись платит за отдельный запрос.
- Разница между `linger.ms` 0, 5 (по умолчанию) и 50 на этом стенде **в пределах шума**: клиент Python не успевает набрать нагрузку, при которой ожидание пакета что-то меняет. На быстром клиенте и сети эффект появляется раньше.
- Не принимайте решение по таким цифрам: сначала измерьте на своей нагрузке.

## Значения по умолчанию у разных клиентов

Настройки по умолчанию в Java-клиенте и в librdkafka (на нём построен `confluent-kafka`) **различаются**:

| Настройка | Java-клиент 4.3 | librdkafka (confluent-kafka) |
|---|---|---|
| `linger.ms` | 5 (раньше 0, изменено в 4.0) | 5 |
| размер пакета | `batch.size` 16384 байт | `batch.size` 1000000 байт и `batch.num.messages` 10000 |
| `acks` | `all` | `-1` (то же, что `all`) |
| `enable.idempotence` | `true` | `false` |
| `compression.type` | `none` | `none` |

Поэтому совет «увеличьте `batch.size` с 16 КБ» для librdkafka не имеет смысла: там он уже 1 МБ. Идемпотентность в librdkafka нужно включать явно ([модуль 05](../05-delivery-semantics/basics.ru.md)).

## Задержка против пропускной способности

`linger.ms` — прямая плата за пакеты. Опыт: по одной записи с паузой, ожидание отчёта о доставке:
```python
def latencies(n, **config):
    """Per-record latency in ms (produce call to delivery report) for a slow trickle of records."""
    done = []
    p = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    for i in range(n):
        before, t0 = len(done), time.perf_counter()
        p.produce("perf", PAYLOAD[i], on_delivery=lambda err, msg: done.append((time.perf_counter() - t0) * 1000))
        while len(done) == before:                          # wait for this record's delivery report
            p.poll(0.0005)
        time.sleep(0.02)
    p.flush()
    done.sort()
    return done[len(done) // 2], done[int(len(done) * 0.95)]

for linger in (0, 500):
    median, p95 = latencies(20, **{"linger.ms": linger})
    print(f"linger.ms={linger:<4} median {median:6.1f} ms   p95 {p95:6.1f} ms")
```

```text
linger.ms=0    median   43.8 ms   p95   48.6 ms
linger.ms=500  median  511.1 ms   p95  516.9 ms
```

При `linger.ms=500` каждая одиночная запись ждёт полсекунды, пока пакет «созреет». Значение 43,8 мс при `linger.ms=0` — завышенная оценка: в других запусках на этой же машине получалось 1,2 мс (таймеры Windows и фоновая нагрузка), поэтому для малых задержек числа ненадёжны, а разница в сотни миллисекунд — надёжна.

## Типичные ошибки новичков

- ❌ Мерить одним запуском и по одному числу → ✅ несколько запусков по кругу, лучший или медиана.
- ❌ Отключить пакетирование «ради задержки» → ✅ снижайте `linger.ms` осознанно, понимая цену в запросах.
- ❌ Переносить настройки Java-клиента на librdkafka → ✅ сверять значения по умолчанию своего клиента.
- ❌ Мерить скорость клиента и считать её скоростью брокера → ✅ следить за загрузкой клиента, брокера и сети по отдельности.
- ❌ Оптимизировать без метрик → ✅ сначала [мониторинг](../09-monitoring/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сжатие, партиции, выборка потребителя
- Раньше: [02 · Производители](../02-producers/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md)
- Следующий модуль: [11 · Безопасность](../11-security/overview.ru.md)
- Аналог в RabbitMQ: [Производительность](../../../rabbitmq/modules/10-performance/basics.ru.md)

## Источники

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)
- [librdkafka: Configuration](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)

---
title: "Производительность: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 10-performance
part: 2
tags: [kafka, performance, batching, linger, throughput, latency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Производительность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [02 · Производители](../02-producers/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В магазине начинается распродажа, поток заказов вырастает в десять раз. Kafka в целом справляется, но при неудачных настройках производитель отправляет записи по одной, сеть загружена мелкими запросами, а брокер почти простаивает. С другой стороны, настройки «для скорости» могут превратить отправку одного заказа в ожидание полсекунды. Нужно понимать, от чего зависят **пропускная способность** (throughput, сколько записей в секунду) и **задержка** (latency, сколько ждёт одна запись), и как это измерять, не обманывая себя.

Модуль отвечает на вопросы:

1. **Почему Kafka быстра** и что делает производитель, чтобы быть быстрым?
2. **Что такое пакет (batch)** и как `linger.ms` и размер пакета меняют скорость и задержку?
3. **Как измерять** скорость так, чтобы выводам можно было верить?

После модуля вы сможете объяснить, почему пакетирование даёт на порядок больше записей в секунду, измерить свою нагрузку и выбрать компромисс между задержкой и пропускной способностью. [Метрики](../09-monitoring/basics.ru.md) нужны, чтобы сначала увидеть узкое место, а потом его настраивать.

## Почему Kafka быстра

Kafka построена так, чтобы ничего не делать лишнего (по документации Kafka, раздел Design):

- **Последовательная запись.** Записи добавляются в конец журнала ([модуль 01](../01-kafka-basics/basics.ru.md)), а последовательная запись на диск на порядок быстрее случайной.
- **Страничный кэш операционной системы.** Брокер не держит свой кэш: недавно записанные данные лежат в памяти ОС, и читатели, идущие за концом журнала, получают их из памяти, не обращаясь к диску.
- **Пакеты.** Записи собираются в пакеты, и по сети, на диск и между брокерами идут пакеты целиком, а не отдельные записи.
- **Копирование без лишних шагов** (zero-copy): данные из файла уходят в сеть, минуя копирование в память программы.

Аналогия — грузовик и курьеры. Отправить тысячу посылок тысячей курьеров дорого: каждый едет отдельно. Отправить их одним грузовиком (пакетом) дёшево. Но грузовик нужно загрузить: чем дольше ждёшь посылок, тем выше задержка отправки. Эта сделка «пакет против ожидания» — центр модуля.

```mermaid
flowchart LR
    A[produce<br/>запись] --> Q[Очередь клиента<br/>по партициям]
    Q -->|пакет закрыт:<br/>набрался размер<br/>или прошло linger.ms| R[Один запрос<br/>на брокер]
    R --> B[Брокер:<br/>журнал + страничный кэш]
    B --> D[Отчёт о доставке]
    D --> A2[on_delivery]
```

## Подготовка

Нужен брокер из [модуля 01](../01-kafka-basics/basics.ru.md#подготовка) и `confluent-kafka`. Общий файл `perf_utils.py`:

```python
import json
import random
import time

from confluent_kafka import Producer
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, partitions, 1)])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


random.seed(7)


def record(i):
    """An order-event record of exactly 1000 bytes."""
    body = {"id": i, "user": f"user-{random.randint(1, 5000)}",
            "event": random.choice(["view", "click", "buy"]),
            "path": f"/shop/item/{random.randint(1, 900)}",
            "session": "%032x" % random.getrandbits(128),
            "trace": "%0400x" % random.getrandbits(1600),
            "note": "customer viewed the product page and added it to the basket " * 6}
    return json.dumps(body).encode()[:1000].ljust(1000, b" ")


PAYLOAD = [record(i) for i in range(2000)]  # built once, so generating records costs nothing in the tests


def send(topic, count, **config):
    """Produce `count` records, wait for every delivery report, return (seconds, errors)."""
    errors = []
    producer = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    start = time.perf_counter()
    for i in range(count):
        while True:
            try:
                producer.produce(topic, PAYLOAD[i % len(PAYLOAD)],
                                 on_delivery=lambda err, msg: errors.append(err) if err else None)
                break
            except BufferError:  # local queue is full: let the client send something first
                producer.poll(0.01)
        if i % 1000 == 0:
            producer.poll(0)
    producer.flush()
    return time.perf_counter() - start, len(errors)


def compare(measure, configs, repeats=5):
    """Run every configuration `repeats` times in turn and keep the best run of each.

    One run on a laptop is too noisy to compare; interleaving cancels slow drift."""
    best = {label: float("inf") for label in configs}
    for _ in range(repeats):
        for label, config in configs.items():
            best[label] = min(best[label], measure(config))
    return best


def rate(count, seconds):
    return f"{count / seconds:,.0f} msg/s = {count * 1000 / seconds / 1e6:.0f} MB/s"
```

- `record` строит запись заказа-события ровно в 1000 байт; `PAYLOAD` — готовый набор, чтобы создание записей не входило в замер.
- `send` отправляет `count` записей и ждёт отчётов о доставке; при переполнении локальной очереди (`BufferError`) клиент даёт ей разгрузиться.
- `compare` запускает все настройки **по кругу** несколько раз и берёт лучший результат каждой: один прогон на ноутбуке слишком шумный, а чередование убирает дрейф (фоновую нагрузку, прогрев).
- `rate` переводит время в записи и мегабайты в секунду.

**Абсолютные цифры в модуле не переносятся на другое железо:** брокер и клиент работают на одной машине, клиент — один процесс Python. Важны соотношения. Результаты ниже получены на ноутбуке с запущенными фоновыми контейнерами; в других запусках числа различались в разы.

## Пакетирование

Метод `produce` не отправляет запись сразу: он кладёт её в очередь клиента, а фоновый поток собирает записи одной партиции в **пакет** (batch) и шлёт его одним запросом. Пакет закрывается, когда набрался нужный размер (`batch.size`, `batch.num.messages`) или истекло время ожидания `linger.ms`. Пакет — единица всего: сжатия, записи в журнал, репликации и чтения.

| Настройка | Влияние |
|---|---|
| `linger.ms` | сколько ждать, пока наберётся пакет: больше — крупнее пакеты и выше задержка |
| `batch.size`, `batch.num.messages` | предел размера пакета |
| `compression.type` | сжатие пакета: меньше сети и диска, больше процессора ([продвинутая теория](advanced.ru.md)) |
| `acks` | сколько реплик подтверждают запись ([модуль 07](../07-replication-and-availability/basics.ru.md)) |
| число партиций | параллелизм записи и чтения |

Опыт: по 50 000 записей по 1 КБ, четыре настройки по кругу, лучший из пяти замеров.

`batching.py`:

```python
from perf_utils import compare, fresh_topic, rate, send

COUNT = 50_000
fresh_topic("perf")
send("perf", 20_000)  # warm-up: connections, page cache
configs = {
    "defaults": {},
    "linger.ms=0": {"linger.ms": 0},
    "linger.ms=50": {"linger.ms": 50},
    "no batching (1 record per batch)": {"batch.num.messages": 1, "linger.ms": 0},
}
for label, seconds in compare(lambda config: send("perf", COUNT, **config)[0], configs).items():
    print(f"{label:<32} {rate(COUNT, seconds)}")
```

```text
defaults                         45,551 msg/s = 46 MB/s
linger.ms=0                      48,315 msg/s = 48 MB/s
linger.ms=50                     43,473 msg/s = 43 MB/s
no batching (1 record per batch) 3,487 msg/s = 3 MB/s
```

Разбор:

- **Без пакетирования** (одна запись на пакет, последняя строка) скорость упала примерно в 13 раз: каждая запись платит за отдельный запрос.
- Разница между `linger.ms` 0, 5 (по умолчанию) и 50 **в пределах шума**: клиент Python отправляет записи не так быстро, чтобы ожидание пакета что-то меняло. Пакеты набираются сами, пока клиент занят. На быстром клиенте эффект `linger.ms` заметнее.
- Не принимайте решения по таким цифрам: сначала измерьте на своей нагрузке.

Рост скорости с размером пакета виден, если ограничить число записей в пакете (`batch.num.messages`), по 30 000 записей, три замера:

```text
batch.num.messages=1         3,318 msg/s = 3 MB/s
batch.num.messages=10        10,415 msg/s = 10 MB/s
batch.num.messages=100       25,365 msg/s = 25 MB/s
batch.num.messages=10000     36,436 msg/s = 36 MB/s
```

Скорость растёт с числом записей в пакете, но замедляется: с 1 до 100 прирост в 8 раз, со 100 до 10 000 — только в 1,4 раза. Первые записи пакета окупают накладные расходы запроса, дальше выигрыш мал.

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

`linger.ms` — прямая плата за пакеты: производитель ждёт, не придёт ли ещё запись. Если записи идут редко, ожидание — чистая потеря времени. Опыт: по одной записи с паузой, ожидание отчёта о доставке каждой.

`latency.py`:

```python
import time

from confluent_kafka import Producer

from perf_utils import BOOTSTRAP, PAYLOAD


def latencies(count, **config):
    """Per-record latency in ms (produce call to delivery report) for a slow trickle of records."""
    done = []
    producer = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    for i in range(count):
        before, started = len(done), time.perf_counter()
        producer.produce("perf", PAYLOAD[i],
                         on_delivery=lambda err, msg: done.append((time.perf_counter() - started) * 1000))
        while len(done) == before:  # wait for this record's delivery report
            producer.poll(0.0005)
        time.sleep(0.02)
    producer.flush()
    done.sort()
    return done[len(done) // 2], done[int(len(done) * 0.95)]


for linger in (0, 500):
    median, p95 = latencies(20, **{"linger.ms": linger})
    print(f"linger.ms={linger:<4} median {median:6.1f} ms   p95 {p95:6.1f} ms")
```

```text
linger.ms=0    median    2.5 ms   p95   47.0 ms
linger.ms=500  median  507.6 ms   p95  517.2 ms
```

- При `linger.ms=500` каждая одиночная запись ждёт полсекунды (медиана 507,6 мс), пока пакет «созреет». Это и есть цена пакетирования.
- Медиана — типичное значение, p95 — значение, которое не превышают 95% записей. Для задержек смотрят именно процентили, а не среднее: редкие медленные записи в среднем теряются.
- Малые значения (2,5 мс при `linger.ms=0`) ненадёжны: таймеры Windows и фоновая нагрузка вносят разброс (в другом запуске медиана была выше), а разница в сотни миллисекунд устойчива.

## Как измерять

- **Несколько запусков по кругу**, лучший или медиана — как в `compare`.
- **Прогрев:** первые записи включают установку соединений и холодный кэш.
- **Измерять узкое место, а не весь стенд.** Клиент на Python, сеть и брокер дают разные пределы: если клиент загружен на 100%, брокер вы не нагружаете.
- **Метрики сначала.** Без [мониторинга](../09-monitoring/basics.ru.md) (отставание, загрузка брокера) настройка превращается в гадание.

## Когда использовать

Две цели настройки противоположны:

| Цель | Что менять | Цена |
|---|---|---|
| Максимум записей в секунду | больше `linger.ms`, крупные пакеты, сжатие | задержка отправки выше |
| Минимум задержки | `linger.ms=0`, мелкие пакеты | больше запросов на запись, меньше пропускная способность |
| Надёжность | `acks=all`, идемпотентность ([модуль 05](../05-delivery-semantics/basics.ru.md)) | подтверждения дольше |

Пакетная выгрузка и аналитические события — в сторону пропускной способности. Платёжные подтверждения, интерактивные запросы — в сторону задержки.

| Критерий | Kafka | [RabbitMQ](../../../rabbitmq/modules/10-performance/basics.ru.md) | База данных как очередь |
|---|---|---|---|
| Основной выигрыш | пакеты и последовательная запись: сотни тысяч записей в секунду на брокер | низкая задержка для отдельных сообщений | простота, транзакции |
| Цена пакетирования | задержка на `linger.ms` | подтверждения издателя по сообщениям или пачкам | блокировки и нагрузка на таблицы |
| Масштаб | партиции и брокеры | очереди и узлы | вертикальный рост |

Сравнительные числа зависят от железа, формата данных и настроек; это ориентиры, а не измерения.

## Попробуйте сами

<details>
<summary>1. Почему при <code>batch.num.messages=1</code> скорость на порядок ниже?</summary>

Каждая запись уходит отдельным запросом, и на неё приходятся все накладные расходы: заголовок запроса, обработка брокером, отчёт о доставке. В опыте скорость составила около 3 тыс. записей в секунду против десятков тысяч при обычном пакетировании.

</details>

<details>
<summary>2. Установите <code>linger.ms=500</code> и отправьте одну запись с <code>flush()</code>. Сколько займёт отправка?</summary>

С `flush()` отправка заняла около 14 мс: `flush()` заставляет клиент отправить накопленное, не дожидаясь `linger.ms`. Если же ждать только отчёта о доставке (цикл `poll`, как в `latency.py`), запись ждёт около 505 мс.

</details>

<details>
<summary>3. Почему для оценки задержки берут p95, а не среднее?</summary>

Среднее скрывает редкие медленные записи: 5% записей с большой задержкой почти не меняют среднего, но пользователи их замечают. Процентиль показывает, какую задержку не превышает заданная доля записей.

</details>

## Типичные ошибки новичков

- ❌ Мерить одним запуском и по одному числу → ✅ несколько запусков по кругу, лучший или медиана.
- ❌ Отключить пакетирование «ради задержки» → ✅ снижайте `linger.ms` осознанно, понимая цену в запросах.
- ❌ Переносить настройки Java-клиента на librdkafka → ✅ сверять значения по умолчанию своего клиента.
- ❌ Мерить скорость клиента и считать её скоростью брокера → ✅ следить за загрузкой клиента, брокера и сети по отдельности.
- ❌ Оптимизировать без метрик → ✅ сначала [мониторинг](../09-monitoring/basics.ru.md).
- ❌ Оценивать задержку по среднему → ✅ смотреть медиану и p95/p99.

## Итоги

- Kafka быстра благодаря последовательной записи, страничному кэшу ОС, пакетам и копированию без лишних шагов.
- Производитель собирает записи в пакеты; пакет закрывается по размеру или по `linger.ms`.
- Пакетирование даёт на порядок больше записей в секунду; без него каждая запись платит за отдельный запрос.
- `linger.ms` — компромисс: больше пропускная способность, но выше задержка одиночной записи.
- Настройки по умолчанию у Java-клиента и librdkafka различаются; сверяйте свои.
- Измеряйте по кругу, смотрите процентили и сначала подключите мониторинг.

**Дальше:** скорость есть, но кто угодно может подключиться и читать заказы. Как защитить кластер: шифрование, аутентификация, права доступа? Ответ — в [модуле 11 · Безопасность](../11-security/overview.ru.md). Сжатие, число партиций и параметры выборки потребителя — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сжатие, партиции, выборка потребителя
- Раньше: [02 · Производители](../02-producers/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md)
- Следующий модуль: [11 · Безопасность](../11-security/overview.ru.md)
- Аналог в RabbitMQ: [Производительность](../../../rabbitmq/modules/10-performance/basics.ru.md)

## Источники

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)
- [librdkafka: Configuration](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)

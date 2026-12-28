---
title: "Потребители и группы: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 03-consumers-and-groups
part: 1
tags: [kafka, consumer, consumer-group, offset-commit, rebalance, poll]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Потребители и группы: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md), [02 · Производители](../02-producers/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-kafka-basics/basics.ru.md#чтение-и-смещения) заказы читал один экземпляр каждого сервиса, а группа потребителей была просто именем, под которым хранится позиция. Реальный сервис склада работает в нескольких экземплярах: один не справляется с потоком, а при отказе его должен заменить другой. Возникают вопросы:

1. **Как несколько экземпляров делят работу**, чтобы каждый заказ обработал только один из них?
2. **Что происходит, когда экземпляр появляется или пропадает?**
3. **Когда фиксировать прогресс**, чтобы после сбоя не потерять заказ и не обработать его дважды?

После модуля вы сможете запустить несколько потребителей в группе и объяснить, какие партиции получил каждый. Вы также сможете выбрать момент фиксации смещения и прочитать тему с заданной позиции.

## Как потребитель читает: цикл `poll`

Потребитель — это цикл: запросить у брокера записи, обработать, повторить. Запрос выполняет вызов `poll`:

```mermaid
flowchart LR
    S[subscribe: тема и группа] --> J[Вступление в группу:<br/>Kafka назначает партиции]
    J --> P[poll: получить запись]
    P --> H[Обработать запись]
    H --> C[Зафиксировать смещение]
    C --> P
```

- `subscribe` называет тему, а `group.id` — группу. Потребитель сам не выбирает партиции: их ему **назначает** брокер.
- `poll(timeout)` ждёт записи до `timeout` секунд и возвращает одну запись или `None`. Он же поддерживает связь с брокером: если `poll` долго не вызывать, брокер решит, что потребитель умер, и отдаст его партиции другому ([продвинутая теория](advanced.ru.md)).
- **Фиксация** (commit) сообщает Kafka: «в этой партиции я обработал всё до такого-то смещения». Это закладка группы, о которой шла речь в модуле 01.

## Подготовка

Нужны брокер и пакет `confluent-kafka` (см. [модуль 01](../01-kafka-basics/basics.ru.md#подготовка)) и файл `kafka_utils.py` из [модуля 02](../02-producers/basics.ru.md#подготовка) с функциями `fresh_topic` и `send`. Допишите в конец этого файла помощников для потребителей:

```python
from confluent_kafka import Consumer, Producer


def fill(topic, count):
    """Write `count` records m0, m1, ... spread evenly over three partitions."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(count):
        producer.produce(topic, value=f"m{i}".encode(), partition=i % 3)
    producer.flush()


def make_consumer(group, **overrides):
    """A consumer that starts from the beginning and does not commit by itself."""
    config = {
        "bootstrap.servers": BOOTSTRAP,
        "group.id": group,
        "auto.offset.reset": "earliest",
        "enable.auto.commit": False,
    }
    config.update(overrides)
    return Consumer(config)


def pump(consumers, seconds):
    """Poll every consumer for `seconds` seconds; return the records each one received."""
    received = {id(c): [] for c in consumers}
    end = time.time() + seconds
    while time.time() < end:
        for c in consumers:
            msg = c.poll(0.1)
            if msg is not None and not msg.error():
                received[id(c)].append(msg)
    return [received[id(c)] for c in consumers]


def assigned(consumer):
    """Sorted partition numbers currently assigned to the consumer."""
    return sorted(tp.partition for tp in consumer.assignment())
```

- `fill` записывает тестовые записи `m0`, `m1`, … ровно по три партиции: запись `i` идёт в партицию `i % 3`.
- `make_consumer` создаёт потребителя, который начинает с начала журнала и **не фиксирует позицию сам** (`enable.auto.commit=False`): так момент фиксации виден в коде.
- `pump` вызывает `poll` у всех потребителей по очереди в одном потоке. Это нужно, потому что вступление в группу и перераспределение партиций происходят **внутри `poll`**: потребитель, у которого `poll` не вызывают, в группе не участвует.
- `assigned` возвращает номера назначенных партиций.

## Группа потребителей

**Группа потребителей** (consumer group) — набор процессов с одним `group.id`, которые совместно читают тему. Правило: **каждая партиция назначается ровно одному члену группы**. Поэтому внутри группы запись обрабатывает один потребитель, а партиции делятся между членами.

Аналогия — касса магазина. Партиции — это очереди покупателей, члены группы — кассиры. К каждой очереди приставлен один кассир, а один кассир может обслуживать несколько очередей. Добавили кассира — очереди перераспределились.

`group.py`:

```python
from kafka_utils import assigned, fill, fresh_topic, make_consumer, pump

fresh_topic("group-demo")
fill("group-demo", 9)

a = make_consumer("warehouse")
a.subscribe(["group-demo"])
pump([a], 6)
print("one member:", assigned(a))

b = make_consumer("warehouse")
b.subscribe(["group-demo"])
pump([a, b], 10)
print("two members:", assigned(a), assigned(b))

c = make_consumer("warehouse")
c.subscribe(["group-demo"])
d = make_consumer("warehouse")
d.subscribe(["group-demo"])
pump([a, b, c, d], 12)
print("four members:", [assigned(x) for x in (a, b, c, d)])

c.close()
d.close()
pump([a, b], 10)
print("after two leave:", assigned(a), assigned(b))
a.close()
b.close()
```

```text
one member: [0, 1, 2]
two members: [0, 1] [2]
four members: [[2], [], [1], [0]]
after two leave: [0, 1] [2]
```

Разбор по строкам:

- **Один член** получил все три партиции: больше читать некому.
- **Два члена:** партиции разделились на `[0, 1]` и `[2]`. Это и есть **масштабирование чтения**: добавили экземпляр сервиса — нагрузка разделилась без изменений в коде.
- **Четыре члена на трёх партициях:** у каждой партиции по одному владельцу, а четвёртый член остался с пустым списком `[]`. Партиция не делится между потребителями группы, поэтому число активных читателей не больше числа партиций. Какой именно член остался без партиций, зависит от запуска. Лишний потребитель не бесполезен: он запасной и подхватит партиции, если кто-то из соседей упадёт.
- **После выхода двух членов** `a` и `b` снова поделили три партиции.

### Потребителей больше, чем партиций

Из примера видно главное ограничение: **число партиций ограничивает параллелизм группы**. Чтобы читать тему в десять потоков — партиций должно быть не меньше десяти. Поэтому число партиций выбирают с запасом заранее ([модуль 04](../04-topics-and-retention/overview.ru.md)).

### Выход члена группы

Когда потребитель вызывает `close()` (или пропадает), его партиции переходят к оставшимся. Такое перераспределение партиций называется **ребалансировкой** (rebalance); подробности — в [продвинутой теории](advanced.ru.md#ребалансировка). Во время ребалансировки чтение в группе кратко приостанавливается, поэтому частые входы и выходы членов группы замедляют обработку.

### Одна группа делит записи, разные группы читают все

Чем отличаются два экземпляра склада в одной группе и аналитика в другой? Тема пуста, к ней подключаются два экземпляра `warehouse` и один `analytics`, после чего записывается девять записей.

`split.py`:

```python
from kafka_utils import assigned, fill, fresh_topic, make_consumer, pump

fresh_topic("split-demo")

# Two instances of the warehouse (one group) and one analytics instance (another group)
w1 = make_consumer("warehouse")
w2 = make_consumer("warehouse")
an = make_consumer("analytics")
members = [w1, w2, an]
for c in members:
    c.subscribe(["split-demo"])
pump(members, 10)  # let everyone join the group before any record exists
print("assignments:", [assigned(c) for c in members])

fill("split-demo", 9)
w1_msgs, w2_msgs, an_msgs = pump(members, 6)
print("warehouse-1 got:", sorted(m.value().decode() for m in w1_msgs))
print("warehouse-2 got:", sorted(m.value().decode() for m in w2_msgs))
print("analytics got:  ", sorted(m.value().decode() for m in an_msgs))
for c in members:
    c.close()
```

```text
assignments: [[0, 1], [2], [0, 1, 2]]
warehouse-1 got: ['m0', 'm1', 'm3', 'm4', 'm6', 'm7']
warehouse-2 got: ['m2', 'm5', 'm8']
analytics got:   ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7', 'm8']
```

Два экземпляра склада поделили девять записей без пересечений (6 и 3), а единственный экземпляр аналитики получил **все девять**. Правило простое: внутри группы запись достаётся одному члену, а каждая группа получает свою копию потока. Поэтому для разных сервисов берут разные `group.id`, а для экземпляров одного сервиса — один и тот же. Случайно одинаковое имя группы у двух разных сервисов приводит к тому, что они делят записи друг с другом.

## Фиксация смещений (commit)

Чтобы после перезапуска продолжить с места остановки, группа **фиксирует** (commit) позицию. Пока фиксации не было, сохранённой позиции нет.

`commit.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("commit-demo")
fill("commit-demo", 9)

partitions = [TopicPartition("commit-demo", p) for p in range(3)]
c = make_consumer("billing")
c.subscribe(["commit-demo"])
records = pump([c], 8)[0]
print("read:", len(records))
print("committed before commit:", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.commit(asynchronous=False)
print("committed after commit: ", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.close()
```

```text
read: 9
committed before commit: [(0, -1001), (1, -1001), (2, -1001)]
committed after commit:  [(0, 3), (1, 3), (2, 3)]
```

- Потребитель прочитал девять записей, по три из каждой партиции, но **зафиксировано пока ничего**: `-1001` — значение «позиция не задана» (`OFFSET_INVALID`).
- `commit(asynchronous=False)` фиксирует текущую позицию и ждёт ответа брокера. После него у каждой партиции записано смещение 3.
- Три, а не два: прочитаны записи со смещениями 0, 1, 2, а в закладку записывается номер **следующей** записи, которую группа ещё не читала.

### Зафиксированное смещение — следующее к чтению

Если фиксировать по одной записи вручную, важна арифметика.

`next_offset.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer

fresh_topic("next-offset")
fill("next-offset", 9)

c = make_consumer("audit")
c.subscribe(["next-offset"])
msg = None
while msg is None or msg.error():
    msg = c.poll(1.0)

c.commit(message=msg, asynchronous=False)  # commits msg.offset() + 1
committed = c.committed([TopicPartition("next-offset", msg.partition())])
print(f"read offset {msg.offset()} of partition {msg.partition()} -> committed {[(tp.partition, tp.offset) for tp in committed]}")
c.close()
```

```text
read offset 0 of partition 2 -> committed [(2, 1)]
```

Запись со смещением 0 обработана — зафиксировано смещение 1. Метод `commit(message=msg)` сам прибавляет единицу. Если вы вызываете фиксацию с явным смещением (`TopicPartition(..., offset)`), прибавьте единицу сами, иначе после перезапуска последняя запись будет прочитана повторно.

## Что будет без фиксации

Вернёмся к вопросу из начала: что произойдёт, если потребитель прочитал записи, но не успел зафиксировать?

`no_commit.py`:

```python
from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("no-commit")
fill("no-commit", 6)

first = make_consumer("mailer")
first.subscribe(["no-commit"])
before = pump([first], 8)[0]
first.close()  # auto-commit is off, so nothing was committed

second = make_consumer("mailer")
second.subscribe(["no-commit"])
after = pump([second], 8)[0]
second.close()

print("first run read:", len(before), "| after restart read:", len(after),
      "| same records:", sorted(m.value() for m in before) == sorted(m.value() for m in after))
```

```text
first run read: 6 | after restart read: 6 | same records: True
```

После перезапуска те же шесть записей прочитаны повторно: закладки не было, и группа начала заново (с `earliest`). Из этого следует правило, на котором стоит надёжность обработки:

- **фиксировать после обработки.** Если сервис упадёт между обработкой и фиксацией, запись придёт снова — не потеряется. Так работает доставка «минимум один раз» (at-least-once, [модуль 05](../05-delivery-semantics/overview.ru.md));
- **не фиксировать до обработки.** Тогда при сбое запись окажется «прочитанной», но необработанной и пропадёт;
- **делать обработчик идемпотентным**, то есть безопасным при повторе: письмо о заказе не должно уходить дважды, если запись пришла повторно.

### Автоматическая фиксация

Ручная фиксация нужна не всегда. По умолчанию клиент включает **автофиксацию** (`enable.auto.commit=true`): раз в `auto.commit.interval.ms` (по умолчанию 5 секунд) он фиксирует позицию последних записей, выданных `poll`, а при `close()` фиксирует ещё раз.

`autocommit.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("auto-demo")
fill("auto-demo", 9)

partitions = [TopicPartition("auto-demo", p) for p in range(3)]
# enable.auto.commit=True is the client's default
c = make_consumer("auto-group", **{"enable.auto.commit": True})
c.subscribe(["auto-demo"])
pump([c], 8)
print("committed while running:", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.close()

probe = make_consumer("auto-group")
print("committed after close:  ", [(tp.partition, tp.offset) for tp in probe.committed(partitions)])
probe.close()
```

```text
committed while running: [(0, 3), (1, 3), (2, 3)]
committed after close:   [(0, 3), (1, 3), (2, 3)]
```

Позиция сохранилась без единого вызова `commit`. Платить за удобство приходится точностью: автофиксация не знает, обработали ли вы запись. Она фиксирует то, что выдал `poll`, поэтому при сбое в середине обработки запись можно потерять. Для данных, которые нельзя терять, отключают автофиксацию и фиксируют вручную после обработки. Какие гарантии при этом получаются, разобрано в [модуле 05](../05-delivery-semantics/overview.ru.md).

## Чтение с заданной позиции

Можно не пользоваться группой и позицией брокера, а назначить партицию и смещение самому: `assign` вместо `subscribe`.

`seek.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer

fresh_topic("seek-demo")
fill("seek-demo", 9)  # partition 0 holds m0, m3, m6

c = make_consumer("replay")
c.assign([TopicPartition("seek-demo", 0, 2)])  # start at offset 2 of partition 0
msg = c.poll(5.0)
print("assign at offset 2:", (msg.offset(), msg.value().decode()))

c.seek(TopicPartition("seek-demo", 0, 0))  # go back to offset 0
msg = c.poll(5.0)
print("after seek(0):", (msg.offset(), msg.value().decode()))
c.close()
```

```text
assign at offset 2: (2, 'm6')
after seek(0): (0, 'm0')
```

В партиции 0 лежат `m0`, `m3`, `m6` со смещениями 0, 1, 2. Смещение 2 — запись `m6`, а после `seek` на 0 читается `m0`. Так перечитывают данные после ошибки или пропускают проблемный участок. Потребитель с `assign` не участвует в ребалансировках: партиции он выбрал сам.

## Когда использовать

**Несколько потребителей в одной группе — когда:**

- один экземпляр не успевает за потоком записей (растёт отставание, см. [модуль 09](../09-monitoring/overview.ru.md));
- нужна отказоустойчивость: при падении экземпляра остальные подхватят его партиции;
- записи обрабатываются независимо друг от друга, а порядок нужен только внутри ключа.

**Отдельная группа — когда** новый сервис хочет получить все записи темы, не мешая остальным (аналитика, рассылка, аудит).

**`assign` и `seek` вместо группы — когда** нужно детерминированное чтение: отладка, перечитывание диапазона, утилита для разовой миграции. Для постоянного сервиса группа удобнее, так как позиция хранится в Kafka.

**Выбор момента фиксации:**

| Ситуация | Что делать |
|---|---|
| потеря записи недопустима, повтор безопасен | отключить автофиксацию, фиксировать после обработки |
| допустима потеря части записей (метрики, логи) | автофиксация по умолчанию |
| обработка долгая, и запись нельзя повторять | идемпотентность или транзакции, [модуль 05](../05-delivery-semantics/overview.ru.md) |

**Сравнение с аналогами:**

| Критерий | Группа потребителей Kafka | Конкурирующие потребители [RabbitMQ](../../../rabbitmq/overview.ru.md) | Опрос таблицы в БД несколькими воркерами |
|---|---|---|---|
| Как делится работа | по партициям: партиция — одному члену | по сообщениям: брокер раздаёт каждому по очереди | воркеры сами захватывают строки (`SELECT … FOR UPDATE SKIP LOCKED`) |
| Максимум параллельных читателей | число партиций | нет жёсткого предела | зависит от блокировок БД |
| Порядок | сохраняется внутри партиции | нарушается при нескольких потребителях | не гарантируется |
| Подтверждение | фиксация позиции партиции | подтверждение каждого сообщения | обновление строки |
| Несколько независимых читателей | отдельные группы, данные не копируются | отдельные очереди, брокер копирует сообщения | нужны отдельные таблицы или флаги |
| Перечитать историю | да, сдвигом позиции | нет | если записи не удалять |

## Попробуйте сами

<details>
<summary>1. В group.py уберите вызов `pump` после `b.subscribe`: сразу выведите назначения a и b. Что покажет `assigned(b)`?</summary>

Пустой список `[]`. Вступление в группу происходит внутри `poll`, а `subscribe` только запоминает намерение. Пока `poll` не вызван (здесь это делает `pump`), назначения нет.

</details>

<details>
<summary>2. В commit.py замените `commit(asynchronous=False)` на `c.close()` при `enable.auto.commit=False`. Что окажется зафиксировано?</summary>

Ничего: `close()` при выключенной автофиксации ничего не фиксирует, и `committed` у новой проверки снова покажет `-1001`. Именно это происходит в `no_commit.py`.

</details>

<details>
<summary>3. Как в split.py сделать так, чтобы аналитика тоже делила записи со складом?</summary>

Дать ей тот же `group.id`, `warehouse`. Тогда три потребителя окажутся в одной группе, три партиции разделятся по одной на каждого, и аналитика перестанет получать все записи. Это типичная ошибка «одинаковый `group.id` у разных сервисов».

</details>

<details>
<summary>4. Как заново обработать все записи группы warehouse, не меняя код сервиса?</summary>

Сдвинуть позицию группы назад, пока в ней нет работающих потребителей:

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group warehouse --topic group-demo --reset-offsets --to-earliest --execute
```

После запуска сервиса он прочитает тему с начала. Подробнее про утилиту — [Kafka CLI](../../tools/kafka-cli/overview.ru.md).

</details>

## Типичные ошибки новичков

- ❌ Ждать, что два потребителя одной группы получат одну и ту же запись → ✅ внутри группы запись получает один; нужна копия — отдельная группа.
- ❌ Запускать потребителей больше, чем партиций, ради скорости → ✅ лишние простаивают; число партиций задаёт предел параллелизма.
- ❌ Фиксировать позицию до обработки → ✅ после обработки; иначе запись теряется при сбое.
- ❌ Забывать, что зафиксированное смещение — следующее к чтению → ✅ при ручной фиксации по смещению прибавляйте 1 (`commit(message=...)` делает это сам).
- ❌ Давать разным приложениям один `group.id` → ✅ они начнут делить записи между собой.
- ❌ Долго не вызывать `poll` (тяжёлая обработка в одном потоке) → ✅ брокер сочтёт потребителя умершим и отдаст партиции другому ([продвинутая теория](advanced.ru.md)).

## Итоги

- Потребитель — цикл `poll`; партиции ему назначает брокер при вступлении в группу.
- Группа потребителей делит партиции: каждая — ровно одному члену. Число партиций ограничивает параллелизм.
- Разные группы читают тему независимо и получают все записи; внутри группы запись достаётся одному.
- Когда члены группы приходят или уходят, происходит ребалансировка.
- Закладка группы — зафиксированное смещение, и оно указывает на **следующую** запись к чтению.
- Фиксируйте после обработки: тогда сбой приводит к повтору, а не к потере. Обработчик должен переносить повторы.
- `assign` и `seek` читают с заданной позиции, минуя группу.

**Дальше:** до сих пор число партиций и срок жизни записей считались данностью. [Модуль 04 · Темы, хранение и компактация](../04-topics-and-retention/overview.ru.md) показывает, как выбрать число партиций, сколько хранить записи и что делает компактация. Как именно проходит ребалансировка и какие настройки (`max.poll.interval.ms`, стратегии назначения) на неё влияют, — в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — ребалансировка, `max.poll.interval.ms`, стратегии
- Раньше: [02 · Производители](../02-producers/basics.ru.md)
- Следующий модуль: [04 · Темы, хранение и компактация](../04-topics-and-retention/overview.ru.md)
- Аналог в другом треке: [RabbitMQ: подтверждения и prefetch](../../../rabbitmq/modules/03-queues-and-delivery/basics.ru.md)

## Источники

- [Apache Kafka: Consumer configs](https://kafka.apache.org/documentation/#consumerconfigs)
- [Apache Kafka: Design — the consumer](https://kafka.apache.org/documentation/#design_consumer)
- [librdkafka: CONFIGURATION.md — enable.auto.commit, auto.commit.interval.ms](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: Consumer](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)

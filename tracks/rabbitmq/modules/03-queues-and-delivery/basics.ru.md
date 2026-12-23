---
title: "Очереди и доставка: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 03-queues-and-delivery
part: 1
tags: [rabbitmq, queue, acknowledgement, prefetch, durability, redelivery, persistent-message]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Очереди и доставка: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Обмен сообщениями и модель AMQP](../01-messaging-basics/basics.ru.md), [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-exchanges-and-routing/basics.ru.md) обменник разложил сообщения по очередям. Теперь сообщение лежит в очереди интернет-магазина `orders`, и начинается самое важное: как оно попадёт к обработчику и не потеряется по дороге. Обработчик может упасть посреди работы, быть медленным, а сам брокер — перезапуститься.

Модуль отвечает на вопросы:

1. **Как брокер узнаёт, что сообщение обработано**, и что он делает, если обработчик упал (подтверждения `ack`, `nack`, `reject`)?
2. **Как раздавать работу нескольким потребителям справедливо** (prefetch)?
3. **Что переживёт перезапуск брокера**, а что исчезнет (durable-очереди и persistent-сообщения)?

После модуля вы сможете написать потребитель, который не теряет заказы при сбое, и выбрать prefetch под скорость задач. Следующий шаг — [шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md), где эти механизмы собираются в рабочие схемы.

## Как работает доставка

Аналогия — кухня ресторана. Официант (производитель) вешает чеки на ленту (очередь). Повар (потребитель) снимает чек и готовит, но **чек остаётся у него в руках, а не выбрасывается**. Только когда блюдо вынесено, повар отмечает «готово», и чек списывается. Если повар ушёл, не отметив, чек возвращается на ленту, и блюдо приготовит другой. Если на ленте один чек за раз для медленного повара, а быстрый простаивает, работа распределена плохо. Это и есть prefetch: сколько чеков повар может держать одновременно.

```mermaid
sequenceDiagram
    participant Q as Очередь orders
    participant C as Потребитель
    Q->>C: доставка (delivery_tag=1)
    Note over Q: сообщение «в работе»:<br/>не готово, но и не удалено
    alt обработано
        C->>Q: basic_ack(1)
        Note over Q: сообщение удалено
    else сбой
        C->>Q: basic_nack(1, requeue=True)
        Note over Q: сообщение снова в очереди
    else потребитель умер
        Note over Q: соединение закрылось —<br/>сообщение возвращается само
    end
```

Основные понятия:

- **Доставка** (delivery) — передача брокером сообщения потребителю. Каждая доставка получает номер на канале — `delivery_tag`; по нему сообщают результат.
- **Подтверждение** (acknowledgement, ack) — ответ потребителя «обработано». До него сообщение **не удалено**, оно числится неподтверждённым (unacknowledged).
- **Prefetch** — максимум неподтверждённых сообщений, которые брокер отдаёт потребителю заранее.
- **Durable-очередь** — очередь, которая переживает перезапуск брокера. **Persistent-сообщение** — сообщение, записанное на диск, чтобы пережить перезапуск.

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `rabbit_utils.py` для опытов:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def count(queue_name):
    """Number of ready messages (not counting unacknowledged ones), after a short pause."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    return channel.queue_declare(queue_name, passive=True).method.message_count


def fresh(queue_name, **arguments):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True, arguments=arguments or None)
```

- `count` возвращает число **готовых** сообщений: пассивное объявление очереди (`passive=True`) только читает её состояние. Неподтверждённые сообщения в это число не входят.
- `fresh` пересоздаёт durable-очередь, чтобы каждый опыт начинался с пустой очереди. Очереди durable, потому что [RabbitMQ 4.4 не создаёт «ни durable, ни exclusive» очереди](../01-messaging-basics/basics.ru.md#очереди-должны-быть-durable-или-exclusive).

## Ack, nack, reject

На каждую доставку потребитель сообщает брокеру результат одним из трёх вызовов:

| Вызов | Смысл | Что с сообщением |
|---|---|---|
| `basic_ack(tag)` | обработано | удаляется |
| `basic_nack(tag, requeue=…)` | не удалось; `multiple=True` — сразу для многих | при `requeue=True` — в очередь, иначе отбрасывается |
| `basic_reject(tag, requeue=…)` | не удалось, одно сообщение | то же, что у `nack` |

При `requeue=False` сообщение отбрасывается или, если у очереди настроен dead-letter exchange, уходит в него ([модуль 06](../06-dead-lettering-and-retries/basics.ru.md)).

`ack_modes.py` берёт три задания и по-разному отвечает на каждое:

```python
from rabbit_utils import channel, count, fresh

fresh("jobs")
for i in range(3):
    channel.basic_publish("", "jobs", f"job-{i}".encode())

first, _, _ = channel.basic_get("jobs")
second, _, _ = channel.basic_get("jobs")
third, _, _ = channel.basic_get("jobs")
print("ready while three are unacknowledged:", count("jobs"))

channel.basic_ack(first.delivery_tag)                       # done
channel.basic_nack(second.delivery_tag, requeue=True)       # failed, try again
channel.basic_reject(third.delivery_tag, requeue=False)     # failed, drop
print("ready after ack / nack+requeue / reject+drop:", count("jobs"))

method, _, body = channel.basic_get("jobs")
print("requeued message:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
```

```text
ready while three are unacknowledged: 0
ready after ack / nack+requeue / reject+drop: 1
requeued message: b'job-1' redelivered: True
```

Разбор:

- Пока три сообщения получены, но не подтверждены, готовых в очереди **0**: ими владеет потребитель.
- После ответов в очереди **1** сообщение. `job-0` подтверждено и удалено, `job-2` отброшено (`requeue=False`), `job-1` вернулось.
- Вернувшееся сообщение приходит с `redelivered: True`: так потребитель узнаёт, что его уже пытались обработать, и должен быть готов к дубликату.

## Умерший потребитель возвращает сообщения

Подтверждение нужно ещё и на случай сбоя самого потребителя. Если соединение закрывается, а сообщения не подтверждены, брокер возвращает их в очередь.

`crash.py`: «рабочий» берёт сообщение и закрывает соединение, ничего не подтвердив.

```python
import time

import pika

from rabbit_utils import channel, fresh

fresh("jobs")
channel.basic_publish("", "jobs", b"job-crash")

worker = pika.Connection(pika.ConnectionParameters("localhost"))
worker.channel().basic_get("jobs")  # takes the message and never acknowledges it
worker.close()                      # the "crash"
time.sleep(0.5)

method, _, body = channel.basic_get("jobs")
print("after the worker died:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
```

```text
after the worker died: b'job-crash' redelivered: True
```

Сообщение не пропало: брокер вернул его, и следующий потребитель получил его с флагом `redelivered: True`. Это основа гарантии **«хотя бы один раз»** (at-least-once): потеряться сообщение не может, но способно прийти дважды (если рабочий успел выполнить работу, но упал до подтверждения). Поэтому обработчики пишут **идемпотентными**: повторная обработка не должна ломать результат. Правило: подтверждать **после** завершения работы, а не до неё.

## Prefetch и справедливость

По умолчанию брокер отдаёт потребителю столько сообщений, сколько в очереди есть. Если потребитель медленный или застрял, он держит у себя пачку неподтверждённых сообщений, а второй потребитель, свободный, ничего не получает. `basic_qos(prefetch_count=N)` ограничивает число **неподтверждённых** сообщений у потребителя: пока не подтверждены `N`, брокер новых не присылает.

`prefetch.py` запускает двух потребителей на отдельных соединениях. A **никогда не подтверждает** (имитирует зависшего), B подтверждает сразу. В очереди заранее лежат шесть сообщений; значение prefetch передаётся аргументом.

```python
import sys
import time

import pika

from rabbit_utils import channel, fresh


def consumer(name, prefetch, acknowledge, log):
    """Subscribe on a separate connection; `acknowledge` says whether it confirms messages."""
    connection = pika.Connection(pika.ConnectionParameters("localhost"))
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)  # 0 means no limit

    def on_message(ch, method, properties, body):
        log.setdefault(name, []).append(body.decode())
        if acknowledge:
            ch.basic_ack(method.delivery_tag)

    ch.basic_consume("tasks", on_message)
    return connection


prefetch = int(sys.argv[1])
fresh("tasks")
for i in range(6):
    channel.basic_publish("", "tasks", f"t{i}".encode())
time.sleep(0.3)

log = {}
stuck = consumer("A", prefetch, False, log)   # never acknowledges
time.sleep(0.5)
healthy = consumer("B", prefetch, True, log)  # acknowledges at once
time.sleep(1)
print(f"prefetch={prefetch}:", log)
stuck.close()
healthy.close()
channel.queue_delete("tasks")
```

Запуск `py prefetch.py 1`, `py prefetch.py 0` и `py prefetch.py 2`:

```text
prefetch=1: {'A': ['t0'], 'B': ['t1', 't2', 't3', 't4', 't5']}
prefetch=0: {'A': ['t0', 't1', 't2', 't3', 't4', 't5']}
prefetch=2: {'A': ['t0', 't1'], 'B': ['t2', 't3', 't4', 't5']}
```

Разбор:

- `prefetch=1`: A получил `t0`, не подтвердил и **больше ничего не получил**: квота исчерпана. Остальные пять сообщений обработал B.
- `prefetch=0` (без лимита): A забрал **все шесть** сообщений и сидит на них. B не получил ничего, хотя свободен. Сообщения застряли бы до закрытия соединения A.
- `prefetch=2`: A удерживает два, остальное достаётся B. Чем больше prefetch, тем больше сообщений может застрять у зависшего потребителя.

Как выбирать: для **долгих задач** (секунды и больше) берут prefetch 1, чтобы работа раздавалась по мере освобождения; для **быстрых** (миллисекунды) больше (десятки, сотни), иначе потребитель простаивает в ожидании каждого сообщения по сети. Начинайте с небольшого значения и увеличивайте, пока растёт пропускная способность.

## Durable и persistent

Перезапуск брокера стирает всё, что не записано на диск:

| Что | Переживает перезапуск |
|---|---|
| не-durable очередь | нет (а RabbitMQ 4.4 такую очередь создаст только если она exclusive) |
| durable-очередь | сама очередь — да |
| сообщение в ней | только если persistent (`delivery_mode=2`) |

Одной durable-очереди мало: transient-сообщения в ней всё равно пропадут. Опыт из двух скриптов с перезапуском между ними.

`durable_before.py`:

```python
import pika

from rabbit_utils import channel, count, fresh

fresh("persist-demo")
channel.basic_publish("", "persist-demo", b"transient")
channel.basic_publish("", "persist-demo", b"persistent",
                      pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("before restart:", count("persist-demo"))
```

Перезапустите брокер и дождитесь готовности:

```bash
docker restart learn-rabbit
docker exec learn-rabbit rabbitmq-diagnostics -q check_running   # повторяйте, пока команда не завершится без ошибки
```

`durable_after.py`:

```python
from rabbit_utils import channel, count

print("after restart:", count("persist-demo"))
print([channel.basic_get("persist-demo", auto_ack=True)[2]])
channel.queue_delete("persist-demo")
```

```text
before restart: 2
after restart: 1
[b'persistent']
```

Очередь уцелела (она durable), а из двух сообщений осталось только то, что опубликовано с `delivery_mode=2`. «Persistent» само по себе не гарантирует сохранности: брокер пишет сообщение на диск не мгновенно, и между публикацией и записью оно ещё может пропасть. Этот промежуток закрывают подтверждения издателя (publisher confirms) — [модуль 05](../05-reliability/basics.ru.md).

## Когда использовать

| Сценарий | Настройка |
|---|---|
| Заказ нельзя потерять | ack после обработки + durable-очередь + persistent-сообщения |
| Долгие задачи на нескольких воркерах | prefetch 1 |
| Много мелких быстрых сообщений | больший prefetch (десятки) |
| Допустима потеря (метрики, прогресс) | `auto_ack=True`, transient-сообщения |
| «Ядовитое» сообщение, которое всегда падает | `requeue=False` и dead-letter ([модуль 06](../06-dead-lettering-and-retries/basics.ru.md)) |

| Критерий | Очередь RabbitMQ с ack | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.ru.md) (офсеты) | Таблица заданий в БД |
|---|---|---|---|
| Что считается «обработанным» | подтверждённое сообщение удаляется | сдвинутый офсет, сообщение остаётся в журнале | строка помечена в статусе |
| Возврат при сбое | автоматически при разрыве соединения | потребитель перечитывает с последнего офсета | нужна ручная логика |
| Отказ одному сообщению | `nack` без блокировки остальных | нужно отдельно писать в «мёртвую» тему | можно, вручную |
| Повторное чтение старых данных | нет, после ack сообщения нет | да, пока не истёк срок хранения | да |

## Попробуйте сами

<details>
<summary>1. Подтвердите одно и то же сообщение дважды (<code>basic_ack</code> с одним <code>delivery_tag</code>). Что будет?</summary>

Брокер закроет канал ошибкой `406 PRECONDITION_FAILED - unknown delivery tag`: после первого `ack` такой доставки у брокера уже нет. Подтверждать надо ровно один раз на каждую доставку.

</details>

<details>
<summary>2. Запустите <code>prefetch.py</code> с <code>prefetch=3</code>. Сколько сообщений получит зависший A?</summary>

Три: `t0`, `t1`, `t2`. Остальные три получит B. Число «застрявших» сообщений всегда равно prefetch (если в очереди их столько).

</details>

<details>
<summary>3. Опубликуйте persistent-сообщение в очередь, объявленную как <code>exclusive</code>, и перезапустите брокер. Сообщение сохранится?</summary>

Нет: exclusive-очередь принадлежит соединению и пропадает вместе с ним, а при перезапуске все соединения рвутся. Persistent защищает сообщение от перезапуска только в **durable** очереди.

</details>

## Типичные ошибки новичков

- ❌ Durable-очередь, но transient-сообщения → ✅ ещё и `delivery_mode=2`.
- ❌ Нет prefetch при медленных задачах → ✅ `basic_qos(prefetch_count=1)`.
- ❌ Забыть подтвердить → ✅ неподтверждённые копятся и вернутся только при разрыве соединения.
- ❌ Бесконечно возвращать «ядовитое» сообщение (`requeue=True`) → ✅ `requeue=False` плюс DLX.
- ❌ Подтверждать до завершения работы → ✅ подтверждать последним.
- ❌ Подтверждать дважды одну доставку → ✅ `406 PRECONDITION_FAILED`.

## Итоги

- Сообщение удаляется из очереди только после подтверждения; пока оно не подтверждено, оно «в работе» у потребителя.
- `ack` — готово, `nack` и `reject` — сбой; `requeue=True` возвращает сообщение, `requeue=False` отбрасывает или отправляет в dead-letter.
- Если потребитель умер без ack, брокер возвращает сообщения с флагом `redelivered`: гарантия «хотя бы один раз» требует идемпотентных обработчиков.
- Prefetch ограничивает число неподтверждённых сообщений у потребителя: 1 для долгих задач, больше для быстрых; без лимита зависший потребитель забирает всё.
- Перезапуск переживают только durable-очередь и persistent-сообщения в ней.
- Persistent не защищает от потери между публикацией и записью: для этого нужны подтверждения издателя.

**Дальше:** очереди и подтверждения готовы, и из них можно собирать рабочие схемы — раздачу заданий, публикацию-подписку, запрос-ответ. Об этом — [модуль 04 · Шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md). Время жизни сообщения и лимиты очереди — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — TTL, лимиты длины, срок жизни очереди
- Раньше: [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md)
- Следующий модуль: [04 · Шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md)
- Аналог: [Kafka: потребители и группы](../../../kafka/modules/03-consumers-and-groups/basics.ru.md)

## Источники

- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Queues](https://www.rabbitmq.com/docs/queues)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)

---
title: "Взаимодействие сервисов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Взаимодействие сервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

После выбора границ ([02 · Декомпозиция](../02-decomposition/overview.ru.md)) сервисам нужно общаться: операции, которые пересекают границу, неизбежны. Модуль разбирает два стиля общения, синхронный и асинхронный, показывает на моделях, чем они различаются в сбоях, и учит выбирать стиль под задачу.

Из прошлых модулей нужны цена сети ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)): задержки и недоступность перемножаются, и границы сервисов ([02 · Декомпозиция](../02-decomposition/overview.ru.md)). К концу модуля читатель умеет:

- отличить синхронный вызов от асинхронного сообщения и назвать, чем платит каждый;
- объяснить гарантии доставки и зачем нужна идемпотентность;
- выбрать между командой, событием и запросом и между событием-уведомлением и событием с состоянием.

## Два стиля общения

Аналогия: телефон и электронная почта. Звонок (**синхронный вызов**) работает, пока абонент на связи: ответ приходит сразу, но если абонент занят, разговор не состоится. Письмо (**асинхронное сообщение**) отправляется и ждёт в ящике, пока адресат не прочитает; отправитель продолжает работу, но ответа сразу не получит.

```mermaid
flowchart LR
    subgraph Sync["Синхронно"]
        A1[заказы] -- запрос --> B1[почта]
        B1 -- ответ --> A1
    end
    subgraph Async["Асинхронно"]
        A2[заказы] -- сообщение --> Q[(очередь)]
        Q --> B2[почта]
    end
```

| Свойство | Синхронный вызов (REST, gRPC) | Асинхронное сообщение (очередь, топик) |
|---|---|---|
| связь во времени | оба сервиса должны быть доступны сейчас | получатель может быть недоступен |
| ответ | сразу | позже или отдельным сообщением |
| доступность цепочки | произведение доступностей | зависит от брокера |
| порядок и дубликаты | простые | нужно продумать |
| отладка | прямой след вызова | нужна сквозная трассировка |
| подходит для | запросов пользователя, чтения данных | уведомлений, интеграций, фоновой работы |

## Опыт: что происходит, когда зависимость недоступна

Заказ должен отправить письмо подтверждения. В первом варианте письмо отправляется внутри запроса, во втором заказ публикует сообщение в очередь, а отправку делает отдельный потребитель.

```python
from collections import deque

class Mailer:
    def __init__(self): self.up = True; self.sent = []
    def send(self, to):
        if not self.up: raise ConnectionError("mailer is down")
        self.sent.append(to)

def place_order_sync(order_id, mailer):
    # the confirmation e-mail is part of the request
    mailer.send(f"customer-of-{order_id}")
    return f"order {order_id} placed"

class Broker:
    def __init__(self): self.queue = deque()
    def publish(self, msg): self.queue.append(msg)

def place_order_async(order_id, broker):
    broker.publish({"type": "OrderPlaced", "order_id": order_id})
    return f"order {order_id} placed"

def deliver(broker, mailer):
    while broker.queue:
        msg = broker.queue[0]
        try:
            mailer.send(f"customer-of-{msg['order_id']}")
        except ConnectionError:
            return                      # keep the message, try again later
        broker.queue.popleft()

mailer, broker = Mailer(), Broker()
mailer.up = False
try:
    print(place_order_sync(1, mailer))
except ConnectionError as e:
    print("sync:  order failed:", e)
print("async:", place_order_async(2, broker), "| queued:", len(broker.queue))
deliver(broker, mailer)
print("while mailer is down: queued", len(broker.queue), "sent", len(mailer.sent))
mailer.up = True
deliver(broker, mailer)
print("after recovery:       queued", len(broker.queue), "sent", len(mailer.sent))
```

Вывод:

```text
sync:  order failed: mailer is down
async: order 2 placed | queued: 1
while mailer is down: queued 1 sent 0
after recovery:       queued 0 sent 1
```

### Разбор

- Синхронный вариант: почтовый сервис недоступен, и **заказ не оформлен**, хотя к заказу письмо отношения не имеет. Доступность оформления заказа теперь не выше доступности почты.
- Асинхронный вариант: заказ оформлен (`order 2 placed`), сообщение лежит в очереди (`queued: 1`).
- Пока почта недоступна, сообщение остаётся в очереди (`queued 1 sent 0`): потребитель не удаляет его, пока отправка не удалась.
- После восстановления сообщение доставлено (`queued 0 sent 1`). Пользователь получил письмо с задержкой, но заказ не пострадал.
- Цена асинхронности: письмо может прийти позже, а ошибку отправки заказ не увидит. Для письма это допустимо, для проверки платёжной карты — нет.

## Гарантии доставки и дубликаты

Асинхронный обмен упирается в вопрос: что делать, если сообщение или подтверждение потерялось? Три варианта:

| Гарантия | Как устроено | Чем платит |
|---|---|---|
| не более одного раза (at-most-once) | отправил и забыл | сообщения теряются |
| не менее одного раза (at-least-once) | повторять, пока не придёт подтверждение | дубликаты |
| ровно один раз (exactly-once) | на практике: «не менее раза» плюс идемпотентная обработка | сложность и накладные расходы |

```python
import random

def run(retries: int, loss: float, seed=5, messages=1000):
    """The channel loses messages or acknowledgements; the sender retries until acked."""
    rnd = random.Random(seed)
    delivered = {}          # message id -> how many times the consumer processed it
    for mid in range(messages):
        for _ in range(1 + retries):
            if rnd.random() >= loss:                 # message reaches the consumer
                delivered[mid] = delivered.get(mid, 0) + 1
                if rnd.random() >= loss:             # ack reaches the sender
                    break
    lost = messages - len(delivered)
    dup = sum(1 for n in delivered.values() if n > 1)
    return lost, dup

for retries in (0, 3):
    lost, dup = run(retries, 0.2)
    kind = "at-most-once " if retries == 0 else "at-least-once"
    print(f"{kind} retries={retries}: lost={lost}, duplicated={dup}")

# An idempotent consumer remembers processed ids, so duplicates do no harm.
rnd = random.Random(5)
processed, effects = set(), 0
def handle(mid):
    global effects
    if mid in processed: return
    processed.add(mid); effects += 1
for mid in range(1000):
    for _ in range(4):
        if rnd.random() >= 0.2:
            handle(mid)
            if rnd.random() >= 0.2: break
print("idempotent consumer: effects =", effects, "of 1000")
```

Вывод:

```text
at-most-once  retries=0: lost=209, duplicated=0
at-least-once retries=3: lost=0, duplicated=195
idempotent consumer: effects = 1000 of 1000
```

### Разбор

- Без повторов канал с потерей 20 % теряет 209 сообщений из 1000 (`lost=209`), зато дубликатов нет.
- Три повтора устраняют потери (`lost=0`), но приводят к дубликатам: 195 сообщений обработаны дважды (подтверждение потерялось, и отправитель отправил сообщение снова).
- **Идемпотентный потребитель** запоминает идентификаторы обработанных сообщений и пропускает повторные: результат — ровно 1000 эффектов из 1000. Идемпотентность превращает «не менее раза» в «ровно один раз» по эффекту.
- Вывод: потери и дубликаты — две стороны одной проблемы. Выбирают «не менее раза» и делают потребителей идемпотентными. Паттерны вокруг этого (inbox, outbox) — в модуле 07 · Саги и согласованность.

## Команда, событие, запрос

Сообщения бывают трёх видов, и название вида подсказывает ответственность:

| Вид | Смысл | Получатель | Пример |
|---|---|---|---|
| команда (command) | «сделай» | один, известный | `ReserveStock` |
| событие (event) | «произошло» | неизвестное число подписчиков | `OrderPlaced` |
| запрос (query) | «дай данные» | один, ждём ответ | `GetPrice` |

Событие описывает **факт в прошедшем времени**, отправитель не знает, кто подпишется и что сделает. Это развязывает сервисы: новые подписчики добавляются без изменения издателя. Команда же создаёт зависимость от получателя: отправитель знает его.

## Что положить в событие

Событие `OrderPlaced` можно сделать «лёгким» (только идентификаторы) или «с состоянием» (с нужными данными).

```python
# Event notification vs event-carried state transfer: how many calls does the consumer make back?
CUSTOMERS = {7: {"name": "Ada", "email": "ada@example.com"}}
calls_back = 0

def customer_api(customer_id):
    global calls_back
    calls_back += 1
    return CUSTOMERS[customer_id]

def on_notification(event):                 # event carries only ids
    customer = customer_api(event["customer_id"])
    return customer["email"]

def on_state_transfer(event):               # event carries what the consumer needs
    return event["customer_email"]

n = 1000
for _ in range(n):
    on_notification({"type": "OrderPlaced", "order_id": 1, "customer_id": 7})
print("notification:   calls back =", calls_back)
calls_back = 0
for _ in range(n):
    on_state_transfer({"type": "OrderPlaced", "order_id": 1, "customer_id": 7, "customer_email": "ada@example.com"})
print("state transfer: calls back =", calls_back)
```

Вывод:

```text
notification:   calls back = 1000
state transfer: calls back = 0
```

### Разбор

- **Событие-уведомление**: потребитель при каждом событии звонит обратно в сервис клиентов за адресом: 1000 событий — 1000 обратных вызовов. Асинхронность пропала: потребитель снова зависит от доступности чужого сервиса.
- **Событие с переносом состояния**: адрес лежит в самом событии, обратных вызовов нет. Цена — события крупнее, а потребители хранят копии данных (см. 04 · Данные в микросервисах).
- Правило: если потребителю почти всегда нужны те же данные, их включают в событие; иначе используют уведомление с идентификатором.

## Что делать, пока ждём ответа

У каждого синхронного вызова должен быть **таймаут** — предел ожидания. Без него медленная зависимость удерживает потоки и соединения вызывающего, очередь запросов растёт, и сбой одного сервиса каскадом валит остальные. Таймаут выбирают меньше, чем общий бюджет запроса: если пользователь ждёт максимум две секунды, а цепочка из четырёх вызовов, то на каждый нельзя отводить больше нескольких сотен миллисекунд. Что делать по истечении таймаута, решает бизнес: повторить, вернуть запасное значение (например, цену из кэша) или честно сообщить об ошибке. Эти приёмы разобраны в модуле 06 · Устойчивость.

## Когда использовать

| Ситуация | Стиль |
|---|---|
| пользователь ждёт ответ и нужны данные сейчас | синхронный запрос (REST, gRPC) |
| событие бизнеса, которое интересует многих | событие через брокер |
| задача для одного исполнителя, которая может подождать | команда в очереди |
| тяжёлая фоновая обработка | очередь с потребителями и повторами |
| не подходит: операция, где нужен ответ о результате сразу (проверка карты) | синхронный вызов; не прятать его за очередью |

Сравнение технологий:

| Критерий | REST (HTTP) | gRPC | Очередь (RabbitMQ) | Журнал событий (Kafka) |
|---|---|---|---|---|
| стиль | запрос-ответ | запрос-ответ, потоки | сообщения | события, повторное чтение |
| контракт | OpenAPI | `.proto`, строгий | формат сообщения | схема событий |
| скорость | средняя | высокая | высокая | высокая пропускная способность |
| хорошо для | внешние API | вызовы между сервисами | задачи, маршрутизация | потоки событий, аналитика |

Подробности технологий — в треках [gRPC](../../../grpc-and-protobuf/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md), [Kafka](../../../kafka/overview.ru.md); теория доставки — в [распределённых системах](../../../distributed-systems/modules/03-communication/overview.ru.md).

## Попробуйте сами

1. В модели доставки поставьте потерю `0.5`. Что произойдёт с потерями и дубликатами при трёх повторах?
2. Измените `deliver` так, чтобы сообщение удалялось из очереди до отправки. Что случится при недоступной почте?
3. В `eventstate` добавьте в событие-уведомление ещё одно нужное потребителю поле (`name`). Сколько вызовов назад?

<details><summary>Ответы</summary>

1. Потери вырастут до 65 сообщений из 1000 (все четыре попытки не дошли, вероятность около 6 %), а дубликатов станет 330: подтверждение теряется в половине случаев. Без повторов потерь было бы 525 и ни одного дубликата. Чем хуже канал, тем нужнее идемпотентность.
2. Сообщение будет потеряно: удалили до подтверждённой отправки, а отправка не удалась. Удалять нужно после успеха (как сделано в примере).
3. Число вызовов назад не изменится (1000): одно поле не делает уведомление «тяжёлым». Вызов назад нужен как раз потому, что данных в событии нет; как только их добавляют в событие, вызовы исчезают.

</details>

## Типичные ошибки новичков

- ❌ Цепочка синхронных вызовов «по привычке»: доступность и задержки перемножаются.
- ❌ Асинхронный обмен без идемпотентности: дубликаты ломают данные.
- ❌ Событие как команда: «ОтправьПисьмо» вместо «ЗаказОформлен»; издатель привязан к получателю.
- ❌ Удалять сообщение до успешной обработки.
- ❌ Прятать за очередью операцию, результат которой нужен пользователю сразу.

## Итоги

- Синхронный вызов проще, но связывает сервисы во времени; асинхронное сообщение развязывает их ценой задержки и сложности.
- Гарантия «не менее раза» даёт дубликаты; идемпотентный потребитель делает их безвредными.
- Команда адресована одному получателю, событие сообщает факт всем заинтересованным.
- Событие с состоянием убирает обратные вызовы, но создаёт копии данных.
- Стиль выбирают по задаче: пользователю синхронно, фону и интеграции — асинхронно.

**Дальше:** где хранить данные при таком общении и как получать данные чужих сервисов — в модуле 04 · Данные в микросервисах; как защититься от сбоев вызовов — в модуле 06 · Устойчивость.

## Связанные материалы

- [Предыдущий модуль: декомпозиция](../02-decomposition/overview.ru.md)
- Следующий модуль: 04 · Данные в микросервисах
- [Коммуникация в распределённых системах](../../../distributed-systems/modules/03-communication/overview.ru.md)
- [Обмен сообщениями и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md), [gRPC](../../../grpc-and-protobuf/overview.ru.md)

## Источники

- [Microservices.io. Communication style](https://microservices.io/patterns/communication-style/messaging.html)
- [Microsoft. Interservice communication](https://learn.microsoft.com/azure/architecture/microservices/design/interservice-communication)
- [Fowler. What do you mean by Event-Driven?](https://martinfowler.com/articles/201701-event-driven.html)

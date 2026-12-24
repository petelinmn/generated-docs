---
title: "Саги и согласованность: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Саги и согласованность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В монолите оформление заказа — одна транзакция: либо всё, либо ничего ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)). Когда склад, заказы и оплата — отдельные сервисы с отдельными базами ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)), общей транзакции нет, а каждый шаг может не удаться ([06 · Устойчивость](../06-resilience/overview.ru.md)). Модуль учит выполнять такие операции согласованно: откатывать их действиями-компенсациями и надёжно рассылать события.

Из прошлых модулей нужны база на сервис ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)), асинхронные сообщения и идемпотентность ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) и устойчивость вызовов ([06 · Устойчивость](../06-resilience/overview.ru.md)). К концу модуля читатель умеет:

- описать сагу, шаги и компенсации и выполнить её на модели;
- объяснить, чем хореография отличается от оркестрации;
- использовать transactional outbox, чтобы не терять события, и понимать, почему нужны идемпотентные потребители.

## Почему нельзя «одну транзакцию» на несколько сервисов

Аналогия: свадебное агентство. Нужно заказать зал, ресторан и фотографа. Заказ идёт по очереди; если фотограф отказал, зал и ресторан отменяют (с возвратом задатка). «Одной транзакции» на все три компании нет: каждая решает за себя.

Формально можно использовать **двухфазный коммит** (two-phase commit): координатор спрашивает всех участников «готовы?», потом командует «фиксируйте». Но участники держат блокировки на всё время опроса, координатор — единая точка отказа, а сам протокол плохо переносит сбои сети. В микросервисах его почти не применяют ([распределённые транзакции](../../../distributed-systems/modules/10-distributed-transactions/overview.ru.md)). Вместо него — **сага**.

## Сага: шаги и компенсации

**Сага** (saga) — последовательность локальных транзакций, по одной в каждом сервисе. Если шаг не удался, выполняются **компенсации**: действия, отменяющие результат ранее выполненных шагов, в обратном порядке.

```mermaid
flowchart LR
    A[резерв склада] --> B[создать заказ] --> C[списать оплату]
    C -. отказ .-> CB[отменить заказ]
    CB --> CA[освободить резерв]
```

```python
class SagaFailed(Exception): pass

def run_saga(steps, log):
    """steps: list of (name, action, compensation). On failure undo completed steps in reverse order."""
    done = []
    for name, action, compensate in steps:
        try:
            action()
            log.append(f"do   {name}")
            done.append((name, compensate))
        except Exception as e:
            log.append(f"FAIL {name}: {e}")
            for done_name, comp in reversed(done):
                comp()
                log.append(f"undo {done_name}")
            raise SagaFailed(name) from e
    return "completed"

state = {"stock": 5, "order": None, "paid": False}
def reserve():   state["stock"] -= 1
def release():   state["stock"] += 1
def create():    state["order"] = "created"
def cancel():    state["order"] = "cancelled"
def charge():    raise RuntimeError("card declined")
def refund():    state["paid"] = False

steps = [("reserve stock", reserve, release), ("create order", create, cancel), ("charge card", charge, refund)]
log = []
try:
    run_saga(steps, log)
except SagaFailed as e:
    print("saga failed at:", e)
print("\n".join(log))
print("final state:", state)
```

Вывод:

```text
saga failed at: charge card
do   reserve stock
do   create order
FAIL charge card: card declined
undo create order
undo reserve stock
final state: {'stock': 5, 'order': 'cancelled', 'paid': False}
```

### Разбор

- Выполнены два шага (`do reserve stock`, `do create order`), третий упал (`FAIL charge card: card declined`).
- Затем компенсации в обратном порядке: сначала `undo create order`, потом `undo reserve stock`. Порядок обратный, потому что шаги могли зависеть друг от друга.
- Итоговое состояние: остаток 5 (резерв возвращён), заказ `cancelled`. Заказ не исчез: компенсация — **новое бизнес-действие** (отмена), а не откат. Пока сага шла, в системе были видимые промежуточные состояния (резерв без оплаты).
- Отличие от транзакции базы: у транзакции нет «видимого» промежутка, у саги есть. Поэтому в бизнесе нужны статусы вроде «ожидает оплаты» и защита от параллельных операций над той же сущностью.
- Компенсация сама может не удаться, поэтому она должна быть идемпотентной и повторяться до успеха.

## Хореография и оркестрация

Сагу можно координировать двумя способами.

**Хореография** (choreography): центра нет, каждый сервис слушает события и публикует свои.

```python
# Choreography: no coordinator, services react to each other's events.
from collections import defaultdict

CARD_OK = True
handlers = defaultdict(list)
log = []
def on(event):
    def deco(fn): handlers[event].append(fn); return fn
    return deco
def publish(event, **data):
    log.append(event)
    for h in handlers[event]: h(**data)

@on("OrderPlaced")
def stock_reserve(order_id):
    publish("StockReserved", order_id=order_id)

@on("StockReserved")
def billing_charge(order_id):
    publish("PaymentTaken" if CARD_OK else "PaymentFailed", order_id=order_id)

@on("PaymentFailed")
def stock_release(order_id):
    publish("StockReleased", order_id=order_id)

@on("PaymentTaken")
def shipping_start(order_id):
    publish("ShipmentCreated", order_id=order_id)

publish("OrderPlaced", order_id=1)
print("happy path:", " -> ".join(log)); log.clear()

CARD_OK = False                      # the card is declined
publish("OrderPlaced", order_id=2)
print("card declined:", " -> ".join(log))
```

Вывод:

```text
happy path: OrderPlaced -> StockReserved -> PaymentTaken -> ShipmentCreated
card declined: OrderPlaced -> StockReserved -> PaymentFailed -> StockReleased
```

### Разбор

- Счастливый путь: `OrderPlaced → StockReserved → PaymentTaken → ShipmentCreated`. Никто не вызывал другого напрямую: каждый сервис реагировал на событие.
- Отказ оплаты: `PaymentFailed → StockReleased`. Компенсация (освободить резерв) запускается событием, а не координатором.
- Плюс: сервисы слабо связаны, добавить подписчика (например, аналитику) можно без изменений остальных.
- Минус: логика саги размазана по обработчикам, и по логам трудно понять, где шаг и что будет дальше. С ростом числа шагов хореография превращается в «спагетти из событий».

**Оркестрация** (orchestration): центральный компонент, **оркестратор**, знает шаги, посылает команды и решает, что делать при отказе (как `run_saga` выше). Плюс: весь процесс в одном месте, легко менять и наблюдать. Минус: оркестратор — ещё один компонент, и важно не вложить в него бизнес-правила сервисов.

| Критерий | Хореография | Оркестрация |
|---|---|---|
| связь сервисов | слабая | сервисы связаны с оркестратором |
| видимость процесса | размазана по сервисам | в одном месте |
| число шагов | подходит для 2–4 | подходит для длинных процессов |
| риск | цикл событий, «спагетти» | оркестратор-«бог» |
| изменения процесса | в нескольких сервисах | в оркестраторе |

## Надёжная публикация событий: outbox

Сага опирается на события, но как гарантировать, что событие опубликовано, если сервис записал изменения в базу? Наивно: записать в базу, затем отправить в брокер. Между этими двумя действиями процесс может упасть, а брокер — быть недоступен.

```python
import sqlite3

def make_db():
    db = sqlite3.connect(":memory:")
    db.executescript("""
        CREATE TABLE orders (id INTEGER PRIMARY KEY, status TEXT);
        CREATE TABLE outbox (id INTEGER PRIMARY KEY AUTOINCREMENT, event TEXT, sent INTEGER DEFAULT 0);
    """)
    return db

class Broker:
    def __init__(self): self.up = True; self.messages = []
    def publish(self, msg):
        if not self.up: raise ConnectionError("broker down")
        self.messages.append(msg)

# 1. Dual write: save the order, then publish. A crash in between loses the event.
db, broker = make_db(), Broker()
db.execute("INSERT INTO orders VALUES (1, 'placed')"); db.commit()
broker.up = False
try:
    broker.publish("OrderPlaced:1")
except ConnectionError:
    pass
print("dual write: order saved =", db.execute("SELECT COUNT(*) FROM orders").fetchone()[0],
      "| events published =", len(broker.messages), "(event lost)")

# 2. Outbox: the event is written in the same transaction as the order; a relay publishes it later.
db, broker = make_db(), Broker()
with db:
    db.execute("INSERT INTO orders VALUES (1, 'placed')")
    db.execute("INSERT INTO outbox (event) VALUES ('OrderPlaced:1')")
broker.up = False

def relay():
    for row_id, event in db.execute("SELECT id, event FROM outbox WHERE sent = 0").fetchall():
        try:
            broker.publish(event)
        except ConnectionError:
            return "broker down, will retry"
        db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (row_id,)); db.commit()
    return "relayed"

print("outbox, broker down:", relay(), "| published =", len(broker.messages))
broker.up = True
print("outbox, broker up:  ", relay(), "| published =", len(broker.messages))

# The relay may crash after publishing but before marking 'sent': the event is published twice.
db.execute("UPDATE outbox SET sent = 0"); db.commit()
relay()
print("after a relay crash and restart: published =", len(broker.messages), "(duplicate -> consumer must be idempotent)")
```

Вывод:

```text
dual write: order saved = 1 | events published = 0 (event lost)
outbox, broker down: broker down, will retry | published = 0
outbox, broker up:   relayed | published = 1
after a relay crash and restart: published = 2 (duplicate -> consumer must be idempotent)
```

### Разбор

- **Двойная запись**: заказ сохранён (`order saved = 1`), но публикация не удалась, событие потеряно (`events published = 0`). Данные в базе есть, а остальные сервисы ничего не узнают.
- **Transactional outbox**: событие записывается в таблицу `outbox` той же транзакцией, что и заказ: оба результата либо сохраняются, либо нет. Отдельный процесс (ретранслятор, relay) читает непромаркированные записи и публикует их.
- Брокер недоступен — ретранслятор не может отправить (`broker down, will retry`), запись остаётся неотправленной. После восстановления событие уходит (`published = 1`).
- Если ретранслятор упал после публикации, но до пометки «отправлено», событие уйдёт повторно (`published = 2`). Это гарантия «не менее одного раза», поэтому потребитель обязан быть **идемпотентным**, например хранить идентификаторы обработанных сообщений в таблице входящих (inbox) в одной транзакции с результатом ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)).

## Сценарий: оформление заказа шаг за шагом

Рассмотрим заказ интернет-магазина с точки зрения трёх сервисов: склад, заказы, оплата. Клиент нажимает «Оплатить», и система должна выполнить цепочку действий, каждое из которых меняет данные в своём сервисе.

| Шаг | Сервис | Действие | Компенсация |
|---|---|---|---|
| 1 | склад | зарезервировать товар | освободить резерв |
| 2 | заказы | создать заказ в статусе «ожидает оплаты» | пометить заказ отменённым |
| 3 | оплата | списать деньги | вернуть деньги |
| 4 | заказы | подтвердить заказ | — (шаг последний) |

Порядок выбран не случайно. Сначала идут шаги, которые легко отменить (резерв, заказ в ожидании), затем шаг с реальными деньгами. Если оплата стоит в середине, а за ней идут шаги, которые могут упасть, потребуется возвращать деньги — это дороже и неприятнее для клиента. Общее правило: необратимые действия ставят как можно позже.

### Что видит клиент и система между шагами

Пока сага выполняется, заказ существует в промежуточном состоянии. Именно поэтому заказу нужен статус («ожидает оплаты»), а не сразу «оформлен»: страница «Мои заказы» и сервис доставки должны отличать завершённое от незавершённого. Если доставка получит заказ до подтверждения оплаты, товар уйдёт неоплаченным. Поэтому события, которые запускают дальнейшие процессы (например, `OrderConfirmed`), публикуют только в конце саги.

### Что делать, если сервис недоступен посреди саги

Падение шага — не единственная проблема. Сервис оплаты может принять запрос, списать деньги и не успеть ответить. Оркестратор не знает, что произошло: платёж выполнен или нет. Повторить запрос без защиты — значит рискнуть списать деньги дважды. Поэтому каждый шаг получает **идентификатор операции**, а принимающий сервис запоминает уже выполненные: повтор с тем же идентификатором возвращает прежний результат ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)). Именно сочетание повторов ([06 · Устойчивость](../06-resilience/overview.ru.md)) и идемпотентности делает сагу надёжной.

### Как выбрать между оркестрацией и хореографией для заказа

Для четырёх шагов с компенсациями подходят оба варианта. Хореография удобна, если процесс простой и к нему могут присоединяться другие подписчики (аналитика, рассылка). Оркестрация удобна, если нужно видеть состояние каждого заказа, ставить таймауты («оплата не пришла за 15 минут — отменить заказ») и менять порядок шагов в одном месте. На практике магазины часто начинают с хореографии, а при росте числа шагов переходят к оркестратору.

### Что наблюдать

Для работающей саги нужны метрики: сколько саг запущено, сколько завершено успешно, сколько компенсировано и сколько «зависло» дольше допустимого времени. Рост числа компенсаций — сигнал о проблеме в одном из сервисов; рост числа зависших — признак потерянных сообщений или упавшего оркестратора ([09 · Наблюдаемость](../09-observability/overview.ru.md)).

## Когда использовать

| Ситуация | Подход |
|---|---|
| операция меняет данные в 2–4 сервисах, шаги отменимы | сага, хореография |
| длинный процесс с ветвлениями | оркестрация |
| нужно публиковать событие после изменения данных | transactional outbox |
| шаг нельзя отменить (письмо отправлено) | ставить такие шаги в конец саги |
| не подходит: операция требует строгой изоляции и атомарности | оставить в одном сервисе |

Сравнение подходов:

| Критерий | Распределённая транзакция (2PC) | Сага | Одна операция в одном сервисе |
|---|---|---|---|
| атомарность | да | нет (компенсации) | да |
| изоляция | да | нет (видны промежуточные состояния) | да |
| блокировки | долгие | нет | короткие |
| независимость сервисов | низкая | высокая | не нужна |
| сложность | протокол и координатор | компенсации и состояния | минимальная |

Теория согласованности — в [распределённых системах](../../../distributed-systems/modules/10-distributed-transactions/overview.ru.md) и [system design](../../../system-design/modules/10-distributed-transactions/overview.ru.md).

## Попробуйте сами

1. В модели саги сделайте так, чтобы падал второй шаг (`create order`). Какие компенсации выполнятся?
2. Что произойдёт с событием, если ретранслятор сначала пометит запись «отправлено», а потом опубликует и упадёт между ними?
3. Добавьте в хореографии подписчика, который считает метрики по `PaymentTaken`. Нужно ли менять остальные сервисы?

<details><summary>Ответы</summary>

1. Только `undo reserve stock`: компенсируются лишь выполненные шаги, а упавший шаг и последующие не выполнялись.
2. Событие потеряется: запись уже помечена, а публикации не было. Поэтому порядок такой: сначала публикация, затем пометка (с риском дубликата, который гасит идемпотентный потребитель).
3. Нет: подписчик просто слушает событие. Это достоинство хореографии.

</details>

## Типичные ошибки новичков

- ❌ Считать компенсацию откатом: она действие, и промежуточные состояния видны.
- ❌ Двойная запись «в базу, затем в брокер» без outbox.
- ❌ Неидемпотентные компенсации и потребители: повтор ломает данные.
- ❌ Ставить неотменяемый шаг в начало саги.
- ❌ Оркестратор с бизнес-правилами сервисов.

## Итоги

- Операцию через несколько сервисов выполняют сагой: локальные транзакции плюс компенсации в обратном порядке.
- Компенсация — бизнес-действие; промежуточные состояния видны, изоляции нет.
- Хореография слабо связывает сервисы, оркестрация делает процесс видимым.
- Outbox записывает событие в той же транзакции, ретранслятор публикует «не менее одного раза».
- Потребители и компенсации должны быть идемпотентными.

**Дальше:** как строить систему целиком на событиях (event sourcing, CQRS) — в модуле [08 · Событийная архитектура](../08-event-driven/overview.ru.md); как наблюдать за сагой — в модуле [09 · Наблюдаемость](../09-observability/overview.ru.md).

## Связанные материалы

- [Предыдущий модуль: устойчивость](../06-resilience/overview.ru.md)
- Следующий модуль: [08 · Событийная архитектура](../08-event-driven/overview.ru.md)
- [Распределённые транзакции в system design](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Распределённые транзакции (теория)](../../../distributed-systems/modules/10-distributed-transactions/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md)

## Источники

- [Microservices.io. Saga](https://microservices.io/patterns/data/saga.html)
- [Microservices.io. Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [Microsoft. Saga distributed transactions pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Garcia-Molina, Salem. Sagas (1987)](https://www.cs.cornell.edu/andru/cs711/2002fa/reading/sagas.pdf)

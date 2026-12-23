---
title: "Событийно-ориентированная архитектура: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Событийно-ориентированная архитектура: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Раньше сервисы хранили текущее состояние и вызывали друг друга ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)). В модуле 07 события уже были способом координации саги ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)). Здесь событие становится основой хранения данных и построения представлений. К концу модуля читатель умеет:

- различать событие, команду и запрос;
- восстанавливать состояние из журнала событий (event sourcing);
- строить модель чтения проекцией (CQRS) и объяснять, чем она оплачивается;
- понимать, зачем нужны версии событий.

Из прошлых модулей нужны событийное взаимодействие ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)), итоговая согласованность ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) и надёжная публикация событий ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)).

## Событие, команда, запрос

Аналогия: банковская выписка. Выписка не хранит «остаток 70», а перечисляет операции: «пополнение +100», «покупка −30». Остаток считают сложением.

- **Команда** (command) — просьба что-то сделать: `PayOrder`. Может быть отклонена.
- **Событие** (event) — факт, который уже произошёл: `OrderPaid`. Название в прошедшем времени, отменить нельзя, можно только добавить новое событие.
- **Запрос** (query) — вопрос о состоянии: «сколько потратил клиент?».

## Event sourcing

В обычной модели хранят текущее состояние и перезаписывают его. **Event sourcing** хранит не состояние, а журнал событий; состояние получают **свёрткой** (fold): применяют события по порядку к пустому состоянию.

```mermaid
flowchart LR
    E1[OrderPlaced] --> E2[ItemAdded] --> E3[OrderPaid]
    E1 & E2 & E3 --> S[Текущее состояние]
```

```python
# Event sourcing: state is a fold over an append-only event log.
events = []

def append(kind, **data):
    events.append({"seq": len(events) + 1, "kind": kind, **data})

def apply(state, e):
    if e["kind"] == "OrderPlaced":
        return {"status": "placed", "items": dict(e["items"])}
    if e["kind"] == "ItemAdded":
        items = dict(state["items"])
        items[e["sku"]] = items.get(e["sku"], 0) + e["qty"]
        return {**state, "items": items}
    if e["kind"] == "OrderPaid":
        return {**state, "status": "paid"}
    return state

def replay(upto=None):
    state = {}
    for e in events[:upto]:
        state = apply(state, e)
    return state

append("OrderPlaced", items={"book": 1})
append("ItemAdded", sku="pen", qty=2)
append("OrderPaid")
print("now      :", replay())
print("after 2  :", replay(2))
print("log size :", len(events))
```

Вывод:

```text
now      : {'status': 'paid', 'items': {'book': 1, 'pen': 2}}
after 2  : {'status': 'placed', 'items': {'book': 1, 'pen': 2}}
log size : 3
```

### Разбор

- `now` — состояние после всех трёх событий: заказ оплачен, в нём книга и две ручки.
- `after 2` — состояние на момент после двух событий: статус ещё `placed`. Перемотка во времени получилась бесплатно: достаточно применить не все события.
- Журнал только дополняется (`append`), события не меняются. Исправление ошибки — новое событие, а не правка старого.
- Функция `apply` чистая: из состояния и события получается новое состояние. Поэтому свёртка детерминирована.

Что это даёт: полный аудит (кто и что менял), возможность отладки (воспроизвести), построение любых новых представлений из прошлых событий. Цена: журнал растёт, запросы «текущее состояние» требуют свёртки или проекции.

## CQRS и проекции

Читать журнал для каждого запроса неудобно. **CQRS** (command query responsibility segregation) разделяет **модель записи**, которая принимает команды и добавляет события, и **модель чтения**, оптимизированную под запросы. Модель чтения строит **проекция**: процесс, который читает события и обновляет удобную таблицу.

```python
# CQRS: a write model appends events, a read model is a projection built from them.
log = []
read_model = {}      # customer -> total spent (denormalised for queries)
checkpoint = 0       # how many events the projection has consumed

def command_pay(order_id, customer, amount):
    log.append({"kind": "OrderPaid", "order": order_id, "customer": customer, "amount": amount})

def project():
    global checkpoint
    while checkpoint < len(log):
        e = log[checkpoint]
        if e["kind"] == "OrderPaid":
            read_model[e["customer"]] = read_model.get(e["customer"], 0) + e["amount"]
        checkpoint += 1

command_pay(1, "ada", 30)
command_pay(2, "ada", 20)
command_pay(3, "bob", 10)
print("before projection:", read_model)
project()
print("after projection :", read_model)

# Rebuild from scratch: a projection is disposable.
read_model.clear(); checkpoint = 0
project()
print("rebuilt          :", read_model)
```

Вывод:

```text
before projection: {}
after projection : {'ada': 50, 'bob': 10}
rebuilt          : {'ada': 50, 'bob': 10}
```

### Разбор

- После команд журнал заполнен, но модель чтения пуста (`before projection: {}`): проекция ещё не выполнилась. Это и есть **итоговая согласованность**: чтение отстаёт от записи.
- После `project()` модель содержит суммы по клиентам (`ada: 50`, `bob: 10`).
- Позиция `checkpoint` запоминает, сколько событий уже обработано: проекция продолжает с места остановки, а не с начала.
- Проекцию можно удалить и построить заново (`rebuilt` совпала с исходной): она производна от журнала. Поэтому легко добавить новое представление для нового запроса: достаточно выполнить проекцию над старыми событиями.

## События меняются: версии

Событие хранится годами, а код меняется. Если вместо `name` появилось `first` и `last`, старые события нельзя переписать (журнал неизменяем). Поэтому при чтении старое событие преобразуют к текущей форме: **upcasting**.

```python
# Event schema evolution: an upcaster converts old events to the current shape on read.
stored = [
    {"v": 1, "kind": "CustomerRenamed", "name": "Ada Lovelace"},          # old: one field
    {"v": 2, "kind": "CustomerRenamed", "first": "Ada", "last": "King"},  # new: two fields
]

def upcast(e):
    if e["kind"] == "CustomerRenamed" and e["v"] == 1:
        first, _, last = e["name"].partition(" ")
        return {"v": 2, "kind": e["kind"], "first": first, "last": last}
    return e

for e in stored:
    u = upcast(e)
    print(f"v{e['v']} -> v{u['v']}: {u['first']} {u['last']}")
```

Вывод:

```text
v1 -> v2: Ada Lovelace
v2 -> v2: Ada King
```

### Разбор

- Событие версии 1 содержит одно поле `name`, версии 2 — два поля.
- `upcast` превращает v1 в v2 при чтении (`v1 -> v2: Ada Lovelace`), а события v2 остаются как есть (`v2 -> v2`). Остальной код видит только текущую форму.

## Когда использовать

| Ситуация | Подход |
|---|---|
| нужен аудит, история, перемотка во времени | event sourcing |
| чтение и запись сильно различаются | CQRS с проекциями |
| нужно несколько представлений одних данных | проекции из одного журнала |
| простой CRUD без истории | обычная таблица |
| не подходит: команда не готова к итоговой согласованности | остаться на единой модели |

Сравнение подходов:

| Критерий | CRUD с состоянием | Event sourcing | Журнал аудита рядом с CRUD |
|---|---|---|---|
| история изменений | нет | полная | да (отдельно) |
| новое представление задним числом | нельзя | можно | нельзя |
| сложность | низкая | высокая | средняя |
| чтение текущего состояния | просто | свёртка или проекция | просто |
| удаление данных (GDPR) | просто | сложно | просто |

Событийный обмен между сервисами — [03 · Взаимодействие сервисов](../03-communication/overview.ru.md), брокеры — [Kafka](../../../kafka/overview.ru.md).

## Попробуйте сами

1. В модели event sourcing добавьте событие `ItemAdded` для `book` ещё на 3 штуки. Сколько книг в состоянии?
2. Что произойдёт с проекцией из CQRS, если вызвать `project()` дважды подряд?
3. Что случится, если в `upcast` не обработать версию 1?

<details><summary>Ответы</summary>

1. Четыре: `1 + 3`. Свёртка складывает количества одного товара.
2. Ничего нового: `checkpoint` уже равен длине журнала, поэтому события не обрабатываются повторно.
3. Код, ожидающий `first`/`last`, упадёт на событии v1 (`KeyError`): в старом событии есть только `name`.

</details>

## Типичные ошибки новичков

- ❌ Править события в журнале вместо добавления новых.
- ❌ Называть события командами (`PayOrder` вместо `OrderPaid`).
- ❌ Считать, что чтение сразу видит запись.
- ❌ Применять event sourcing к простому справочнику.
- ❌ Не продумать версии событий.

## Итоги

- Событие — факт в прошедшем времени; команда — просьба; запрос — вопрос.
- Event sourcing хранит журнал событий; состояние — его свёртка.
- CQRS разделяет запись и чтение; чтение строят проекции, их можно перестроить.
- Чтение отстаёт от записи: это итоговая согласованность.
- Старые события приводят к текущей схеме при чтении (upcasting).

**Дальше:** как наблюдать за такой системой — логи, метрики, трассировка — в модуле 09 · Наблюдаемость.

## Связанные материалы

- [Предыдущий модуль: саги и согласованность](../07-sagas-and-consistency/overview.ru.md)
- Следующий модуль: 09 · Наблюдаемость
- [Kafka](../../../kafka/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [Microsoft. Event Sourcing pattern](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [Microsoft. CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
- [Martin Fowler. Event Sourcing](https://martinfowler.com/eaaDev/EventSourcing.html)
- [Martin Fowler. CQRS](https://martinfowler.com/bliki/CQRS.html)

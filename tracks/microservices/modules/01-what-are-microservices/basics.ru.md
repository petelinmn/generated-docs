---
title: "Что такое микросервисы: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 01-what-are-microservices
part: 1
tags: [microservices, monolith, modular-monolith, independent-deployment, distribution-cost]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Что такое микросервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md), [основы распределённых систем](../../../distributed-systems/modules/01-fundamentals/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Первый вопрос любого проекта: делать одно приложение или много маленьких? Ответ «микросервисы, потому что так делают большие компании» — самая частая и дорогая ошибка. Модуль объясняет, что именно меняется при переходе от одного приложения к набору сервисов, что при этом выигрывается и чем оплачивается, и как выбрать подходящий вариант для конкретной системы.

Из прошлых материалов нужны [архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md) (монолит и сервисы как варианты разреза) и [основы распределённых систем](../../../distributed-systems/modules/01-fundamentals/overview.ru.md) (сеть ненадёжна, частичный отказ — норма). Здесь они сводятся в одну картину.

К концу модуля читатель умеет:

- отличить монолит, модульный монолит и микросервисы по трём признакам: единица развёртывания, владение данными, способ общения;
- показать на запускаемых моделях, что именно теряется при выходе за границу процесса: транзакцию, доступность, скорость;
- назвать условия, при которых микросервисы окупаются, и условия, при которых лучше модульный монолит.

**Сквозной пример трека** — интернет-магазин: заказы, склад, оплата, доставка. В этом модуле он живёт монолитом, а затем разрезается на три сервиса.

## Три способа организовать приложение

Аналогия: ресторан. **Монолит** — одна кухня, один повар-универсал или одна бригада, один склад: всё рядом, договориться легко, но во время ремонта закрыта вся кухня, а расширить можно только всю кухню целиком. **Модульный монолит** — та же кухня, но разделённая на цеха (холодный, горячий, кондитерский) с окошками для передачи заказов: границы понятны, а здание одно. **Микросервисы** — сеть отдельных точек: каждая со своей кухней, своим складом и своей командой, заказы между точками возят курьеры. Точки можно открывать и закрывать по одной, но курьер может опоздать, потеряться или привезти заказ дважды.

```mermaid
flowchart TB
    subgraph M["Монолит"]
        direction LR
        A1[заказы] --- B1[склад] --- C1[оплата]
        DB1[(одна база)]
        A1 & B1 & C1 --> DB1
    end
    subgraph MM["Модульный монолит"]
        direction LR
        A2[заказы] -- интерфейс --> B2[склад]
        B2 -- интерфейс --> C2[оплата]
        DB2[(одна база,<br/>таблицы по модулям)]
        A2 & B2 & C2 --> DB2
    end
    subgraph MS["Микросервисы"]
        direction LR
        A3[заказы] -- сеть --> B3[склад]
        A3 -- сеть --> C3[оплата]
        A3 --> D3[(база)]
        B3 --> E3[(база)]
        C3 --> F3[(база)]
    end
```

| Признак | Монолит | Модульный монолит | Микросервисы |
|---|---|---|---|
| единица развёртывания | одна | одна | по одной на сервис |
| данные | общие таблицы | таблицы принадлежат модулям | у каждого сервиса своя база |
| общение частей | вызов функции | вызов через интерфейс модуля | сетевой вызов или сообщение |
| транзакция через части | одна транзакция | одна транзакция (не рекомендуется) | нет, нужны саги |
| отказ одной части | падает всё | падает всё | можно изолировать |

**Микросервис** — небольшой сервис, построенный вокруг одной бизнес-возможности, который владеет своими данными, **разворачивается независимо** (новая версия одного сервиса выпускается без остальных) и общается с другими по сети. Размер в строках кода не определяет: определяют границы ответственности и независимость. Подробнее о том, как проводить эти границы, — в следующем модуле.

## Что даёт монолит: одна транзакция

Начнём с магазина-монолита. Заказ — это три действия: списать товар со склада, создать запись заказа, провести оплату. В одной программе с одной базой все три действия выполняются в **транзакции**: либо все, либо ни одно. Пример использует `sqlite3` из стандартной библиотеки.

```python
"""Monolith: one transaction covers stock, payment and order."""
import sqlite3

def setup() -> sqlite3.Connection:
    db = sqlite3.connect(":memory:")
    db.executescript("""
        CREATE TABLE stock (sku TEXT PRIMARY KEY, qty INTEGER CHECK (qty >= 0));
        CREATE TABLE payments (order_id INTEGER, amount REAL);
        CREATE TABLE orders (id INTEGER PRIMARY KEY, sku TEXT, qty INTEGER);
        INSERT INTO stock VALUES ('book', 5);
    """)
    return db

def place_order(db, sku, qty, amount, card_ok):
    with db:  # one transaction: commit on success, rollback on any exception
        db.execute("UPDATE stock SET qty = qty - ? WHERE sku = ?", (qty, sku))
        cur = db.execute("INSERT INTO orders (sku, qty) VALUES (?, ?)", (sku, qty))
        if not card_ok:
            raise RuntimeError("card declined")
        db.execute("INSERT INTO payments VALUES (?, ?)", (cur.lastrowid, amount))

db = setup()
place_order(db, "book", 2, 40.0, card_ok=True)
try:
    place_order(db, "book", 1, 20.0, card_ok=False)
except RuntimeError as e:
    print("error:", e)
print("stock:", db.execute("SELECT qty FROM stock").fetchone()[0])
print("orders:", db.execute("SELECT COUNT(*) FROM orders").fetchone()[0])
print("payments:", db.execute("SELECT COUNT(*) FROM payments").fetchone()[0])
try:
    place_order(db, "book", 9, 1.0, card_ok=True)
except sqlite3.IntegrityError as e:
    print("error:", e)
print("stock:", db.execute("SELECT qty FROM stock").fetchone()[0])
```

Вывод:

```text
error: card declined
stock: 3
orders: 1
payments: 1
error: CHECK constraint failed: qty >= 0
stock: 3
```

### Разбор

- Заказ с отклонённой картой (`card declined`): внутри `with db:` склад уже уменьшился и заказ записан, но исключение откатывает транзакцию целиком. Поэтому `stock: 3` (было 5, продан один успешный заказ на 2 штуки), `orders: 1`, `payments: 1`: следов неудавшегося заказа нет.
- Попытка заказать 9 штук нарушает ограничение `qty >= 0`: база сама отвергает операцию, и снова остаток `3`.
- Программисту не пришлось писать код «отмены»: атомарность предоставила база. Это скрытое удобство монолита и первое, что исчезает при разрезании.

## Что отнимает сеть: транзакция, доступность, скорость

Теперь тот же магазин, где склад, заказы и оплата — отдельные сервисы с отдельными данными. Вызовы между ними идут по сети, общей транзакции нет.

```python
"""Microservices: each service owns its data; no shared transaction."""
class StockService:
    def __init__(self): self.qty = {"book": 5}
    def reserve(self, sku, n): self.qty[sku] -= n
    def release(self, sku, n): self.qty[sku] += n

class OrderService:
    def __init__(self): self.orders = []
    def create(self, sku, n): self.orders.append((sku, n)); return len(self.orders)

class PaymentService:
    def __init__(self): self.payments = []
    def charge(self, order_id, amount, card_ok):
        if not card_ok:
            raise RuntimeError("card declined")
        self.payments.append((order_id, amount))

stock, orders, payments = StockService(), OrderService(), PaymentService()

def place_order(sku, n, amount, card_ok, compensate=False):
    stock.reserve(sku, n)                      # call 1: committed in the stock service
    order_id = orders.create(sku, n)           # call 2: committed in the order service
    try:
        payments.charge(order_id, amount, card_ok)   # call 3: fails
    except RuntimeError:
        if compensate:                         # undo is now our job
            orders.orders.pop()
            stock.release(sku, n)
        raise

try:
    place_order("book", 1, 20.0, card_ok=False)
except RuntimeError as e:
    print("error:", e)
print("without compensation: stock", stock.qty["book"], "orders", len(orders.orders), "payments", len(payments.payments))
try:
    place_order("book", 1, 20.0, card_ok=False, compensate=True)
except RuntimeError:
    pass
print("with compensation:    stock", stock.qty["book"], "orders", len(orders.orders), "payments", len(payments.payments))
```

Вывод:

```text
error: card declined
without compensation: stock 4 orders 1 payments 0
with compensation:    stock 4 orders 1 payments 0
```

### Разбор

- После первого заказа с отказом оплаты: `stock 4`, `orders 1`, `payments 0`. Склад уменьшил остаток, сервис заказов записал заказ, оплата не прошла, и откатить это одним вызовом нельзя: каждый сервис зафиксировал свою часть сам. Остался «заказ без оплаты» и товар в резерве.
- Второй заказ с `compensate=True` вручную возвращает остаток и убирает заказ, поэтому числа не изменились относительно первого прогона (`4`, `1`, `0`): утечка от первого заказа остаётся, второй вреда не добавил. Такие явные «отмены» называют **компенсациями**, а их оркестрацию — сагой. Компенсацию тоже можно не выполнить: сервис склада может быть недоступен в момент отката.

Вторая потеря — доступность. Если для обработки запроса нужно последовательно вызвать N сервисов, и каждый доступен на 99,9 %, запрос успешен только когда доступны все.

```python
"""The price of a network call: availability and latency add up along a chain."""
import random

def chain_availability(per_service: float, length: int) -> float:
    return per_service ** length

for n in (1, 3, 5, 10, 20):
    a = chain_availability(0.999, n)
    print(f"{n:>2} services in a chain: {a:.4%} available, ~{(1 - a) * 365 * 24 * 60:.0f} min/year down")

random.seed(7)
def simulate(length, p_ok, requests=100_000):
    ok = sum(all(random.random() < p_ok for _ in range(length)) for _ in range(requests))
    return ok / requests
print("simulated, 5 services:", f"{simulate(5, 0.999):.3%}")

IN_PROCESS_MS, NETWORK_MS = 0.001, 2.0
for calls in (1, 5, 10):
    print(f"{calls:>2} sequential calls: in-process {calls * IN_PROCESS_MS:.3f} ms, over network {calls * NETWORK_MS:.1f} ms")
```

Вывод:

```text
 1 services in a chain: 99.9000% available, ~526 min/year down
 3 services in a chain: 99.7003% available, ~1575 min/year down
 5 services in a chain: 99.5010% available, ~2623 min/year down
10 services in a chain: 99.0045% available, ~5232 min/year down
20 services in a chain: 98.0189% available, ~10413 min/year down
simulated, 5 services: 99.502%
 1 sequential calls: in-process 0.001 ms, over network 2.0 ms
 5 sequential calls: in-process 0.005 ms, over network 10.0 ms
10 sequential calls: in-process 0.010 ms, over network 20.0 ms
```

### Разбор

- Доступность цепочки — произведение доступностей: `0,999^5 ≈ 99,50 %`, то есть около 2600 минут простоя в год вместо 526 у одного сервиса. Моделирование на 100 000 запросов дало `99,502 %`, расчёт подтверждён.
- Двадцать сервисов в цепочке опускают систему ниже 98 %. Сервисы по отдельности «надёжны», но система в целом — нет.
- Скорость: вызов функции стоит микросекунды, сетевой вызов — миллисекунды (в модели 2 мс), и при последовательной цепочке задержки складываются: десять вызовов дают 20 мс против 0,01 мс. Реальные задержки зависят от сети и сериализации; важна разница на порядки и то, что она накапливается.

Вывод из трёх опытов: микросервисы **добавляют** сложность, а не убирают её. Они переносят сложность из кода в сеть и в организацию.

## Что дают микросервисы

Если цена такая высокая, зачем они? Выигрыш реален, но он организационный и масштабный, а не «технологический»:

- **Независимые релизы.** Команда склада выпускает новую версию, не согласуя её с командой оплаты. В монолите все изменения идут через общий релизный цикл.
- **Независимое масштабирование.** Каталог читают в сто раз чаще, чем оформляют заказы: можно запустить 20 копий каталога и 2 копии оплаты. Монолит масштабируется целиком.
- **Изоляция сбоев.** Падение рекомендаций не должно ронять оформление заказа — если сервисы спроектированы устойчиво ([модуль 06](../06-resilience/overview.ru.md)).
- **Свободный выбор технологий.** Сервис поиска может быть на другом языке и с другой базой. Это скорее дополнительная возможность, чем цель: слишком разные технологии дороги в поддержке.
- **Ограничение размера кодовой базы.** Новый разработчик понимает один сервис, а не миллион строк.

Все эти выгоды проявляются, когда есть несколько команд, устойчивые границы между частями и зрелая инфраструктура развёртывания и наблюдения.

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| один человек или команда до ~10 человек, продукт ищет рынок | монолит; границы можно провести позже |
| одна команда, но система растёт, части заметно различаются | модульный монолит |
| несколько команд мешают друг другу в одном релизном цикле | микросервисы по границам команд |
| части системы нагружены на порядки по-разному | выделить такие части в сервисы, остальное оставить |
| нужна независимая доступность части (например, приём платежей) | выделить эту часть |
| нет автоматического развёртывания, мониторинга, культуры on-call | не подходит: сначала инфраструктура, [Kubernetes](../../../kubernetes/overview.ru.md), [observability](../../../observability/overview.ru.md) |
| границы предметной области ещё не ясны | не подходит: неправильный разрез дороже, чем отсутствие разреза |

Сравнение с аналогами:

| Критерий | Монолит | Модульный монолит | Микросервисы | Serverless-функции |
|---|---|---|---|---|
| скорость начала разработки | максимальная | высокая | низкая (нужна платформа) | средняя |
| транзакции | свои | свои | нет, только саги | нет |
| независимые релизы | нет | нет | да | да |
| сложность эксплуатации | низкая | низкая | высокая | средняя, зависит от платформы |
| подходит нескольким командам | плохо | средне | хорошо | хорошо |

Стили, их границы и переходы подробнее в треке [system design](../../../system-design/modules/11-architecture-styles/overview.ru.md); теоретическая основа сбоев — в [распределённых системах](../../../distributed-systems/overview.ru.md).

## Модульный монолит как честная альтернатива

Часто лучший ход — не выбирать между крайностями, а сделать монолит с границами микросервисов: модули владеют своими таблицами и общаются через интерфейсы. Тогда, если один модуль «созреет» для выделения, граница уже готова.

```python
"""A modular monolith: modules talk through public interfaces and own their tables."""
import sqlite3

class Catalog:
    """Module 'catalog': owns table catalog_items, exposes price()."""
    def __init__(self, db):
        self._db = db
        db.execute("CREATE TABLE catalog_items (sku TEXT PRIMARY KEY, price REAL)")
        db.execute("INSERT INTO catalog_items VALUES ('book', 20.0)")
    def price(self, sku: str) -> float:
        return self._db.execute("SELECT price FROM catalog_items WHERE sku=?", (sku,)).fetchone()[0]

class Orders:
    """Module 'orders': owns table orders_lines, calls Catalog only through its interface."""
    def __init__(self, db, catalog: Catalog):
        self._db, self._catalog = db, catalog
        db.execute("CREATE TABLE orders_lines (sku TEXT, qty INTEGER, unit_price REAL)")
    def add_line(self, sku, qty):
        self._db.execute("INSERT INTO orders_lines VALUES (?,?,?)", (sku, qty, self._catalog.price(sku)))
    def total(self) -> float:
        return self._db.execute("SELECT SUM(qty*unit_price) FROM orders_lines").fetchone()[0]

db = sqlite3.connect(":memory:")
orders = Orders(db, Catalog(db))
orders.add_line("book", 3)
print("total:", orders.total())
# Later, 'catalog' can move to its own process: only Catalog.price() has to become a network call.
```

Вывод:

```text
total: 60.0
```

Модуль `Orders` не читает таблицу `catalog_items`: цену он получает вызовом `Catalog.price()`. Если каталог станет сервисом, изменится только реализация этого метода (он станет сетевым вызовом, со всеми последствиями из предыдущего раздела), а `Orders` останется прежним. Такой «разрез заранее» дешёв в монолите и очень дорог постфактум.

## Попробуйте сами

1. В `ex3.py` измените доступность сервиса на `0.99`. Сколько процентов даст цепочка из пяти сервисов?
2. В `ex2.py` добавьте четвёртый шаг (сервис доставки) после оплаты, который тоже может отказать. Что нужно откатывать теперь?
3. В `ex5.py` попробуйте в `Orders.total` прочитать `catalog_items` напрямую. Что сломается при выделении каталога в сервис?

<details><summary>Ответы</summary>

1. `0.99 ** 5 ≈ 95,1 %`: почти 18 дней простоя в год. Каждая «девятка» на сервис очень важна.
2. Отказ доставки требует отменить оплату (возврат), заказ и резерв на складе: компенсаций становится три, и их порядок важен. Чем длиннее цепочка, тем сложнее; это одна из причин держать операцию внутри одного сервиса, где возможно.
3. Прямое чтение таблицы чужого модуля создаёт скрытую связь через данные: после выделения каталога такой запрос нельзя выполнить, потому что таблицы в этой базе уже нет. Придётся переписывать `Orders`. Именно поэтому модули общаются только через интерфейсы.

</details>

## Типичные ошибки новичков

- ❌ Выбирать микросервисы «потому что так делают большие компании»: у них сотни команд, у вас — одна.
- ❌ Начинать с десятков сервисов в пустом проекте: границы угадываются неверно, и каждая ошибка стоит дорого.
- ❌ Делить по техническим слоям («сервис базы», «сервис логики») вместо бизнес-границ.
- ❌ Оставить общую базу данных «на время»: сервисы связаны через таблицы, и независимых релизов нет.
- ❌ Считать, что вызов сервиса — это вызов функции: у него другие скорость, сбои и семантика ошибок.

## Итоги

- Три способа организации: монолит, модульный монолит, микросервисы; различаются единицей развёртывания, владением данными и способом общения.
- Монолит даёт одну транзакцию; при разрезании её заменяют саги и компенсации.
- Доступность цепочки — произведение доступностей, задержки складываются.
- Выигрыш микросервисов организационный: независимые релизы, масштабирование и изоляция сбоев при нескольких командах.
- Модульный монолит — безопасная ступень: границы готовы, цена сети не оплачена.

**Дальше:** как выбрать границы, чтобы разрез не пришлось переделывать, — в модуле [02 «Декомпозиция»](../02-decomposition/overview.ru.md); ловушки, закон Конвея и способы принять решение — в [продвинутом уровне](advanced.ru.md).

## Связанные материалы

- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Основы распределённых систем](../../../distributed-systems/modules/01-fundamentals/overview.ru.md)
- [Надёжность](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- Следующий модуль: декомпозиция

## Источники

- [Fowler, Lewis. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Monolithic architecture pattern](https://microservices.io/patterns/monolithic.html)
- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)

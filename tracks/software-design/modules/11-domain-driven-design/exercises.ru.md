---
title: "Упражнения: предметно-ориентированное проектирование"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: предметно-ориентированное проектирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Объект-значение «Email»

**Задача:** реализуйте неизменяемый объект-значение `Email` с проверкой наличия `@`; два одинаковых адреса должны быть равны.

**Ожидаемый результат:** `Email("a@x.io") == Email("a@x.io")` — истина, `Email("oops")` — ошибка.

<details><summary>Подсказка</summary>

`@dataclass(frozen=True)` и проверка в `__post_init__`.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Email:
    value: str
    def __post_init__(self):
        if "@" not in self.value:
            raise ValueError(f"not an email: {self.value}")

print(Email("a@x.io") == Email("a@x.io"))   # True
try:
    Email("oops")
except ValueError as e:
    print(e)   # not an email: oops
```

</details>

## 2. 🟢 Сущность с идентичностью

**Задача:** реализуйте `Customer(id, name)` так, чтобы два объекта с одним `id` были равны, даже если имя разное.

**Ожидаемый результат:** `Customer(1, "A") == Customer(1, "B")` — истина.

<details><summary>Подсказка</summary>

Переопределите `__eq__` и `__hash__`.

</details>

<details><summary>Решение</summary>

```python
class Customer:
    def __init__(self, id, name): self.id, self.name = id, name
    def __eq__(self, o): return isinstance(o, Customer) and o.id == self.id
    def __hash__(self): return hash(self.id)

print(Customer(1, "A") == Customer(1, "B"), len({Customer(1, "A"), Customer(1, "B")}))   # True 1
```

</details>

## 3. 🟡 Агрегат с инвариантом

**Задача:** корзина `Cart` не должна содержать более трёх позиций. Реализуйте метод `add(item)`; список позиций снаружи доступен только для чтения.

**Ожидаемый результат:** четвёртое добавление вызывает ошибку.

<details><summary>Подсказка</summary>

Храните список внутри, наружу отдавайте `tuple`.

</details>

<details><summary>Решение</summary>

```python
class Cart:
    MAX = 3
    def __init__(self): self._items = []
    @property
    def items(self): return tuple(self._items)
    def add(self, item):
        if len(self._items) >= self.MAX:
            raise ValueError("cart is full")
        self._items.append(item)

cart = Cart()
for item in "abc":
    cart.add(item)
try:
    cart.add("d")
except ValueError as e:
    print(e, cart.items)   # cart is full ('a', 'b', 'c')
```

</details>

## 4. 🟡 Доменное событие

**Задача:** при вызове `Account.close()` агрегат должен записать событие `AccountClosed(id)`, а подписчик, получив его, напечатать сообщение.

**Ожидаемый результат:** одна строка с идентификатором счёта.

<details><summary>Подсказка</summary>

Агрегат хранит список событий; после «сохранения» они передаются диспетчеру.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class AccountClosed:
    id: int

class Account:
    def __init__(self, id): self.id, self.events = id, []
    def close(self): self.events.append(AccountClosed(self.id))

def dispatch(events, handlers):
    for e in events:
        for h in handlers:
            h(e)

acc = Account(42)
acc.close()
dispatch(acc.events, [lambda e: print(f"account {e.id} closed")])   # account 42 closed
```

</details>

## 5. 🔴 Два контекста

**Задача:** в контексте «Продажи» клиент — `{id, name, discount}`, в контексте «Рассылка» — `{email, subscribed}`. Напишите слой-переводчик, создающий подписчика рассылки из клиента и его почты.

**Ожидаемый результат:** контексты не импортируют классы друг друга; перевод находится в одном месте.

<details><summary>Подсказка</summary>

Функция-переводчик принимает клиента и почту и возвращает объект рассылки.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass
class SalesCustomer:        # context "Sales"
    id: int
    name: str
    discount: float

@dataclass
class Subscriber:           # context "Mailing"
    email: str
    subscribed: bool

def to_subscriber(customer: SalesCustomer, email: str) -> Subscriber:   # the anti-corruption layer
    return Subscriber(email=email, subscribed=customer.discount > 0)

print(to_subscriber(SalesCustomer(1, "Ann", 0.1), "ann@x.io"))   # Subscriber(email='ann@x.io', subscribed=True)
```

</details>

---
title: "Упражнения: паттерны доступа к данным"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: паттерны доступа к данным

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Репозиторий в памяти

**Задача:** напишите `UserRepository` с методами `add(user)` и `get(id)` на словаре. Бизнес-функция `greet(repo, id)` должна принимать репозиторий параметром.

**Ожидаемый результат:** `greet(repo, 1)` возвращает `"Hello, Ann"`.

<details><summary>Подсказка</summary>

Хранить пользователей в словаре `{id: user}`.

</details>

<details><summary>Решение</summary>

```python
class UserRepository:
    def __init__(self): self._users = {}
    def add(self, user): self._users[user["id"]] = user
    def get(self, id): return self._users.get(id)

def greet(repo, id):
    return f"Hello, {repo.get(id)['name']}"

repo = UserRepository()
repo.add({"id": 1, "name": "Ann"})
print(greet(repo, 1))   # Hello, Ann
```

</details>

## 2. 🟢 DTO без секретов

**Задача:** есть сущность `Customer(id, name, card_number)`. Создайте DTO для API, не содержащее номер карты.

**Ожидаемый результат:** JSON DTO содержит только `id` и `name`.

<details><summary>Подсказка</summary>

Отдельный `dataclass` с двумя полями и функция-конвертер.

</details>

<details><summary>Решение</summary>

```python
import json
from dataclasses import dataclass, asdict

@dataclass
class Customer:
    id: int
    name: str
    card_number: str

@dataclass
class CustomerDto:
    id: int
    name: str

def to_dto(c): return CustomerDto(c.id, c.name)

print(json.dumps(asdict(to_dto(Customer(1, "Ann", "4111...")))))   # {"id": 1, "name": "Ann"}
```

</details>

## 3. 🟡 Unit of Work с откатом

**Задача:** реализуйте `UnitOfWork`, который накапливает операции `add(key, value)` и применяет их при `commit`. Если ключ уже есть, откатите всё.

**Ожидаемый результат:** после неудачного `commit` хранилище не изменилось.

<details><summary>Подсказка</summary>

Работайте на копии словаря и публикуйте её только при успехе.

</details>

<details><summary>Решение</summary>

```python
class UnitOfWork:
    def __init__(self, store): self.store, self.ops = store, []
    def add(self, key, value): self.ops.append((key, value))
    def commit(self):
        copy = dict(self.store)
        for key, value in self.ops:
            if key in copy:
                raise ValueError(f"duplicate {key}")
            copy[key] = value
        self.store.clear(); self.store.update(copy)

store = {"a": 1}
uow = UnitOfWork(store)
uow.add("b", 2); uow.add("a", 9)
try:
    uow.commit()
except ValueError:
    pass
print(store)   # {'a': 1}
```

</details>

## 4. 🟡 Specification с отрицанием

**Задача:** реализуйте спецификации `Adult` (возраст ≥ 18) и `Member`, комбинируемые через `&` и `~`. Найдите совершеннолетних не членов клуба.

**Ожидаемый результат:** для людей `[("Ann", 20, True), ("Bob", 17, False), ("Cid", 30, False)]` результат — `["Cid"]`.

<details><summary>Подсказка</summary>

Переопределите `__and__` и `__invert__`.

</details>

<details><summary>Решение</summary>

```python
class Spec:
    def __and__(self, other): return AndSpec(self, other)
    def __invert__(self): return NotSpec(self)

class AndSpec(Spec):
    def __init__(self, a, b): self.a, self.b = a, b
    def ok(self, p): return self.a.ok(p) and self.b.ok(p)

class NotSpec(Spec):
    def __init__(self, a): self.a = a
    def ok(self, p): return not self.a.ok(p)

class Adult(Spec):
    def ok(self, p): return p[1] >= 18

class Member(Spec):
    def ok(self, p): return p[2]

people = [("Ann", 20, True), ("Bob", 17, False), ("Cid", 30, False)]
rule = Adult() & ~Member()
print([p[0] for p in people if rule.ok(p)])   # ['Cid']
```

</details>

## 5. 🔴 Исправить N+1

**Задача:** функция получает заказы и для каждого заказа вызывает `db.customer(order.customer_id)`. Перепишите так, чтобы к базе было два запроса.

**Ожидаемый результат:** вызывается `db.orders()` один раз и `db.customers(ids)` один раз.

<details><summary>Подсказка</summary>

Соберите множество идентификаторов клиентов и загрузите всех сразу.

</details>

<details><summary>Решение</summary>

```python
def report(db):
    orders = db.orders()                                        # 1 query
    customers = db.customers({o["customer_id"] for o in orders})   # 1 query
    return [(o["id"], customers[o["customer_id"]]) for o in orders]

class Db:
    def __init__(self): self.calls = 0
    def orders(self): self.calls += 1; return [{"id": 1, "customer_id": 1}, {"id": 2, "customer_id": 1}, {"id": 3, "customer_id": 2}]
    def customers(self, ids): self.calls += 1; return {i: f"customer-{i}" for i in ids}

db = Db()
print(report(db), db.calls)   # [(1, 'customer-1'), (2, 'customer-1'), (3, 'customer-2')] 2
```

</details>

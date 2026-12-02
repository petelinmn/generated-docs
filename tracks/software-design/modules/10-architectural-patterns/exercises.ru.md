---
title: "Упражнения: архитектурные шаблоны"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: архитектурные шаблоны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Определите порт

**Задача:** сценарий `register(email)` должен сохранить пользователя и отправить письмо. Определите два порта (протокола) и реализуйте сценарий, не зная конкретных технологий.

**Ожидаемый результат:** сценарий работает с любыми реализациями портов.

<details><summary>Подсказка</summary>

Порты — `UserStore.save(email)` и `Mailer.send(email)`; сценарий принимает их в конструкторе.

</details>

<details><summary>Решение</summary>

```python
from typing import Protocol

class UserStore(Protocol):
    def save(self, email: str) -> None: ...

class Mailer(Protocol):
    def send(self, email: str) -> None: ...

class Register:
    def __init__(self, store: UserStore, mailer: Mailer):
        self.store, self.mailer = store, mailer
    def execute(self, email: str):
        self.store.save(email)
        self.mailer.send(email)

class Store:
    def __init__(self): self.items = []
    def save(self, email): self.items.append(email)

class Outbox:
    def __init__(self): self.sent = []
    def send(self, email): self.sent.append(email)

store, outbox = Store(), Outbox()
Register(store, outbox).execute("a@x.io")
print(store.items, outbox.sent)   # ['a@x.io'] ['a@x.io']
```

</details>

## 2. 🟢 Тестовый адаптер

**Задача:** напишите тест, подставляющий записывающий адаптер вместо почтового сервиса, и проверьте, что отправлено ровно одно письмо.

**Ожидаемый результат:** `len(outbox.sent) == 1`.

<details><summary>Подсказка</summary>

Используйте классы из предыдущего упражнения.

</details>

<details><summary>Решение</summary>

```python
class Register:
    def __init__(self, store, mailer): self.store, self.mailer = store, mailer
    def execute(self, email):
        self.store.save(email); self.mailer.send(email)

class Store:
    def save(self, email): pass

class Outbox:
    def __init__(self): self.sent = []
    def send(self, email): self.sent.append(email)

outbox = Outbox()
Register(Store(), outbox).execute("a@x.io")
assert len(outbox.sent) == 1
print("ok")   # ok
```

</details>

## 3. 🟡 Проверка правила зависимостей

**Задача:** есть словарь «модуль → исходный код». Напишите функцию, которая возвращает модули домена, импортирующие `infrastructure`.

**Ожидаемый результат:** для двух модулей, один из которых нарушает правило, — список из одного модуля.

<details><summary>Подсказка</summary>

Разберите источник модулем `ast` и посмотрите узлы `Import` и `ImportFrom`.

</details>

<details><summary>Решение</summary>

```python
import ast

def violations(sources):
    result = []
    for name, code in sources.items():
        if not name.startswith("domain."):
            continue
        for node in ast.walk(ast.parse(code)):
            module = node.module if isinstance(node, ast.ImportFrom) else None
            names = [a.name for a in node.names] if isinstance(node, ast.Import) else []
            if (module and module.startswith("infrastructure")) or any(n.startswith("infrastructure") for n in names):
                result.append(name)
                break
    return result

sources = {"domain.order": "import infrastructure.sql\n", "domain.item": "x = 1\n", "app.main": "import infrastructure.sql\n"}
print(violations(sources))   # ['domain.order']
```

</details>

## 4. 🟡 Слои без «пробросов»

**Задача:** в коде `Controller → Service → Repo`, где `Service.get(id)` просто возвращает `repo.get(id)`. Что стоит изменить?

**Ожидаемый результат:** обоснованное решение.

<details><summary>Подсказка</summary>

Есть ли у сервиса собственная логика?

</details>

<details><summary>Решение</summary>

Сервис без логики — слой-«проброс». Либо убрать его и вызывать репозиторий из контроллера (для простого чтения), либо наполнить сервис смыслом (проверки прав, правила, транзакции). Нельзя оставлять слой «на всякий случай».

</details>

## 5. 🔴 Мигрировать зависимость

**Задача:** бизнес-класс создаёт `SqlRepo()` внутри себя. Покажите минимальные шаги, чтобы он зависел от порта, и как подставить в тесте заглушку.

**Ожидаемый результат:** класс принимает порт в конструкторе; тест передаёт заглушку.

<details><summary>Подсказка</summary>

Определите протокол в бизнес-слое и передайте реализацию снаружи.

</details>

<details><summary>Решение</summary>

```python
from typing import Protocol

class Orders(Protocol):                          # the port lives next to the business class
    def total(self) -> float: ...

class Report:
    def __init__(self, orders: Orders): self.orders = orders   # was: self.orders = SqlRepo()
    def line(self): return f"total: {self.orders.total()}"

class FakeOrders:
    def total(self): return 42.0

print(Report(FakeOrders()).line())   # total: 42.0
```

</details>

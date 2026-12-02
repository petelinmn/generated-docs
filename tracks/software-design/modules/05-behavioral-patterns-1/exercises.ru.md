---
title: "Упражнения: поведенческие паттерны, часть 1"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: поведенческие паттерны, часть 1

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Стратегия скидок

**Задача:** реализуйте расчёт цены со скидкой, где способ скидки передаётся функцией: `no_discount`, `percent(10)`, `fixed(5)`.

**Ожидаемый результат:** для цены 100 — 100, 90 и 95.

<details><summary>Подсказка</summary>

`percent` и `fixed` могут быть функциями, возвращающими функцию.

</details>

<details><summary>Решение</summary>

```python
def no_discount(price): return price
def percent(p): return lambda price: price * (1 - p / 100)
def fixed(amount): return lambda price: price - amount

def final_price(price, discount): return discount(price)

print(final_price(100, no_discount), final_price(100, percent(10)), final_price(100, fixed(5)))   # 100 90.0 95
```

</details>

## 2. 🟢 Простой наблюдатель

**Задача:** создайте `Counter` с методом `increment()` и подписчиками, которым передаётся новое значение. Подпишите два обработчика и отпишите один.

**Ожидаемый результат:** после отписки сообщения получает только оставшийся обработчик.

<details><summary>Подсказка</summary>

Хранить подписчиков в списке; рассылать по копии списка.

</details>

<details><summary>Решение</summary>

```python
class Counter:
    def __init__(self):
        self.value, self._subs = 0, []
    def subscribe(self, f): self._subs.append(f)
    def unsubscribe(self, f): self._subs.remove(f)
    def increment(self):
        self.value += 1
        for f in list(self._subs):
            f(self.value)

a = lambda v: print("a", v)
b = lambda v: print("b", v)
counter = Counter()
counter.subscribe(a); counter.subscribe(b)
counter.increment()          # a 1, b 1
counter.unsubscribe(a)
counter.increment()          # b 2
```

</details>

## 3. 🟡 Undo для текстового редактора

**Задача:** реализуйте команду `DeleteLast(doc, n)`, удаляющую последние `n` символов, с корректным `undo`.

**Ожидаемый результат:** после `execute` и `undo` текст восстановлен.

<details><summary>Подсказка</summary>

Запомнить удалённый фрагмент при `execute`.

</details>

<details><summary>Решение</summary>

```python
class Doc:
    def __init__(self, text): self.text = text

class DeleteLast:
    def __init__(self, doc, n): self.doc, self.n, self.removed = doc, n, ""
    def execute(self):
        self.removed = self.doc.text[-self.n:]
        self.doc.text = self.doc.text[:-self.n]
    def undo(self):
        self.doc.text += self.removed

doc = Doc("Hello!")
cmd = DeleteLast(doc, 1)
cmd.execute(); print(doc.text)   # Hello
cmd.undo();    print(doc.text)   # Hello!
```

</details>

## 4. 🟡 Состояние светофора

**Задача:** смоделируйте светофор тремя классами состояний (`Red`, `Green`, `Yellow`), каждое возвращает следующее состояние в `next()`.

**Ожидаемый результат:** цикл `Red → Green → Yellow → Red`.

<details><summary>Подсказка</summary>

Состояние возвращает объект следующего состояния.

</details>

<details><summary>Решение</summary>

```python
class Red:
    name = "Red"
    def next(self): return Green()
class Green:
    name = "Green"
    def next(self): return Yellow()
class Yellow:
    name = "Yellow"
    def next(self): return Red()

state, trail = Red(), []
for _ in range(4):
    trail.append(state.name)
    state = state.next()
print(" -> ".join(trail))   # Red -> Green -> Yellow -> Red
```

</details>

## 5. 🔴 Template Method для отчёта

**Задача:** базовый класс `Report` с методом `build()`: `header()`, `body()`, `footer()`; `footer()` по умолчанию возвращает `"--"`. Напишите подкласс, который переопределяет только `body()`.

**Ожидаемый результат:** строка из заголовка, тела и подвала по умолчанию.

<details><summary>Подсказка</summary>

`build()` вызывает шаги по порядку; `body()` — абстрактный.

</details>

<details><summary>Решение</summary>

```python
from abc import ABC, abstractmethod

class Report(ABC):
    def build(self):
        return "\n".join([self.header(), self.body(), self.footer()])
    def header(self): return "# Report"
    @abstractmethod
    def body(self): ...
    def footer(self): return "--"

class SalesReport(Report):
    def body(self): return "sales: 42"

print(SalesReport().build())
```

</details>

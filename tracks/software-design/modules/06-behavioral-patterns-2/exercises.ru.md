---
title: "Упражнения: поведенческие паттерны, часть 2"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: поведенческие паттерны, часть 2

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Генератор Фибоначчи

**Задача:** напишите итерируемый объект `Fibonacci(n)`, который отдаёт первые `n` чисел Фибоначчи.

**Ожидаемый результат:** для `n = 6` — `0 1 1 2 3 5`.

<details><summary>Подсказка</summary>

Метод `__iter__` как генератор; в цикле обменивайте `a, b = b, a + b`.

</details>

<details><summary>Решение</summary>

```python
class Fibonacci:
    def __init__(self, n):
        self.n = n

    def __iter__(self):
        a, b = 0, 1
        for _ in range(self.n):
            yield a
            a, b = b, a + b

print(*Fibonacci(6))   # 0 1 1 2 3 5
```

</details>

## 2. 🟢 Цепочка проверок пароля

**Задача:** реализуйте цепочку проверок: длина не меньше 8, есть цифра. Результат — первое найденное нарушение или `"ok"`.

**Ожидаемый результат:** `"short"` для `abc`, `"no digit"` для `abcdefgh`, `"ok"` для `abcdefg1`.

<details><summary>Подсказка</summary>

Список функций, каждая возвращает сообщение об ошибке или `None`.

</details>

<details><summary>Решение</summary>

```python
def length(pw): return "short" if len(pw) < 8 else None
def digit(pw): return "no digit" if not any(c.isdigit() for c in pw) else None

def check(pw, handlers=(length, digit)):
    for h in handlers:
        result = h(pw)
        if result:
            return result
    return "ok"

print(check("abc"), check("abcdefgh"), check("abcdefg1"))   # short no digit ok
```

</details>

## 3. 🟡 Memento для счётчика

**Задача:** реализуйте `Counter` со снимками: `save()` возвращает неизменяемый снимок, `restore(snapshot)` восстанавливает значение.

**Ожидаемый результат:** после `inc`, `inc`, `save`, `inc`, `restore` значение — `2`.

<details><summary>Подсказка</summary>

`@dataclass(frozen=True)` для снимка.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Snapshot:
    value: int

class Counter:
    def __init__(self): self.value = 0
    def inc(self): self.value += 1
    def save(self): return Snapshot(self.value)
    def restore(self, s): self.value = s.value

c = Counter()
c.inc(); c.inc()
snap = c.save()
c.inc()
c.restore(snap)
print(c.value)   # 2
```

</details>

## 4. 🟡 Посредник для двух списков

**Задача:** создайте посредника, который при выборе значения в первом списке (`Country`) заполняет второй (`City`) соответствующими городами; компоненты не знают друг друга.

**Ожидаемый результат:** после `country.select("NO")` у `city` — `["Oslo", "Bergen"]`.

<details><summary>Подсказка</summary>

Компонент вызывает `mediator.notify(self, event)`; посредник обновляет второй компонент.

</details>

<details><summary>Решение</summary>

```python
class Mediator:
    CITIES = {"NO": ["Oslo", "Bergen"], "IT": ["Rome"]}

    def __init__(self):
        self.city = None

    def notify(self, country_code):
        self.city.items = self.CITIES.get(country_code, [])

class City:
    def __init__(self): self.items = []

class Country:
    def __init__(self, mediator): self.mediator = mediator
    def select(self, code): self.mediator.notify(code)

mediator = Mediator()
mediator.city = City()
country = Country(mediator)
country.select("NO")
print(mediator.city.items)   # ['Oslo', 'Bergen']
```

</details>

## 5. 🔴 Посетитель для выражений

**Задача:** есть узлы `Num(value)` и `Add(left, right)`. Реализуйте две операции без изменения узлов: вычисление значения и строковое представление (`"(1 + 2)"`) — через `singledispatch`.

**Ожидаемый результат:** для `Add(Num(1), Add(Num(2), Num(3)))` — значение `6` и строка `(1 + (2 + 3))`.

<details><summary>Подсказка</summary>

Для каждой операции — отдельная функция с `@singledispatch` и регистрации для `Num` и `Add`.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass
from functools import singledispatch

@dataclass
class Num:
    value: int

@dataclass
class Add:
    left: object
    right: object

@singledispatch
def evaluate(node): raise TypeError(type(node).__name__)
@evaluate.register
def _(node: Num): return node.value
@evaluate.register
def _(node: Add): return evaluate(node.left) + evaluate(node.right)

@singledispatch
def show(node): raise TypeError(type(node).__name__)
@show.register
def _(node: Num): return str(node.value)
@show.register
def _(node: Add): return f"({show(node.left)} + {show(node.right)})"

tree = Add(Num(1), Add(Num(2), Num(3)))
print(evaluate(tree), show(tree))   # 6 (1 + (2 + 3))
```

</details>

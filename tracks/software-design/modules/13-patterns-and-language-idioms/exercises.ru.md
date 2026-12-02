---
title: "Упражнения: паттерны и идиомы языков"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: паттерны и идиомы языков

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Стратегия функцией

**Задача:** напишите `apply_all(values, op)`, которая применяет операцию к каждому элементу. Передайте удвоение и «плюс один».

**Ожидаемый результат:** `[2, 4, 6]` и `[2, 3, 4]` для `[1, 2, 3]`.

<details><summary>Подсказка</summary>

`op` — любая функция одного аргумента.

</details>

<details><summary>Решение</summary>

```python
def apply_all(values, op):
    return [op(v) for v in values]

print(apply_all([1, 2, 3], lambda x: x * 2))   # [2, 4, 6]
print(apply_all([1, 2, 3], lambda x: x + 1))   # [2, 3, 4]
```

</details>

## 2. 🟢 Декоратор подсчёта вызовов

**Задача:** напишите декоратор `counted`, который считает, сколько раз вызвана функция, и сохраняет имя функции.

**Ожидаемый результат:** после двух вызовов `f.calls == 2`, `f.__name__ == "f"`.

<details><summary>Подсказка</summary>

Храните счётчик атрибутом обёртки; не забудьте `functools.wraps`.

</details>

<details><summary>Решение</summary>

```python
import functools

def counted(fn):
    @functools.wraps(fn)
    def wrapper(*a, **k):
        wrapper.calls += 1
        return fn(*a, **k)
    wrapper.calls = 0
    return wrapper

@counted
def f(): return 1

f(); f()
print(f.calls, f.__name__)   # 2 f
```

</details>

## 3. 🟡 Visitor через `match`

**Задача:** для фигур `Square(side)` и `Triangle(base, height)` напишите `area` через `match`.

**Ожидаемый результат:** `Square(3)` → `9`, `Triangle(4, 5)` → `10.0`.

<details><summary>Подсказка</summary>

Используйте классовые образцы: `case Square(side=s)`.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass
class Square: side: float

@dataclass
class Triangle:
    base: float
    height: float

def area(s):
    match s:
        case Square(side=a): return a * a
        case Triangle(base=b, height=h): return b * h / 2

print(area(Square(3)), area(Triangle(4, 5)))   # 9 10.0
```

</details>

## 4. 🔴 Поймайте ловушку замыкания

**Задача:** создайте три функции, возвращающие 0, 1 и 2, в цикле так, чтобы они не делили одну переменную.

**Ожидаемый результат:** `[0, 1, 2]`.

<details><summary>Подсказка</summary>

Привяжите значение через параметр по умолчанию.

</details>

<details><summary>Решение</summary>

```python
fs = [lambda i=i: i for i in range(3)]
print([f() for f in fs])   # [0, 1, 2]
```

</details>

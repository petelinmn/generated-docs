---
title: "Упражнения: запахи кода и рефакторинг"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: запахи кода и рефакторинг

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Выделить метод

**Задача:** функция `summary(nums)` считает сумму, среднее и форматирует строку. Разделите её на три функции, сохранив результат.

**Ожидаемый результат:** `summary([2, 4, 6])` возвращает `"sum=12 avg=4.0"` до и после.

<details><summary>Подсказка</summary>

Выделите `total(nums)` и `average(nums)`, а в `summary` оставьте форматирование.

</details>

<details><summary>Решение</summary>

```python
def total(nums): return sum(nums)
def average(nums): return sum(nums) / len(nums)
def summary(nums): return f"sum={total(nums)} avg={average(nums)}"

print(summary([2, 4, 6]))   # sum=12 avg=4.0
```

</details>

## 2. 🟢 Параметр-объект

**Задача:** функции `area(w, h)`, `perimeter(w, h)` принимают пару размеров. Введите объект `Size` и передайте его.

**Ожидаемый результат:** для `Size(3, 4)` — площадь 12, периметр 14.

<details><summary>Подсказка</summary>

`@dataclass(frozen=True)` с полями `w` и `h`.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Size:
    w: float
    h: float

def area(s): return s.w * s.h
def perimeter(s): return 2 * (s.w + s.h)

s = Size(3, 4)
print(area(s), perimeter(s))   # 12 14
```

</details>

## 3. 🟡 Полиморфизм вместо `if`

**Задача:** функция `speak(animal)` с цепочкой `if animal == "dog" ... elif "cat"` замените классами с общим методом `speak()`.

**Ожидаемый результат:** `Dog().speak()` — `woof`, `Cat().speak()` — `meow`; добавление `Cow` не требует правки существующих классов.

<details><summary>Подсказка</summary>

Каждая ветка превращается в класс; список животных обходится в цикле.

</details>

<details><summary>Решение</summary>

```python
class Dog:
    def speak(self): return "woof"
class Cat:
    def speak(self): return "meow"
class Cow:
    def speak(self): return "moo"

print([a.speak() for a in (Dog(), Cat(), Cow())])   # ['woof', 'meow', 'moo']
```

</details>

## 4. 🟡 Характеризующий тест

**Задача:** функция `shipping(weight)` вернула `5` для веса до 1, `8` до 5 и `12` для остального. Не читая код, напишите тест, фиксирующий поведение на значениях `0, 1, 2, 5, 6`, затем переписайте функцию через таблицу порогов.

**Ожидаемый результат:** переписанная версия даёт те же результаты на всех значениях.

<details><summary>Подсказка</summary>

Сначала сохраните результаты старой функции в словарь, затем сравните.

</details>

<details><summary>Решение</summary>

```python
def shipping(weight):
    if weight < 1: return 5
    if weight < 5: return 8
    return 12

golden = {w: shipping(w) for w in (0, 1, 2, 5, 6)}

THRESHOLDS = [(1, 5), (5, 8)]
def shipping_new(weight):
    return next((cost for limit, cost in THRESHOLDS if weight < limit), 12)

print(all(shipping_new(w) == golden[w] for w in golden))   # True
```

</details>

## 5. 🔴 Найти изменившееся поведение

**Задача:** функцию `evens(n)` (цикл с `print` внутри) «рефакторили» в генераторное выражение. Объясните, что изменилось, и исправьте.

**Ожидаемый результат:** описание различия и вариант с сохранением поведения.

<details><summary>Подсказка</summary>

Когда выполняются побочные эффекты в генераторе?

</details>

<details><summary>Решение</summary>

Цикл печатал сразу при вызове, а генераторное выражение ничего не выполняет, пока его не переберут, и одноразово. Чтобы сохранить поведение, материализуйте результат (`list(...)`) или оставьте цикл, если побочные эффекты должны выполняться сразу.

</details>

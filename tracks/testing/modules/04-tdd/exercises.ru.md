---
title: "Упражнения: TDD"
lang: ru
track: testing
kind: module
doc: exercises
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
status: draft
updated: 2026-12-16
---

# Упражнения: TDD

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Обратный перевод

По TDD напишите `from_roman`: начните с `"I"`.

<details><summary>Подсказка</summary>

Меньшая цифра перед большей вычитается.

</details>

<details><summary>Решение</summary>

```python
VALUES = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}


def from_roman(text):
    total = 0
    for current, following in zip(text, text[1:] + " "):
        value = VALUES[current]
        total += -value if value < VALUES.get(following, 0) else value
    return total
```

</details>

## 2. FizzBuzz

Решите FizzBuzz циклами TDD, записав сначала список случаев.

<details><summary>Подсказка</summary>

1, 3, 5, 15.

</details>

<details><summary>Решение</summary>

```python
def fizzbuzz(n):
    return "Fizz" * (n % 3 == 0) + "Buzz" * (n % 5 == 0) or str(n)
```

</details>

## 3. Баг

Что вернёт `initials("")`? Решите, каким должно быть поведение, и закрепите тестом.

<details><summary>Подсказка</summary>

Пустой список частей.

</details>

<details><summary>Решение</summary>

```python
def test_empty_name():
    assert initials("") == ""
```

</details>

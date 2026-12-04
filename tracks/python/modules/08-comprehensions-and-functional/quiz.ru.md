---
title: "Квиз: Comprehensions и функциональный стиль"
lang: ru
track: python
kind: module
doc: quiz
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Comprehensions и функциональный стиль

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `print([x for x in range(6) if x % 2 if x > 2])`?

- A) `[4, 5]`
- B) `[3, 5]`
- C) `[1, 3, 5]`
- D) `SyntaxError`

<details><summary>Ответ</summary>

**B.** Несколько `if` — это `and`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где правильно стоит тернарное выражение?

- A) `[for x in xs a if c else b]`
- B) Нигде, это запрещено
- C) `[a if c else b for x in xs]`
- D) `[x for x in xs if c else b]`

<details><summary>Ответ</summary>

**C.** Это часть выражения — до `for`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет `print({x % 3 for x in range(10)})`?

- A) Список из 10 элементов
- B) Словарь
- C) `{0: 0, 1: 1, 2: 2}`
- D) `{0, 1, 2}`

<details><summary>Ответ</summary>

**D.** Фигурные скобки без `:` — множество.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет `sorted(["b", "C", "a"])`?

- A) `['C', 'a', 'b']`
- B) `['a', 'b', 'C']`
- C) `['b', 'C', 'a']`
- D) `TypeError`

<details><summary>Ответ</summary>

**A.** Заглавные буквы идут раньше строчных; без учёта регистра — `key=str.lower`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что возвращает `map(int, ["1", "2"])`?

- A) `None`
- B) Ленивый итератор
- C) Список `[1, 2]`
- D) Кортеж

<details><summary>Ответ</summary>

**B.** Нужен `list(...)`, чтобы получить список.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что выведет `[(a, b) for a in range(2) for b in range(a)]`?

- A) `[]`
- B) `NameError`
- C) `[(1, 0)]`
- D) `[(0, 0), (1, 0)]`

<details><summary>Ответ</summary>

**C.** Внешний `for` — первый; при `a=0` внутренний пуст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `reduce(lambda a, b: a * 10 + b, [1, 2, 3])` = ?

- A) `6`
- B) `321`
- C) `60`
- D) `123`

<details><summary>Ответ</summary>

**D.** ((1·10+2)·10+3).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `partial(int, base=2)("101")`?

- A) `5`
- B) `101`
- C) `'101'`
- D) `TypeError`

<details><summary>Ответ</summary>

**A.** `int("101", base=2)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какое требование у аргументов функции с `@cache`?

- A) Не больше трёх
- B) Хэшируемость
- C) Неизменяемость результата
- D) Только позиционные

<details><summary>Ответ</summary>

**B.** Аргументы — ключ словаря.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чему эквивалентен `itemgetter("age")`?

- A) `lambda x: x.get("age", 0)`
- B) `lambda x: "age" in x`
- C) `lambda x: x["age"]`
- D) `lambda x: x.age`

<details><summary>Ответ</summary>

**C.** Для атрибутов — `attrgetter`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `fs = [lambda: i for i in range(3)]`. Что выведет `[f() for f in fs]`?

- A) `[0, 1, 2]`
- B) `NameError`
- C) `[0, 0, 0]`
- D) `[2, 2, 2]`

<details><summary>Ответ</summary>

**D.** Позднее связывание.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему включение в теле класса не видит другой атрибут класса?

- A) Область класса не видна вложенным областям
- B) Атрибуты ещё не созданы
- C) Это ошибка CPython
- D) Нужен `self`

<details><summary>Ответ</summary>

**A.** Доступна только первая итерируемая.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что выведет `x = 'outer'; [x for x in range(3)]; print(x)`?

- A) `[0, 1, 2]`
- B) `outer`
- C) `2`
- D) `NameError`

<details><summary>Ответ</summary>

**B.** Переменная включения не утекает.
→ [Экспертная теория](expert.ru.md)

</details>

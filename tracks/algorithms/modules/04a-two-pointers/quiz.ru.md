---
title: "Квиз: Два указателя и скользящее окно"
lang: ru
track: algorithms
kind: module
doc: quiz
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Квиз: Два указателя и скользящее окно

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Условие для `pair_with_sum`?

- A) без повторов
- B) массив отсортирован
- C) чётная длина
- D) положительные числа

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сложность `best_window`?

<details><summary>Ответ</summary>

O(n) после первой суммы.

</details>

## 3. 🟢 Что выведет `best_window([4, 2, 9, 1, 7, 3], 3)`?

<details><summary>Ответ</summary>

```text
17
```

Окно `9, 1, 7`.

</details>

## 4. 🟢 Почему `left < right`, а не `<=`?

<details><summary>Ответ</summary>

Иначе один элемент будет взят как пара.

</details>

## 5. 🟡 Что выведет `longest_unique("abba")`?

<details><summary>Ответ</summary>

```text
2
```

→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Переменное окно суммы требует неотрицательных чисел.
- [ ] B) Префиксные суммы работают с любыми знаками.
- [ ] C) Вложенный `while` всегда даёт O(n²).
- [ ] D) Монотонная очередь работает за O(n·k).

<details><summary>Ответ</summary>

**A, B.**

</details>

## 7. 🟡 Найдите ошибку: окно максимума на `list.pop(0)`.

<details><summary>Ответ</summary>

`pop(0)` линеен: нужен `deque.popleft()`.

</details>

## 8. 🟡 Как посчитать отрезки с суммой X?

<details><summary>Ключевые пункты ответа</summary>

- префикс;
- словарь частот префиксов;
- искать `prefix - X`.

</details>

## 9. 🔴 Почему `min_len_at_least([3, -2, 5], 5)` ошибается?

<details><summary>Ответ</summary>

Отрицательное число нарушает монотонность: окно не сужается до `[5]`.

</details>

## 10. 🔴 Как получить «ровно K различных»?

<details><summary>Ответ</summary>

`atMost(K) - atMost(K-1)`.
→ [Экспертная теория](expert.ru.md)

</details>

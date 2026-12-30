---
title: "Квиз: Битовые операции"
lang: ru
track: algorithms
kind: module
doc: quiz
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Квиз: Битовые операции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чему равно `1 << 3`?

<details><summary>Ответ</summary>

8.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как проверить бит?

- A) `flags | MASK`
- B) `flags & MASK`
- C) `flags ^ MASK`
- D) `flags >> MASK`

<details><summary>Ответ</summary>

**B.**

</details>

## 3. 🟢 Что выведет `print(12 & (12 - 1), 12 & -12)`?

<details><summary>Ответ</summary>

```text
8 4
```

</details>

## 4. 🟢 Что означает `^`?

<details><summary>Ответ</summary>

Исключающее «или», не степень.

</details>

## 5. 🟡 Что выведет `single([4, 1, 2, 1, 2])`?

<details><summary>Ответ</summary>

```text
4
```

→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) `a ^ a == 0`.
- [ ] B) Подмножеств n элементов — n².
- [ ] C) `(1 << n) - 1` — маска из n единиц.
- [ ] D) `x & ~m` устанавливает биты.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Найдите ошибку: `if flags & SHIPPED == True:`

<details><summary>Ответ</summary>

Сравнивается `4 == True` — ложь. Нужно `if flags & SHIPPED:`.

</details>

## 8. 🔴 Что выведет `print(~5, -5 >> 1)`?

<details><summary>Ответ</summary>

```text
-6 -3
```

→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Чему равно `1 + 1 << 2`?

<details><summary>Ответ</summary>

8.

</details>

## 10. 🔴 Зачем маска в задаче о назначениях?

<details><summary>Ключевые пункты ответа</summary>

- состояние — множество занятых заданий;
- подзадачи переиспользуются;
- O(2ⁿ·n) вместо O(n!).

</details>

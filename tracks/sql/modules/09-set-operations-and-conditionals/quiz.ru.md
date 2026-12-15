---
title: "Квиз: операции над множествами и условные выражения"
lang: ru
track: sql
kind: module
doc: quiz
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
status: draft
updated: 2026-12-15
---

# Квиз: операции над множествами и условные выражения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая операция оставляет дубликаты?

- A) `UNION`
- B) `INTERSECT`
- C) `UNION ALL`
- D) `EXCEPT`

<details><summary>Ответ</summary>

**C.** И не тратит время на их поиск.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `EXCEPT`?

- A) строки первого набора, которых нет во втором
- B) строки, общие для обоих
- C) все строки
- D) только `NULL`

<details><summary>Ответ</summary>

**A.** Несимметрично.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что должно совпадать в частях `UNION`?

- A) имена таблиц
- B) порядок сортировки
- C) индексы
- D) число и совместимость типов столбцов

<details><summary>Ответ</summary>

**D.** Проверено двумя ошибками.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернёт `CASE` без `ELSE` при несовпадении?

- A) 0
- B) `NULL`
- C) ошибку
- D) пустую строку

<details><summary>Ответ</summary>

**B.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что делает `COALESCE(a, 0)`?

- A) удаляет строки с `NULL`
- B) считает нули
- C) заменяет `NULL` на 0
- D) суммирует

<details><summary>Ответ</summary>

**C.** Возвращает первый не-`NULL`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что выполняется первым в `a UNION b INTERSECT c`?

- A) `UNION`
- B) `INTERSECT`
- C) слева направо
- D) зависит от размера

<details><summary>Ответ</summary>

**B.** Приоритет `INTERSECT` выше.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как `EXCEPT ALL` обращается с повторами?

- A) игнорирует
- B) удаляет все
- C) берёт максимум
- D) вычитает количества

<details><summary>Ответ</summary>

**D.** 2 − 1 = 1.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему `status <> 'paid'` не поймает `NULL`?

- A) результат `NULL`, а не истина
- B) `NULL` равен 'paid'
- C) ошибка типов
- D) оператор не работает со строками

<details><summary>Ответ</summary>

**A.** Используйте `IS DISTINCT FROM`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `10 / NULLIF(0, 0)`?

- A) ошибку деления
- B) 0
- C) `NULL`
- D) 10

<details><summary>Ответ</summary>

**C.** Проверено.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Где окажется `NULL` при `ORDER BY v DESC`?

- A) в конце
- B) в начале
- C) отбрасывается
- D) зависит от типа

<details><summary>Ответ</summary>

**B.** По умолчанию `NULLS FIRST` для убывающего.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Какой узел плана реализует `UNION ALL`?

- A) `HashAggregate`
- B) `Sort`
- C) `SetOp`
- D) `Append`

<details><summary>Ответ</summary>

**D.** `UNION` добавляет `HashAggregate`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что значит «ленивость» `CASE`?

- A) ветки вычисляются по порядку, непройденные не выполняются
- B) все ветки вычисляются сразу
- C) `CASE` кэширует результат
- D) `CASE` ускоряет индекс

<details><summary>Ответ</summary>

**A.** Но константы могут вычисляться при планировании.
→ [Экспертная](expert.ru.md)

</details>

---
title: "Квиз: реляционная модель"
lang: ru
track: sql
kind: module
doc: quiz
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
status: draft
updated: 2026-12-15
---

# Квиз: реляционная модель

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что однозначно идентифицирует строку?

- A) внешний ключ
- B) первичный ключ
- C) индекс
- D) порядок

<details><summary>Ответ</summary>

**B.** И не бывает `NULL`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как проверить неизвестное значение?

- A) `= NULL`
- B) `== NULL`
- C) `<> NULL`
- D) `IS NULL`

<details><summary>Ответ</summary>

**D.** Сравнения с `NULL` неизвестны.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт `NULL = NULL`?

- A) `NULL`
- B) `true`
- C) `false`
- D) ошибку

<details><summary>Ответ</summary>

**A.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает внешний ключ?

- A) ускоряет запросы
- B) шифрует
- C) не даёт ссылаться на несуществующее
- D) сортирует

<details><summary>Ответ</summary>

**C.** Ссылочная целостность.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Гарантирован ли порядок строк без `ORDER BY`?

- A) да
- B) нет
- C) только для ключа
- D) только в PostgreSQL

<details><summary>Ответ</summary>

**B.** Порядок задаёт только `ORDER BY`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Сколько строк вернёт `x NOT IN (…, NULL)`?

- A) все
- B) половину
- C) ноль
- D) одну

<details><summary>Ответ</summary>

**C.** Проверено: 0.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что учитывает `IS DISTINCT FROM`?

- A) `NULL` как обычное значение
- B) только числа
- C) регистр
- D) часовой пояс

<details><summary>Ответ</summary>

**A.** `NULL` равен `NULL`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает `count(col)`?

- A) считает все строки
- B) считает уникальные
- C) падает на `NULL`
- D) считает строки, где `col` не `NULL`

<details><summary>Ответ</summary>

**D.** `count(*)` считает строки.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что значит 3НФ?

- A) без ключей
- B) нет зависимости неключевых атрибутов друг от друга
- C) без `NULL`
- D) одна таблица

<details><summary>Ответ</summary>

**B.** Убирает аномалии.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Сколько `NULL` допускает `UNIQUE` по умолчанию?

- A) один
- B) два
- C) сколько угодно
- D) ни одного

<details><summary>Ответ</summary>

**C.** Проверено двумя вставками.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что делает `CHECK` с результатом `NULL`?

- A) отвергает
- B) падает
- C) предупреждает
- D) пропускает

<details><summary>Ответ</summary>

**D.** Отвергается только `false`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Как сделать `UNIQUE` без различения `NULL`?

- A) `UNIQUE NULLS NOT DISTINCT` (PostgreSQL 15+)
- B) `UNIQUE ALL`
- C) `PRIMARY NULL`
- D) нельзя

<details><summary>Ответ</summary>

**A.** Опция ограничения.
→ [Экспертная](expert.ru.md)

</details>

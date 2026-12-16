---
title: "Квиз: sQL внутри PL/SQL"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: sQL внутри PL/SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько строк должен вернуть `SELECT INTO`?

- A) Ноль или одну
- B) Любое число
- C) Хотя бы одну
- D) Ровно одну

<details><summary>Ответ</summary>

**D.** Иначе — исключение.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что объявляет `v emp%ROWTYPE`?

- A) Запись со всеми столбцами `emp`
- B) Копию таблицы
- C) Курсор
- D) Временную таблицу

<details><summary>Ответ</summary>

**A.** Поля совпадают со столбцами.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 `UPDATE` не нашёл строк. Что будет?

- A) ORA-01001
- B) `SQL%ROWCOUNT = 0`, ошибки нет
- C) `NO_DATA_FOUND`
- D) Откат транзакции

<details><summary>Ответ</summary>

**B.** Проверять нужно самому.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как выполнить `TRUNCATE` из блока?

- A) Нельзя никак
- B) Через `MERGE`
- C) Через `EXECUTE IMMEDIATE`
- D) Просто написать

<details><summary>Ответ</summary>

**C.** DDL не входит в статический SQL.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Переменная `id`, условие `WHERE id = id`. Что выберется?

- A) Одна строка
- B) Ничего
- C) Ошибка компиляции
- D) Все строки с непустым `id`

<details><summary>Ответ</summary>

**D.** Оба имени — столбец.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что вернёт `SELECT COUNT(*) INTO` по пустой таблице?

- A) 0
- B) `NO_DATA_FOUND`
- C) `NULL`
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Агрегат даёт одну строку.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `ROLLBACK TO s`?

- A) Удаляет точку и всё до неё
- B) Отменяет изменения после точки `s`
- C) Отменяет всю транзакцию
- D) Фиксирует до `s`

<details><summary>Ответ</summary>

**B.** Транзакция продолжается.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему `DECODE` не работает в присваивании?

- A) Нужен пакет
- B) Только для чисел
- C) Это функция только SQL
- D) Она устарела

<details><summary>Ответ</summary>

**C.** В PL/SQL используют `CASE`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Функция с `SELECT INTO` без обработчика вызвана из `SELECT`, строки нет. Результат?

- A) ORA-01403
- B) Пустой набор
- C) Функция не вызовется
- D) `NULL`

<details><summary>Ответ</summary>

**D.** SQL поглощает `NO_DATA_FOUND`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 После неудачного `SELECT INTO v` с перехватом переменная `v`…

- A) сохраняет прежнее значение
- B) становится `NULL`
- C) обнуляется до 0
- D) не определена

<details><summary>Ответ</summary>

**A.** Присваивания не было.
→ [Экспертная](expert.ru.md)

</details>

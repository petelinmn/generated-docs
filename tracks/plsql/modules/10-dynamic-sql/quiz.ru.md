---
title: "Квиз: динамический SQL"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: динамический SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как выполнить DDL из PL/SQL?

- A) Прямо в блоке
- B) Через `SELECT`
- C) Никак
- D) `EXECUTE IMMEDIATE`

<details><summary>Ответ</summary>

**D.** Статический DDL не разрешён.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что передаёт `USING`?

- A) Значения переменных связывания
- B) Имя таблицы
- C) Права
- D) Текст оператора

<details><summary>Ответ</summary>

**A.** Значения.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое SQL-инъекция?

- A) Блокировка
- B) Ввод становится частью оператора
- C) Медленный запрос
- D) Ошибка типов

<details><summary>Ответ</summary>

**B.** Склейка строк.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как защитить значение?

- A) Длиной строки
- B) `UPPER`
- C) Переменной связывания
- D) Кавычками вручную

<details><summary>Ответ</summary>

**C.** Значение не разбирается как SQL.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Можно ли связать имя столбца?

- A) Да
- B) Только в `ORDER BY`
- C) Только числом
- D) Нет

<details><summary>Ответ</summary>

**D.** Имя участвует в разборе.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 `SQL_OBJECT_NAME` для несуществующего объекта?

- A) ORA-44002
- B) `NULL`
- C) `FALSE`
- D) Пустая строка

<details><summary>Ответ</summary>

**A.** Исключение.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Два `:x` в динамическом `SELECT` — сколько значений?

- A) Ошибка всегда
- B) Два
- C) Одно
- D) Ноль

<details><summary>Ответ</summary>

**B.** Позиционно.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем `DBMS_SQL`?

- A) Для DDL только
- B) Для триггеров
- C) Неизвестные заранее столбцы
- D) Быстрее всегда

<details><summary>Ответ</summary>

**C.** Описание колонок.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Роли в definer's rights процедуре для динамического SQL…

- A) действуют
- B) действуют для DDL
- C) зависят от `USING`
- D) не действуют

<details><summary>Ответ</summary>

**D.** Нужны прямые права.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему инъекция в definer's rights особенно опасна?

- A) Код идёт с правами владельца
- B) Отключает аудит
- C) Удаляет роли
- D) Всегда DDL

<details><summary>Ответ</summary>

**A.** Повышение привилегий.
→ [Экспертная](expert.ru.md)

</details>

---
title: "Квиз: процедуры и функции"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
status: draft
updated: 2026-12-16
---

# Квиз: процедуры и функции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что возвращает процедура?

- A) Ничего, но может заполнять `OUT`
- B) Всегда число
- C) Всегда строку
- D) Курсор обязательно

<details><summary>Ответ</summary>

**A.** Значение возвращает функция.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как передать аргумент по имени?

- A) `@p_id 2`
- B) `p_id => 2`
- C) `p_id = 2`
- D) `p_id: 2`

<details><summary>Ответ</summary>

**B.** Именованная нотация.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чему равен `OUT`-параметр при входе?

- A) 0
- B) Пустой строке
- C) `NULL`
- D) Значению вызывающего

<details><summary>Ответ</summary>

**C.** Начальное значение не передаётся.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `DEFAULT`?

- A) Запрещает менять
- B) Фиксирует тип
- C) Кэширует
- D) Параметр можно не передавать

<details><summary>Ответ</summary>

**D.** Берётся значение по умолчанию.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Функция меняет таблицу и вызвана из `SELECT`. Итог?

- A) ORA-14551
- B) Данные изменятся
- C) Вернёт `NULL`
- D) Тихо пропустит

<details><summary>Ответ</summary>

**A.** DML внутри запроса запрещён.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Функция не дошла до `RETURN`. Что будет?

- A) Ошибка компиляции всегда
- B) ORA-06503
- C) `NULL`
- D) 0

<details><summary>Ответ</summary>

**B.** Ошибка выполнения.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 С чьими правами работает процедура по умолчанию?

- A) `SYS`
- B) `PUBLIC`
- C) Владельца
- D) Вызывающего

<details><summary>Ответ</summary>

**C.** `AUTHID DEFINER`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Можно ли написать `p VARCHAR2(10)` в параметре?

- A) Да
- B) Только `OUT`
- C) Только в функции
- D) Нет

<details><summary>Ответ</summary>

**D.** Размер не указывается.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Действуют ли роли в definer-процедуре?

- A) Нет
- B) Да
- C) Только `DBA`
- D) Только при вызове из SQL

<details><summary>Ответ</summary>

**A.** Нужны прямые гранты.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Функция помечена `DETERMINISTIC`, но читает таблицу. Риск?

- A) Таблица заблокируется
- B) Устаревшие или неверные результаты
- C) Ошибка компиляции
- D) Нет риска

<details><summary>Ответ</summary>

**B.** Oracle вправе переиспользовать значение.
→ [Экспертная](expert.ru.md)

</details>

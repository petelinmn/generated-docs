---
title: "Квиз: основы языка PL/SQL"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: основы языка PL/SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чему равна объявленная без значения переменная?

- A) `NULL`
- B) 0
- C) Пустой строке, не равной `NULL`
- D) Случайному значению

<details><summary>Ответ</summary>

**A.** Переменные PL/SQL инициализируются `NULL`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как присвоить значение?

- A) `x <- 1;`
- B) `x := 1;`
- C) `x = 1;`
- D) `let x = 1;`

<details><summary>Ответ</summary>

**B.** `=` — сравнение.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько раз выполнится `FOR i IN 3..1 LOOP`?

- A) Один раз
- B) Бесконечно
- C) Ни разу
- D) Три раза

<details><summary>Ответ</summary>

**C.** Нижняя граница больше верхней; для обратного порядка нужен `REVERSE`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Почему не виден вывод `DBMS_OUTPUT.PUT_LINE`?

- A) Нужен `COMMIT`
- B) Нужен пакет
- C) Вывод идёт в redo
- D) Не включён `SERVEROUTPUT`

<details><summary>Ответ</summary>

**D.** Клиент должен вычитать буфер.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт `v = 1` при `v IS NULL` в `IF`?

- A) Ветка `THEN` не выполняется
- B) Ошибка
- C) Выполняется `THEN`
- D) Пропускаются все ветки, включая `ELSE`

<details><summary>Ответ</summary>

**A.** «Неизвестно» не равно `TRUE`, поэтому идём дальше.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Оператор `CASE` без `ELSE`, ветка не найдена. Что будет?

- A) ORA-01403
- B) ORA-06592
- C) Ничего
- D) `NULL`

<details><summary>Ответ</summary>

**B.** Это отличие оператора от выражения.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Процедура с ошибкой компиляции после `CREATE`…

- A) удаляет старые таблицы
- B) запускается частично
- C) существует со статусом `INVALID`
- D) не создаётся

<details><summary>Ответ</summary>

**C.** Поэтому развёртывание проверяет статус.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт при `v_int PLS_INTEGER := 2147483647; v_int := v_int + 1;`?

- A) Значение станет отрицательным
- B) Станет `NUMBER`
- C) Станет `NULL`
- D) ORA-01426

<details><summary>Ответ</summary>

**D.** Переполнение проверяется.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что получит переменная `PLS_INTEGER` при присваивании `2.5`?

- A) 3
- B) 2
- C) 2.5
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Значение округляется.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что делает `$IF` с выключенной веткой?

- A) Хранится отдельно и вызывается
- B) Она не компилируется
- C) Выполняется медленнее
- D) Проверяется во время выполнения

<details><summary>Ответ</summary>

**B.** Отбор происходит до компиляции.
→ [Экспертная](expert.ru.md)

</details>

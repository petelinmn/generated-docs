---
title: "Квиз: производительность PL/SQL"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
status: draft
updated: 2026-12-16
---

# Квиз: производительность PL/SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что дорого в `SELECT f(x) FROM t`?

- A) Сортировка
- B) Переключение на каждую строку
- C) Чтение словаря
- D) `COMMIT`

<details><summary>Ответ</summary>

**B.** PL/SQL на строку.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что быстрее для счётчика цикла?

- A) `VARCHAR2`
- B) `DATE`
- C) `PLS_INTEGER`
- D) `NUMBER`

<details><summary>Ответ</summary>

**C.** Машинная арифметика.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где живёт `RESULT_CACHE`?

- A) В клиенте
- B) На диске
- C) В коллекции сеанса
- D) В SGA

<details><summary>Ответ</summary>

**D.** Общий для сеансов.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что сделать первым?

- A) Измерить
- B) Включить `NATIVE`
- C) Добавить кэш
- D) Переписать всё

<details><summary>Ответ</summary>

**A.** Без замера неясно.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт `(SELECT f(grp) FROM dual)`?

- A) Индекс
- B) Кэширование по входу
- C) Параллельность
- D) Фиксацию

<details><summary>Ответ</summary>

**B.** Меньше вызовов.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает `PRAGMA UDF`?

- A) Даёт права
- B) Отключает SQL
- C) Удешевляет вызов из SQL
- D) Кэширует

<details><summary>Ответ</summary>

**C.** Подсказка компилятору.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда сбрасывается `RESULT_CACHE`?

- A) Каждый вызов
- B) Никогда
- C) При выходе сеанса
- D) При изменении прочитанных таблиц

<details><summary>Ответ</summary>

**D.** Инвалидация.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что показывает `PLSQL_WARNINGS`?

- A) Подозрительные места при компиляции
- B) Ошибки выполнения
- C) Планы
- D) Блокировки

<details><summary>Ответ</summary>

**A.** PLW-коды.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `IN OUT NOCOPY` и исключение в процедуре?

- A) Ошибка компиляции
- B) Изменения видны вызывающему
- C) Значение прежнее
- D) Коллекция пуста

<details><summary>Ответ</summary>

**B.** Передача по ссылке.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что не ускорит `NATIVE`?

- A) Циклы
- B) Условия
- C) SQL-запросы
- D) Арифметику

<details><summary>Ответ</summary>

**C.** SQL выполняет свой движок.
→ [Экспертная](expert.ru.md)

</details>

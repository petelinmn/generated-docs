---
title: "Квиз: массовая обработка"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
status: draft
updated: 2026-12-16
---

# Квиз: массовая обработка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Зачем `BULK COLLECT`?

- A) Считать суммы
- B) Читать строки в коллекцию пачкой
- C) Удалять строки
- D) Создавать таблицы

<details><summary>Ответ</summary>

**B.** Меньше переключений.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что ограничивает `LIMIT`?

- A) Время
- B) Строки таблицы
- C) Размер пачки
- D) Число пачек

<details><summary>Ответ</summary>

**C.** Память.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `FORALL`?

- A) Параллельные потоки
- B) Цикл с любым кодом
- C) Сортировку
- D) DML для всей коллекции за один вызов

<details><summary>Ответ</summary>

**D.** Один оператор.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что быстрее всего для копирования таблицы?

- A) `INSERT … SELECT`
- B) Цикл `FOR`
- C) Курсор с `FETCH` по строке
- D) Триггер

<details><summary>Ответ</summary>

**A.** Всё в SQL.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему `EXIT WHEN c%NOTFOUND` после пачки опасен?

- A) Закрывает курсор
- B) Теряет неполную последнюю пачку
- C) Зацикливает
- D) Даёт ORA-01403

<details><summary>Ответ</summary>

**B.** Флаг уже истинен.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 `SELECT … BULK COLLECT` без строк…

- A) даёт `NULL`-запись
- B) падает
- C) даёт пустую коллекцию
- D) поднимает `NO_DATA_FOUND`

<details><summary>Ответ</summary>

**C.** Проверяйте `COUNT`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что поднимает `SAVE EXCEPTIONS`?

- A) Ничего
- B) ORA-00001 сразу
- C) ORA-06502
- D) ORA-24381 после всех итераций

<details><summary>Ответ</summary>

**D.** Сводная ошибка.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что хранит `SQL%BULK_ROWCOUNT(i)`?

- A) Строки `i`-й итерации
- B) Всего строк
- C) Число ошибок
- D) Размер пачки

<details><summary>Ответ</summary>

**A.** По итерациям.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `FORALL i IN 1..c.LAST` с дырой в `c`?

- A) Ничего
- B) ORA-22160
- C) Пропустит дыру
- D) Вставит NULL

<details><summary>Ответ</summary>

**B.** Нужен `INDICES OF`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что с успешными итерациями после перехвата ошибки?

- A) Фиксируются
- B) Теряют блокировки
- C) Остаются в транзакции
- D) Откатываются всегда

<details><summary>Ответ</summary>

**C.** Решение за кодом.
→ [Экспертная](expert.ru.md)

</details>

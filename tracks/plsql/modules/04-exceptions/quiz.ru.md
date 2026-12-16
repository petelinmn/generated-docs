---
title: "Квиз: исключения"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: исключения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где обрабатывают исключения?

- A) В `COMMIT`
- B) В секции `EXCEPTION`
- C) В `DECLARE`
- D) В `FINALLY`

<details><summary>Ответ</summary>

**B.** `FINALLY` в PL/SQL нет.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что выполнится после исключения в середине блока?

- A) Весь блок заново
- B) Ничего и никогда
- C) Обработчик, а не остаток блока
- D) Следующий оператор

<details><summary>Ответ</summary>

**C.** Возврата в место ошибки нет.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какие коды доступны приложению?

- A) −1…−999
- B) Любые
- C) Только положительные
- D) −20999…−20000

<details><summary>Ответ</summary>

**D.** Диапазон `RAISE_APPLICATION_ERROR`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что означает `DUP_VAL_ON_INDEX`?

- A) Нарушение уникальности
- B) Пустой результат
- C) Деление на ноль
- D) Нет прав

<details><summary>Ответ</summary>

**A.** ORA-00001.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 `v VARCHAR2(2) := 'abc'` в `DECLARE`. Кто поймает?

- A) Компилятор
- B) Только внешний блок
- C) Этот же блок
- D) Никто и никогда

<details><summary>Ответ</summary>

**B.** Секция объявлений не защищена своим `EXCEPTION`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как узнать строку, где возникла ошибка?

- A) `SQL%ROWCOUNT`
- B) `USER_ERRORS`
- C) `FORMAT_ERROR_BACKTRACE`
- D) `SQLCODE`

<details><summary>Ответ</summary>

**C.** `USER_ERRORS` — ошибки компиляции.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем автономная транзакция для журнала?

- A) Ускоряет вставку
- B) Отключает триггеры
- C) Убирает блокировки всех
- D) Запись переживёт откат основной

<details><summary>Ответ</summary>

**D.** Она фиксируется отдельно.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт третий аргумент `TRUE` у `RAISE_APPLICATION_ERROR`?

- A) Сохраняет стек исходной ошибки
- B) Делает `COMMIT`
- C) Подавляет ошибку
- D) Пишет в журнал

<details><summary>Ответ</summary>

**A.** Причина не теряется.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `UPDATE` прошёл, следующий упал и пойман без `ROLLBACK`. Первый…

- A) повторяется
- B) остаётся в транзакции
- C) откатывается
- D) фиксируется сам

<details><summary>Ответ</summary>

**B.** Откатывается только упавший оператор.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Как виден локальный `e_local` во внешнем `OTHERS`?

- A) По имени `e_local`
- B) Как `NO_DATA_FOUND`
- C) `SQLCODE = 1`
- D) `SQLCODE = 0`

<details><summary>Ответ</summary>

**C.** User-Defined Exception.
→ [Экспертная](expert.ru.md)

</details>

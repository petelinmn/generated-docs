---
title: "Квиз: планировщик и параллельная работа"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
status: draft
updated: 2026-12-16
---

# Квиз: планировщик и параллельная работа

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем запускают задания по расписанию?

- A) `DBMS_OUTPUT`
- B) `DBMS_SQL`
- C) `DBMS_ASSERT`
- D) `DBMS_SCHEDULER`

<details><summary>Ответ</summary>

**D.** Планировщик.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где результат запуска?

- A) `USER_SCHEDULER_JOB_RUN_DETAILS`
- B) `USER_TABLES`
- C) `DUAL`
- D) В консоли клиента

<details><summary>Ответ</summary>

**A.** Журнал.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что значит `FREQ=DAILY; BYHOUR=2`?

- A) Раз в 2 дня
- B) Каждый день в 2 часа
- C) Каждые 2 часа
- D) Дважды в день

<details><summary>Ответ</summary>

**B.** Календарный синтаксис.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `SKIP LOCKED`?

- A) Ждёт
- B) Фиксирует
- C) Пропускает занятые строки
- D) Ломает блокировки

<details><summary>Ответ</summary>

**C.** Очередь.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что возвращает `DBMS_LOCK.REQUEST` при таймауте?

- A) Исключение
- B) 0
- C) 4
- D) 1

<details><summary>Ответ</summary>

**D.** Код результата.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 `ROLLBACK` после `CREATE_JOB`?

- A) Задание остаётся
- B) Задание исчезнет
- C) Ошибка
- D) Выключится

<details><summary>Ответ</summary>

**A.** Вызов фиксирует.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Кто видит исключение задания?

- A) Никто нигде
- B) Только журнал запусков
- C) Создатель сразу
- D) Все сеансы

<details><summary>Ответ</summary>

**B.** Фоновый процесс.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем `release_on_commit`?

- A) Дать права
- B) Сохранить задание
- C) Освободить блокировку с транзакцией
- D) Ускорить

<details><summary>Ответ</summary>

**C.** Иначе до конца сеанса.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем опасен `ROWNUM = 1` с `SKIP LOCKED`?

- A) Заблокирует всё
- B) Даст deadlock
- C) Не компилируется
- D) Может ничего не вернуть при свободных строках

<details><summary>Ответ</summary>

**D.** Порядок применения.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что должно быть у задания для безопасного перезапуска?

- A) Идемпотентность
- B) `NOCOPY`
- C) Автономность
- D) Триггер

<details><summary>Ответ</summary>

**A.** Повторы неизбежны.
→ [Экспертная](expert.ru.md)

</details>

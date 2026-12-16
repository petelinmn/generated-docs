---
title: "Квиз: data Guard"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
status: draft
updated: 2026-12-16
---

# Квиз: data Guard

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что получает standby?

- A) Ничего
- B) Redo основной базы
- C) Только копии таблиц
- D) SQL от клиентов

<details><summary>Ответ</summary>

**B.** Доставка redo.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое switchover?

- A) Копирование
- B) Удаление standby
- C) Плановый обмен ролями
- D) Авария

<details><summary>Ответ</summary>

**C.** Без потерь.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Роль одиночной базы?

- A) `STANDBY`
- B) Нет роли
- C) `READ ONLY`
- D) `PRIMARY`

<details><summary>Ответ</summary>

**D.** Как в запросе.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Есть ли Data Guard в Free?

- A) Нет
- B) Да
- C) Только logical
- D) Только на Windows

<details><summary>Ответ</summary>

**A.** Опция Enterprise Edition.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какой режим не ждёт standby при фиксации?

- A) Никакой
- B) Maximum Performance
- C) Maximum Protection
- D) Maximum Availability

<details><summary>Ответ</summary>

**B.** Асинхронно.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что нужно от `NOLOGGING`-загрузок?

- A) `ROW MOVEMENT`
- B) Partitioning
- C) `FORCE LOGGING`
- D) Ничего

<details><summary>Ответ</summary>

**C.** Иначе блоки не дойдут.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что показывает apply lag?

- A) Размер базы
- B) Число сессий
- C) Время копии
- D) Отставание применения

<details><summary>Ответ</summary>

**D.** Наблюдение.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем управляют переключениями?

- A) `DGMGRL`
- B) `expdp`
- C) `tkprof`
- D) `sqlldr`

<details><summary>Ответ</summary>

**A.** Брокер.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Maximum Protection, standby пропал. Что с основной?

- A) Удаляет standby
- B) Останавливается
- C) Продолжает асинхронно
- D) Ничего

<details><summary>Ответ</summary>

**B.** Гарантия отсутствия потерь.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Защитит ли standby от ошибочного `UPDATE`?

- A) Только physical
- B) Только в SYNC
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Изменение реплицируется.
→ [Экспертная](expert.ru.md)

</details>

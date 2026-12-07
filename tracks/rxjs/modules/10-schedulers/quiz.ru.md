---
title: "Квиз: 10 · Планировщики"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 10 · Планировщики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой планировщик использует микрозадачи?

- A) `animationFrameScheduler`
- B) `asapScheduler`
- C) `asyncScheduler`
- D) `queueScheduler`

<details><summary>Ответ</summary>

**B.** Как промисы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой планировщик у `interval` по умолчанию?

- A) `queueScheduler`
- B) Никакого
- C) `asyncScheduler`
- D) `asapScheduler`

<details><summary>Ответ</summary>

**C.** Таймеры.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `tap` стоит выше `observeOn(asyncScheduler)`:

- A) Выполнится по таймеру
- B) Не выполнится
- C) Выполнится дважды
- D) Выполнится синхронно

<details><summary>Ответ</summary>

**D.** Действует вниз.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `subscribeOn(asyncScheduler)` стоит в конце `pipe`:

- A) Источник всё равно стартует позже
- B) Влияет только на следующие операторы
- C) Не действует
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Откладывает подписку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Переносит ли `observeOn` вычисления в другой поток?

- A) Только в Node
- B) Нет
- C) Да
- D) Только `asap`

<details><summary>Ответ</summary>

**B.** Один поток.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что заменяет `of(1, 2, asyncScheduler)`?

- A) `timer(2)`
- B) `observeOn` внутри `of`
- C) `scheduled([1, 2], asyncScheduler)`
- D) `defer`

<details><summary>Ответ</summary>

**C.** Аргумент устарел.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Порядок: `async`, `asap`, `queue`, запланированные подряд:

- A) async, asap, queue
- B) asap, queue, async
- C) queue, async, asap
- D) queue, asap, async

<details><summary>Ответ</summary>

**D.** Стек, микрозадачи, таймеры.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `VirtualTimeScheduler` без `flush`:

- A) Ничего не выполнится
- B) Выполнит сразу
- C) Выполнит по реальным часам
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Время двигается вручную.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Чем рекурсия через `queueScheduler` отличается от прямой?

- A) Отменить нельзя
- B) Стек не растёт
- C) Работает параллельно
- D) Использует таймеры

<details><summary>Ответ</summary>

**B.** Очередь.
→ [Экспертная теория](expert.ru.md)

</details>

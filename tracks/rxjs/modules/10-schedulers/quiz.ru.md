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
updated: 2026-12-08
---

# Квиз: 10 · Планировщики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `of(1).subscribe(console.log); console.log('x')` выведет:

- A) Порядок случаен
- B) 1, затем x
- C) x, затем 1
- D) Только x

<details><summary>Ответ</summary>

**B.** Синхронно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой планировщик использует микрозадачи?

- A) `queueScheduler`
- B) `animationFrameScheduler`
- C) `asapScheduler`
- D) `asyncScheduler`

<details><summary>Ответ</summary>

**C.** Как промисы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой планировщик у `interval` по умолчанию?

- A) `asapScheduler`
- B) `queueScheduler`
- C) Никакого
- D) `asyncScheduler`

<details><summary>Ответ</summary>

**D.** Таймеры.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `tap` стоит выше `observeOn(asyncScheduler)`:

- A) Выполнится синхронно
- B) Выполнится по таймеру
- C) Не выполнится
- D) Выполнится дважды

<details><summary>Ответ</summary>

**A.** Действует вниз.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `subscribeOn(asyncScheduler)` стоит в конце `pipe`:

- A) Ошибка
- B) Источник всё равно стартует позже
- C) Влияет только на следующие операторы
- D) Не действует

<details><summary>Ответ</summary>

**B.** Откладывает подписку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Переносит ли `observeOn` вычисления в другой поток?

- A) Только `asap`
- B) Только в Node
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Один поток.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что заменяет `of(1, 2, asyncScheduler)`?

- A) `defer`
- B) `timer(2)`
- C) `observeOn` внутри `of`
- D) `scheduled([1, 2], asyncScheduler)`

<details><summary>Ответ</summary>

**D.** Аргумент устарел.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Порядок: `async`, `asap`, `queue`, запланированные подряд:

- A) queue, asap, async
- B) async, asap, queue
- C) asap, queue, async
- D) queue, async, asap

<details><summary>Ответ</summary>

**A.** Стек, микрозадачи, таймеры.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `VirtualTimeScheduler` без `flush`:

- A) Ошибка
- B) Ничего не выполнится
- C) Выполнит сразу
- D) Выполнит по реальным часам

<details><summary>Ответ</summary>

**B.** Время двигается вручную.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем рекурсия через `queueScheduler` отличается от прямой?

- A) Использует таймеры
- B) Отменить нельзя
- C) Стек не растёт
- D) Работает параллельно

<details><summary>Ответ</summary>

**C.** Очередь.
→ [Экспертная теория](expert.ru.md)

</details>

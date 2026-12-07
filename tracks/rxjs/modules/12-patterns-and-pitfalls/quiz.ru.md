---
title: "Квиз: 12 · Паттерны и подвохи"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 12 · Паттерны и подвохи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где `takeUntil(destroy$)`?

- A) Не важно
- B) В конце `pipe`
- C) В начале
- D) Внутри `map`

<details><summary>Ответ</summary>

**B.** Иначе внутренние потоки переживут.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где выполнять побочные эффекты?

- A) В `filter`
- B) В `distinctUntilChanged`
- C) В `tap` или `subscribe`
- D) В `map`

<details><summary>Ответ</summary>

**C.** Преобразования должны быть чистыми.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `combineLatest` с источником, ещё ничего не выдавшим:

- A) Подставит `undefined`
- B) Ошибка
- C) Завершится
- D) Ничего не выдаст

<details><summary>Ответ</summary>

**D.** Нужен `startWith`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `takeUntil(a$)` до `switchMap(() => interval(10))`, сработал `a$`:

- A) Интервал продолжит тикать
- B) Всё остановится
- C) Ошибка
- D) Интервал перезапустится

<details><summary>Ответ</summary>

**A.** Завершён только внешний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `from(fetchData())` без подписки:

- A) Отправится при подписке
- B) Запрос уже отправлен
- C) Запрос не отправлен
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Функция вызвана сразу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `EMPTY.pipe(first())`:

- A) `undefined`
- B) Зависание
- C) Ошибка `EmptyError`
- D) Завершение

<details><summary>Ответ</summary>

**C.** `first` требует значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `actions$.pipe(scan(...))` без `shareReplay` и два подписчика:

- A) Состояние общее
- B) Второй получит ошибку
- C) Только первый получит значения
- D) У каждого своё накопление

<details><summary>Ответ</summary>

**D.** `scan` выполняется на подписку.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `takeWhile(p, true)` отличается тем, что:

- A) Пропускает значение, на котором условие ложно
- B) Инвертирует условие
- C) Не завершает поток
- D) Берёт только первое

<details><summary>Ответ</summary>

**A.** `inclusive`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `subscribe(async (v) => await save(v))`:

- A) Не компилируется
- B) Сохранения не ждут друг друга
- C) Идут по очереди
- D) Ошибки попадают в `error`

<details><summary>Ответ</summary>

**B.** Промис игнорируется; нужен `concatMap`.
→ [Экспертная теория](expert.ru.md)

</details>

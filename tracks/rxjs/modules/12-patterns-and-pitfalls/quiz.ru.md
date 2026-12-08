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
updated: 2026-12-08
---

# Квиз: 12 · Паттерны и подвохи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой набор для поиска по вводу?

- A) `toArray`, `exhaustMap`
- B) `debounceTime`, `distinctUntilChanged`, `switchMap`
- C) `throttleTime`, `scan`, `mergeMap`
- D) `delay`, `concatMap`

<details><summary>Ответ</summary>

**B.** Пауза, повторы, отмена.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где `takeUntil(destroy$)`?

- A) Внутри `map`
- B) Не важно
- C) В конце `pipe`
- D) В начале

<details><summary>Ответ</summary>

**C.** Иначе внутренние потоки переживут.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где выполнять побочные эффекты?

- A) В `map`
- B) В `filter`
- C) В `distinctUntilChanged`
- D) В `tap` или `subscribe`

<details><summary>Ответ</summary>

**D.** Преобразования должны быть чистыми.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `combineLatest` с источником, ещё ничего не выдавшим:

- A) Ничего не выдаст
- B) Подставит `undefined`
- C) Ошибка
- D) Завершится

<details><summary>Ответ</summary>

**A.** Нужен `startWith`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `takeUntil(a$)` до `switchMap(() => interval(10))`, сработал `a$`:

- A) Интервал перезапустится
- B) Интервал продолжит тикать
- C) Всё остановится
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Завершён только внешний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `from(fetchData())` без подписки:

- A) Ошибка
- B) Отправится при подписке
- C) Запрос уже отправлен
- D) Запрос не отправлен

<details><summary>Ответ</summary>

**C.** Функция вызвана сразу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `EMPTY.pipe(first())`:

- A) Завершение
- B) `undefined`
- C) Зависание
- D) Ошибка `EmptyError`

<details><summary>Ответ</summary>

**D.** `first` требует значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `actions$.pipe(scan(...))` без `shareReplay` и два подписчика:

- A) У каждого своё накопление
- B) Состояние общее
- C) Второй получит ошибку
- D) Только первый получит значения

<details><summary>Ответ</summary>

**A.** `scan` выполняется на подписку.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `takeWhile(p, true)` отличается тем, что:

- A) Берёт только первое
- B) Пропускает значение, на котором условие ложно
- C) Инвертирует условие
- D) Не завершает поток

<details><summary>Ответ</summary>

**B.** `inclusive`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `subscribe(async (v) => await save(v))`:

- A) Ошибки попадают в `error`
- B) Не компилируется
- C) Сохранения не ждут друг друга
- D) Идут по очереди

<details><summary>Ответ</summary>

**C.** Промис игнорируется; нужен `concatMap`.
→ [Экспертная теория](expert.ru.md)

</details>

---
title: "Квиз: 03 · Базовые операторы"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 03 · Базовые операторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `reduce` на `interval(100)`:

- A) Ошибка
- B) Ничего не выдаст
- C) Выдаёт каждые 100 мс
- D) Выдаст первое

<details><summary>Ответ</summary>

**B.** Ждёт завершения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Значения в `of(1,2).pipe(tap(A), tap(B))` обрабатываются:

- A) B1 A1 B2 A2
- B) Не определён
- C) A1 B1 A2 B2
- D) A1 A2 B1 B2

<details><summary>Ответ</summary>

**C.** Значение проходит весь конвейер.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `EMPTY.pipe(first())` даёт:

- A) Завершение
- B) `undefined`
- C) Тишину
- D) Ошибку `EmptyError`

<details><summary>Ответ</summary>

**D.** `first` требует значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `of(1,1,2,1).pipe(distinctUntilChanged())`:

- A) 1 2 1
- B) 1 2
- C) 1 1 2 1
- D) 2

<details><summary>Ответ</summary>

**A.** Сравниваются соседние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `takeWhile(x => x < 3, true)` на 1 2 3 4:

- A) 1 2 3 4
- B) 1 2 3
- C) 1 2
- D) 3 4

<details><summary>Ответ</summary>

**B.** Второй аргумент включает последний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `takeUntil(stop$)` — что происходит, когда `stop$` отдаёт значение?

- A) Пауза
- B) Значение добавляется в поток
- C) Поток завершается
- D) Ошибка

<details><summary>Ответ</summary>

**C.** Источник отписывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Счётчик во внешней переменной внутри `map` и две подписки:

- A) У каждой своё
- B) Сбрасывается
- C) Ошибка
- D) Состояние общее

<details><summary>Ответ</summary>

**D.** Замыкание одно на все подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `of(5,6).pipe(scan((a,x)=>a+x))` без начального значения:

- A) 5 11
- B) 11
- C) 0 5 11
- D) 5 6

<details><summary>Ответ</summary>

**A.** Первое значение проходит как есть.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `ignoreElements()` пропускает:

- A) Ничего
- B) Только `error` и `complete`
- C) Только `next`
- D) Всё

<details><summary>Ответ</summary>

**B.** Значения отбрасываются.
→ [Экспертная теория](expert.ru.md)

</details>

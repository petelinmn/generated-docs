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
updated: 2026-12-08
---

# Квиз: 03 · Базовые операторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что напечатает `of(1,2,3).pipe(scan((a,x)=>a+x,0))`?

- A) 1 2 3
- B) 1 3 6
- C) 6
- D) 0 1 3 6

<details><summary>Ответ</summary>

**B.** Каждый промежуточный итог.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `reduce` на `interval(100)`:

- A) Выдаст первое
- B) Ошибка
- C) Ничего не выдаст
- D) Выдаёт каждые 100 мс

<details><summary>Ответ</summary>

**C.** Ждёт завершения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Значения в `of(1,2).pipe(tap(A), tap(B))` обрабатываются:

- A) A1 A2 B1 B2
- B) B1 A1 B2 A2
- C) Не определён
- D) A1 B1 A2 B2

<details><summary>Ответ</summary>

**D.** Значение проходит весь конвейер.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `EMPTY.pipe(first())` даёт:

- A) Ошибку `EmptyError`
- B) Завершение
- C) `undefined`
- D) Тишину

<details><summary>Ответ</summary>

**A.** `first` требует значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `of(1,1,2,1).pipe(distinctUntilChanged())`:

- A) 2
- B) 1 2 1
- C) 1 2
- D) 1 1 2 1

<details><summary>Ответ</summary>

**B.** Сравниваются соседние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `takeWhile(x => x < 3, true)` на 1 2 3 4:

- A) 3 4
- B) 1 2 3 4
- C) 1 2 3
- D) 1 2

<details><summary>Ответ</summary>

**C.** Второй аргумент включает последний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `takeUntil(stop$)` — что происходит, когда `stop$` отдаёт значение?

- A) Ошибка
- B) Пауза
- C) Значение добавляется в поток
- D) Поток завершается

<details><summary>Ответ</summary>

**D.** Источник отписывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Счётчик во внешней переменной внутри `map` и две подписки:

- A) Состояние общее
- B) У каждой своё
- C) Сбрасывается
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Замыкание одно на все подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `of(5,6).pipe(scan((a,x)=>a+x))` без начального значения:

- A) 5 6
- B) 5 11
- C) 11
- D) 0 5 11

<details><summary>Ответ</summary>

**B.** Первое значение проходит как есть.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `ignoreElements()` пропускает:

- A) Всё
- B) Ничего
- C) Только `error` и `complete`
- D) Только `next`

<details><summary>Ответ</summary>

**C.** Значения отбрасываются.
→ [Экспертная теория](expert.ru.md)

</details>

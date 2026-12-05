---
title: "Квиз: Типы для асинхронного кода"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Типы для асинхронного кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип имеет `async function f() { return 1; }`?

- A) `() => Promise<unknown>`
- B) `() => Promise<number>`
- C) `() => number`
- D) `() => Promise<Promise<number>>`

<details><summary>Ответ</summary>

**B.** Обычное значение оборачивается в `Promise`; вложенных промисов не бывает.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что сообщит компилятор для `async function count(): number { return 1; }`?

- A) Предупреждение о медленной работе
- B) Ошибку, что `async` нельзя использовать без `await`
- C) Ошибку `TS1064`: тип результата должен быть `Promise<T>`
- D) Ничего, всё корректно

<details><summary>Ответ</summary>

**C.** Аннотация обязана быть глобальным `Promise<T>`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему `if (isAdmin(1))` для `isAdmin(): Promise<boolean>` — ошибка?

- A) Условия нельзя писать с функциями
- B) `boolean` нельзя возвращать из промиса
- C) Нужен `async` у вызывающей функции
- D) Промис всегда истинен, условие бессмысленно (`TS2801`)

<details><summary>Ответ</summary>

**D.** Компилятор подсказывает забытый `await`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой тип имеет `e` в `catch (e)` при `strict`?

- A) `unknown`
- B) `any`
- C) `Error`
- D) `never`

<details><summary>Ответ</summary>

**A.** `useUnknownInCatchVariables` входит в `strict`; нужно сужение.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой тип у `n` и `s` в `const [n, s] = await Promise.all([Promise.resolve(1), Promise.resolve("two")])`?

- A) `Promise<number>` и `Promise<string>`
- B) `number` и `string`
- C) Оба `string | number`
- D) Оба `unknown`

<details><summary>Ответ</summary>

**B.** Позиции кортежа сохраняются благодаря подсказке `| []` в сигнатуре.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как сузить элемент результата `allSettled`, чтобы получить `value`?

- A) Проверить `r instanceof Promise`
- B) Вызвать `await r`
- C) Проверить `r.status === "fulfilled"`
- D) Проверить `"value" in r` не получится, только приведение

<details><summary>Ответ</summary>

**C.** `PromiseSettledResult<T>` — размеченное объединение с полем `status`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даст `for (const x of asyncGen())` для `async function*`?

- A) Элементы-промисы
- B) Работает как `for await`
- C) Бесконечный цикл
- D) Ошибку `TS2488`: нужен `for await`

<details><summary>Ответ</summary>

**D.** Асинхронный итератор не имеет `[Symbol.iterator]`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как получить тип значения, которое вернёт `async function load()`?

- A) `Awaited<ReturnType<typeof load>>`
- B) `ReturnType<typeof load>`
- C) `typeof load`
- D) `Promise<typeof load>`

<details><summary>Ответ</summary>

**A.** `ReturnType` даёт `Promise<...>`, `Awaited` снимает обёртку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `[1, 2].forEach(async (n) => { ... })` компилируется без ошибок?

- A) Результат `forEach` — `Promise`
- B) Функция, возвращающая `Promise<void>`, присваивается колбэку с результатом `void`
- C) `forEach` умеет ждать промисы
- D) Компилятор не проверяет `async`-колбэки

<details><summary>Ответ</summary>

**B.** Возвращаемое значение void-колбэка игнорируется, поэтому ждать его никто не будет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чему равно `Awaited<Promise<Promise<number>>>`?

- A) `unknown`
- B) `never`
- C) `number`
- D) `Promise<number>`

<details><summary>Ответ</summary>

**C.** `Awaited` рекурсивно распаковывает thenable.
→ [Экспертная теория](expert.ru.md)

</details>

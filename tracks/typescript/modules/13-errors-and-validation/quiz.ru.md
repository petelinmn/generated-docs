---
title: "Квиз: Ошибки и валидация"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Квиз: Ошибки и валидация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип у переменной `e` в `catch (e)` при `strict`?

- A) `never`
- B) `unknown`
- C) `Error`
- D) `any`

<details><summary>Ответ</summary>

**B.** Бросить можно что угодно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `JSON.parse`?

- A) `object`
- B) `string`
- C) `any`
- D) `unknown`

<details><summary>Ответ</summary>

**C.** Поэтому результат лучше присвоить `unknown`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какую аннотацию допускает `catch (e: ...)`?

- A) `Error`
- B) `string`
- C) Любую
- D) `unknown` или `any`

<details><summary>Ответ</summary>

**D.** Остальные — ошибка TS1196.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Для чего `new Error(msg, { cause })`?

- A) Сохранить исходную причину
- B) Добавить код ошибки
- C) Отключить стек
- D) Сделать ошибку асинхронной

<details><summary>Ответ</summary>

**A.** Цепочка причин доступна как `error.cause`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что сужает функция `asserts v is T`?

- A) Ничего, это комментарий
- B) Тип `v` после её вызова
- C) Тип только внутри `if`
- D) Тип результата вызова

<details><summary>Ответ</summary>

**B.** При неудаче функция бросает исключение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `assertNever(s)` в `default` ветке `switch`?

- A) Включает строгий режим
- B) Заменяет `break`
- C) Ошибка компиляции при необработанном варианте
- D) Ничего

<details><summary>Ответ</summary>

**C.** `s` должен быть типа `never`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что вернёт `Promise.allSettled` для отклонённого промиса?

- A) Бросит исключение
- B) `undefined`
- C) `null`
- D) `{ status: "rejected", reason }`

<details><summary>Ответ</summary>

**D.** `allSettled` сам не отклоняется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда выполняется `[Symbol.dispose]()` для `using c = ...`?

- A) При выходе из блока, в том числе при исключении
- B) Сразу после объявления
- C) Только при ошибке
- D) Никогда без вызова вручную

<details><summary>Ответ</summary>

**A.** По смыслу — `try/finally`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Скомпилируется ли `function isUser(v: unknown): v is User { return true; }`?

- A) Только без `strict`
- B) Да, компилятор доверяет защитнику
- C) Нет, возвращает не boolean
- D) Нет, нет проверки структуры

<details><summary>Ответ</summary>

**B.** Тело защитника не проверяется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что вернёт `f()`, если в `try` стоит `return 1`, а в `finally` — `return 2`?

- A) `undefined`
- B) Исключение
- C) `2`
- D) `1`

<details><summary>Ответ</summary>

**C.** `finally` перекрывает возвращаемое значение.
→ [Экспертная теория](expert.ru.md)

</details>

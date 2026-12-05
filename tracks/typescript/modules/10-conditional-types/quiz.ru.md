---
title: "Квиз: Условные типы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Условные типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чему равен `IsString<"abc">` для `T extends string ? "yes" : "no"`?

- A) `never`
- B) `"yes"`
- C) `"no"`
- D) `boolean`

<details><summary>Ответ</summary>

**B.** Литерал присваивается `string`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чему равен `ToArray<string | number>` для `T extends unknown ? T[] : never`?

- A) `never`
- B) `unknown[]`
- C) `string[] | number[]`
- D) `(string | number)[]`

<details><summary>Ответ</summary>

**C.** Голый параметр распределяется.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что извлекает `T extends Promise<infer U> ? U : T`?

- A) Сам промис
- B) Ошибку промиса
- C) Ничего
- D) Значение промиса

<details><summary>Ответ</summary>

**D.** `infer` выводит `U`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `[T] extends [U]`?

- A) Проверку без распределения
- B) Массив типов
- C) Ошибку
- D) Распределение

<details><summary>Ответ</summary>

**A.** Обёртка отключает распределение.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `return x instanceof Error ? ... : ...` не компилируется для результата `Result<T>`?

- A) `Error` — не тип
- B) Условный тип внутри тела не разрешён и не сужается
- C) `instanceof` запрещён
- D) Нужен `async`

<details><summary>Ответ</summary>

**B.** Нужен `as` или перегрузки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что вернёт `Pair<{ a: string; b: number }>` для `T extends { a: infer X; b: infer X } ? X : never`?

- A) `never`
- B) `unknown`
- C) `string | number`
- D) `string & number`

<details><summary>Ответ</summary>

**C.** Ковариантные позиции дают объединение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `infer H extends number`?

- A) Приводит к `number`
- B) Запрещает `infer`
- C) Ничего
- D) Ограничивает выводимый тип

<details><summary>Ответ</summary>

**D.** TS 4.7+.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как через условный тип получить ключи, значения которых не функции?

- A) Отображение с `never` для функций и индексация `[keyof T]`
- B) `Exclude<T, Function>`
- C) `Omit<T, Function>`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** `never` исчезает при индексации.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чему равен `Y<any>` для `T extends string ? "s" : "n"`?

- A) `any`
- B) `"s" | "n"`
- C) `"s"`
- D) `"n"`

<details><summary>Ответ</summary>

**B.** `any` даёт обе ветки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что получится из `IsNever<never>` при `T extends never ? true : false`?

- A) `false`
- B) `boolean`
- C) `never`
- D) `true`

<details><summary>Ответ</summary>

**C.** Нужен `[T] extends [never]`.
→ [Экспертная теория](expert.ru.md)

</details>

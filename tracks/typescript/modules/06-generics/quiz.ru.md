---
title: "Квиз: Дженерики"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Дженерики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип у `identity(5)` для `function identity<T>(x: T): T`?

- A) `T`
- B) `number`
- C) `any`
- D) `unknown`

<details><summary>Ответ</summary>

**B.** `T` выводится из аргумента.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что даёт ограничение `<T extends { length: number }>`?

- A) Запрет строк
- B) Ускорение
- C) Доступ к `x.length` внутри функции
- D) Ничего

<details><summary>Ответ</summary>

**C.** Ограничение даёт известные свойства.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт при `s.push("a")` для `Stack<number>`?

- A) Строка добавится
- B) Ошибка при выполнении
- C) Преобразование в число
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**D.** `T` подставлен как `number`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что значит `<T = unknown>`?

- A) Значение по умолчанию параметра типа
- B) Присваивание
- C) Ограничение
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Используется, если аргумент не задан.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт `first([])` при `first<T>(xs: readonly T[]): T | undefined`?

- A) `unknown`
- B) `undefined`: `T` выведен как `never`
- C) `any`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Нет кандидатов для `T`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает модификатор `const` у `<const T>`?

- A) Запрещает вывод
- B) Требует `readonly`-ввод
- C) Сохраняет литералы при выводе
- D) Делает функцию константой

<details><summary>Ответ</summary>

**C.** Как `as const` в вызове.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает `out T` в `interface Producer<out T>`?

- A) `T` используется только как вход
- B) `T` исключается
- C) `T` необязателен
- D) `T` ковариантен: используется только как результат

<details><summary>Ответ</summary>

**D.** `in` — контравариантный.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как передать конструктор дженерик-функции?

- A) `ctor: new () => T`
- B) `ctor: T`
- C) `new T()`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** `T` как значение не существует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `create<number>()` с `return {} as T` компилируется?

- A) `{}` — это `number`
- B) `as` не проверяет значение
- C) Это ошибка компилятора
- D) Дженерики проверяются во время выполнения

<details><summary>Ответ</summary>

**B.** Типы стираются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что происходит при `pick(1, "x")` для `pick<T>(a: T, b: T)`?

- A) `T` = `unknown`
- B) `T` = `any`
- C) Ошибка: `T` выведен по первому аргументу, `"x"` ему не подходит
- D) `T` = `number | string`

<details><summary>Ответ</summary>

**C.** Объединение нужно указать явно: `pick<number | string>`.
→ [Экспертная теория](expert.ru.md)

</details>

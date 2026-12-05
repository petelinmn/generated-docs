---
title: "Квиз: Объединения и сужение"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Объединения и сужение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что доступно у значения `string | number` без сужения?

- A) Только методы `string`
- B) Только общее, например `toString`
- C) Все методы обоих типов
- D) Ничего

<details><summary>Ответ</summary>

**B.** Остальное требует сужения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что сужает `typeof x === "string"`?

- A) Весь код после
- B) Только `const`-переменные
- C) `x` до `string` в ветке `if`
- D) Ничего

<details><summary>Ответ</summary>

**C.** Сужение действует в ветке.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как называется объединение с общим полем `kind`?

- A) Условное
- B) Индексное
- C) Отображаемое
- D) Размеченное

<details><summary>Ответ</summary>

**D.** Поле — дискриминант.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чему равен `string & number`?

- A) `never`
- B) `string | number`
- C) `unknown`
- D) `any`

<details><summary>Ответ</summary>

**A.** Общих значений нет.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт в `default: return assertNever(s)` при новом необработанном варианте?

- A) Предупреждение линтера
- B) Ошибка компиляции
- C) Ошибка при выполнении без предупреждений
- D) Ничего

<details><summary>Ответ</summary>

**B.** В `s` останется необработанный вариант.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает предикат `p is Cat`?

- A) Приводит значение к `Cat`
- B) Меняет класс
- C) Сужает `p` до `Cat` в вызывающем коде
- D) Проверяет тип автоматически

<details><summary>Ответ</summary>

**C.** Корректность — на авторе функции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что вернёт `parse(null)` для `unknown`-разбора с ветками `typeof` и `"id" in x`?

- A) Ошибку времени выполнения
- B) `undefined`
- C) `null`
- D) Запасное значение: `x !== null` защищает `in`

<details><summary>Ответ</summary>

**D.** `typeof null` — `"object"`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чему равен `ToArray<string | number>` для `T extends unknown ? T[] : never`?

- A) `string[] | number[]`
- B) `(string | number)[]`
- C) `never`
- D) `unknown[]`

<details><summary>Ответ</summary>

**A.** Условные типы распределяются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `typeof u.v === "number"` не сужает `u` к варианту с `v: number`?

- A) Нужен `as`
- B) `v` не литеральный дискриминант
- C) `typeof` не работает со свойствами
- D) Ошибка компилятора

<details><summary>Ответ</summary>

**B.** Дискриминантом служит литеральное поле.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как вызвать значение типа `((x: string) => void) | ((x: number) => void)`?

- A) Как угодно
- B) Нельзя вызывать
- C) Аргументом, подходящим обоим параметрам (`string & number`)
- D) Строкой или числом

<details><summary>Ответ</summary>

**C.** Параметры пересекаются.
→ [Экспертная теория](expert.ru.md)

</details>

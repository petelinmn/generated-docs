---
title: "Квиз: Отображаемые и шаблонные типы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Отображаемые и шаблонные типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чему равен `keyof { id: number; name: string }`?

- A) `["id", "name"]`
- B) `"id" | "name"`
- C) `string`
- D) `number | string`

<details><summary>Ответ</summary>

**B.** Объединение литералов ключей.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как получить объединение значений из `const roles = ["a", "b"] as const`?

- A) `typeof roles`
- B) `roles[]`
- C) `(typeof roles)[number]`
- D) `keyof roles`

<details><summary>Ответ</summary>

**C.** Индексация по `number`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `{ [K in keyof T]-?: T[K] }`?

- A) Делает свойства необязательными
- B) Удаляет свойства
- C) Делает `readonly`
- D) Делает все свойства обязательными

<details><summary>Ответ</summary>

**D.** `-?` снимает необязательность.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чему равен `` `${"a" | "b"}-${1 | 2}` ``?

- A) `"a-1" | "a-2" | "b-1" | "b-2"`
- B) `"a-1"`
- C) `string`
- D) `never`

<details><summary>Ответ</summary>

**A.** Декартово произведение.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт с ключом, если `as` в отображении вернёт `never`?

- A) Ключ остаётся
- B) Ключ исключается
- C) Ошибка
- D) Ключ становится `unknown`

<details><summary>Ответ</summary>

**B.** Так фильтруют ключи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для чего `Capitalize<string & K>`?

- A) Убрать `readonly`
- B) Преобразовать в число
- C) Оставить только строковые ключи
- D) Ускорить компиляцию

<details><summary>Ответ</summary>

**C.** `K` может быть `symbol`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт отображение `{ [K in keyof T]: T[K] }` для `T = [number, string]`?

- A) Объект с ключами `"0"`, `"1"`
- B) `never`
- C) Массив `(number | string)[]`
- D) Кортеж `[number, string]`

<details><summary>Ответ</summary>

**D.** Гомоморфные отображения сохраняют кортежи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что опишет тип `` `${number}px` ``?

- A) Строки вида число + `px`
- B) Только `"0px"`
- C) Любую строку
- D) Число

<details><summary>Ответ</summary>

**A.** `"12.5px"` подходит, `"abcpx"` нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `Object.keys(user)` не возвращает `(keyof User)[]`?

- A) Из-за `strict`
- B) Во время выполнения у объекта могут быть лишние ключи
- C) Это ошибка
- D) `Object.keys` — устаревший

<details><summary>Ответ</summary>

**B.** Структурная типизация допускает лишние свойства.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что произойдёт при шаблонном типе с произведением двух объединений по 1000 членов?

- A) Тип станет `string`
- B) Тип станет `never`
- C) Ошибка: слишком большое объединение
- D) Компилируется мгновенно

<details><summary>Ответ</summary>

**C.** Произведение 1 000 000 превышает предел.
→ [Экспертная теория](expert.ru.md)

</details>

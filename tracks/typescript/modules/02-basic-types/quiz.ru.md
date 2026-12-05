---
title: "Квиз: Базовые типы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Базовые типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сообщит компилятор для `let count: number = 1; count = "two";`?

- A) Переменная станет `any`
- B) Ошибку: `string` нельзя присвоить `number`
- C) Ничего: `let` допускает любой тип
- D) Предупреждение во время выполнения

<details><summary>Ответ</summary>

**B.** Аннотация фиксирует тип переменной.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип правильнее для строки?

- A) `Str`
- B) `text`
- C) `string`
- D) `String`

<details><summary>Ответ</summary>

**C.** `String` — тип объекта-обёртки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `point[2]` для `[number, number]`?

- A) `undefined`
- B) `any`
- C) `number`
- D) Ошибку компиляции: нет элемента с индексом 2

<details><summary>Ответ</summary>

**D.** Длина кортежа входит в тип.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что можно сделать со значением типа `unknown` без сужения?

- A) Почти ничего: присвоить `unknown`/`any`, сравнить
- B) Вызвать любой метод
- C) Прочитать любое свойство
- D) Присвоить `number`

<details><summary>Ответ</summary>

**A.** Поэтому `unknown` безопаснее `any`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой тип у `l` в `let l = "up"`?

- A) `unknown`
- B) `string`
- C) `"up"`
- D) `any`

<details><summary>Ответ</summary>

**B.** Для `let` литерал расширяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `as const` для `[1, 2, 3]`?

- A) Даёт `number[]`
- B) Ничего
- C) Даёт `readonly [1, 2, 3]`
- D) Замораживает массив при выполнении

<details><summary>Ответ</summary>

**C.** Только тип, не `Object.freeze`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт при `const n: number = 42; const c: Color = n;` для числового `enum Color`?

- A) Ошибка компиляции
- B) Ошибка при выполнении
- C) `c` станет `Color.Red`
- D) Скомпилируется

<details><summary>Ответ</summary>

**D.** Числовые `enum` принимают любое значение типа `number`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем присваивать значение в ветке `default` переменной типа `never`?

- A) Чтобы получить ошибку, если добавят новый вариант
- B) Чтобы ускорить код
- C) Чтобы очистить память
- D) Это синтаксическая необходимость

<details><summary>Ответ</summary>

**A.** Исчерпывающая проверка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем отличается `{}` от `object`?

- A) `{}` — только пустой объект
- B) `{}` принимает примитивы, `object` — нет
- C) Ничем
- D) `object` принимает `null`

<details><summary>Ответ</summary>

**B.** `{}` — «не `null` и не `undefined`».
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `erasableSyntaxOnly` запрещает `enum`?

- A) `enum` работает медленно
- B) Из-за `strict`
- C) `enum` порождает код времени выполнения, а флаг допускает только стирание типов
- D) `enum` устарел

<details><summary>Ответ</summary>

**C.** Нужно для запуска `.ts` в Node.js без сборки.
→ [Экспертная теория](expert.ru.md)

</details>

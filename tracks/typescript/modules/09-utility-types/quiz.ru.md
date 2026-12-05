---
title: "Квиз: Служебные типы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Служебные типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `Partial<User>`?

- A) Делает свойства `null`
- B) Делает все свойства необязательными
- C) Удаляет свойства
- D) Делает свойства `readonly`

<details><summary>Ответ</summary>

**B.** Для патчей и частичных обновлений.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип выбирает ключи `"id" | "name"` из `User`?

- A) `Partial<User>`
- B) `Record<User, string>`
- C) `Pick<User, "id" | "name">`
- D) `Omit<User, "id" | "name">`

<details><summary>Ответ</summary>

**C.** `Omit` делает обратное.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даст `Record<"a" | "b", number>`?

- A) Массив из двух чисел
- B) Объект с любыми ключами
- C) Ошибку
- D) Объект с обязательными `a` и `b` типа `number`

<details><summary>Ответ</summary>

**D.** Набор ключей фиксирован.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как получить тип параметров функции?

- A) `Parameters<typeof f>`
- B) `ReturnType<typeof f>`
- C) `Args<f>`
- D) `typeof f[0]`

<details><summary>Ответ</summary>

**A.** Результат — кортеж.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт при `Omit<User, "idd">`, если такого ключа нет?

- A) Результат `never`
- B) Ничего не исключится, ошибки нет
- C) Ошибка компиляции
- D) Исключится `id`

<details><summary>Ответ</summary>

**B.** `Omit` принимает любой ключ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Глубоко ли `Readonly<T>`?

- A) Только для массивов
- B) Только для классов
- C) Нет, только верхний уровень
- D) Да

<details><summary>Ответ</summary>

**C.** Вложенные объекты изменяемы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `NoInfer<T>`?

- A) Чтобы отключить типы
- B) Чтобы сделать тип `any`
- C) Чтобы запретить дженерики
- D) Чтобы позиция не влияла на вывод `T`

<details><summary>Ответ</summary>

**D.** TS 5.4+.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как получить значение, которое вернёт асинхронная `load`?

- A) `Awaited<ReturnType<typeof load>>`
- B) `ReturnType<typeof load>`
- C) `Promise<typeof load>`
- D) `typeof load`

<details><summary>Ответ</summary>

**A.** `ReturnType` даёт `Promise<…>`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `Omit<A | B, "k">` теряет различие вариантов?

- A) `Omit` стирает типы
- B) Он не распределяется: `keyof (A | B)` — общие ключи
- C) Это ошибка компилятора
- D) `Omit` работает только с классами

<details><summary>Ответ</summary>

**B.** Нужна распределяющая версия.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как реализован `Uppercase<S>`?

- A) Отображаемым типом
- B) Функцией `toUpperCase`
- C) Встроен в компилятор (intrinsic)
- D) Рекурсивным условным типом

<details><summary>Ответ</summary>

**C.** Выразить его на языке типов нельзя.
→ [Экспертная теория](expert.ru.md)

</details>

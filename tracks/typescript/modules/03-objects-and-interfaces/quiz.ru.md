---
title: "Квиз: Объекты и интерфейсы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Объекты и интерфейсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сообщит компилятор для `const u: User = { id: 1, name: "Ann", admin: true }`, если в `User` нет `admin`?

- A) Свойство будет удалено
- B) Ошибку избыточного свойства
- C) Ничего
- D) Предупреждение

<details><summary>Ответ</summary>

**B.** Свежий литерал проверяется строго.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Подойдёт ли экземпляр класса с полем `id: number` под `interface HasId { id: number }`?

- A) Нет: класс — не объект
- B) Только если класс наследует интерфейс
- C) Да: типизация структурная
- D) Нет: нужен `implements`

<details><summary>Ответ</summary>

**C.** `implements` — лишь проверка.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает `email?: string`?

- A) Поле только для чтения
- B) Поле может быть `null`
- C) Поле удаляется
- D) Поле необязательное: `string | undefined`

<details><summary>Ответ</summary>

**D.** Вопросительный знак — необязательность.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как описать словарь «строка → число»?

- A) `{ [key: string]: number }` или `Record<string, number>`
- B) `{ string: number }`
- C) `Map<number>`
- D) `number[string]`

<details><summary>Ответ</summary>

**A.** Это индексная сигнатура.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт при двух `type Config = ...` с одним именем?

- A) Предупреждение
- B) Ошибка дублирования
- C) Слияние
- D) Побеждает последнее

<details><summary>Ответ</summary>

**B.** Сливаются только интерфейсы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `readonly items: string[]`?

- A) Запрещает чтение
- B) Делает массив кортежем
- C) Запрещает присвоить `items`, но `items.push` разрешён
- D) Замораживает массив

<details><summary>Ответ</summary>

**C.** `readonly` поверхностен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `noUncheckedIndexedAccess`?

- A) Ускоряет компиляцию
- B) Запрещает индексные сигнатуры
- C) Включает `strict`
- D) Добавляет `undefined` к результату доступа по индексу

<details><summary>Ответ</summary>

**D.** Значения по ключу может не быть.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чему равен `keyof { id: number; name: string }`?

- A) `"id" | "name"`
- B) `string`
- C) `number | string`
- D) `("id", "name")`

<details><summary>Ответ</summary>

**A.** Это объединение имён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чему равен тип свойства `a` в `{ a: string } & { a: number }`?

- A) Ошибка компиляции при объявлении
- B) `never`
- C) `string | number`
- D) `unknown`

<details><summary>Ответ</summary>

**B.** Пересечение `string & number` пусто.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `interface extends` обычно быстрее `&`?

- A) Он стирается раньше
- B) Нет разницы
- C) Интерфейсы — именованные типы: кэшируются и сравниваются по ссылке
- D) Он не проверяется

<details><summary>Ответ</summary>

**C.** Пересечения вычисляются заново.
→ [Экспертная теория](expert.ru.md)

</details>

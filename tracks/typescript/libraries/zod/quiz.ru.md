---
title: "Квиз: Zod (TypeScript)"
lang: ru
track: typescript
kind: library
doc: quiz
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Zod (TypeScript)

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как получить тип TypeScript из схемы `User`?

- A) `z.type(User)`
- B) `z.infer<typeof User>`
- C) `typeof User`
- D) `User.type`

<details><summary>Ответ</summary>

**B.** `typeof User` — это тип самой схемы (`ZodObject<...>`), а не данных.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт при `r.data.id`, если `r` — результат `safeParse`, а `success` не проверен?

- A) Компилируется и работает
- B) Бросается `ZodError`
- C) Ошибка компиляции `TS18048`: `r.data` возможно `undefined`
- D) Компилируется, во время выполнения всегда ошибка

<details><summary>Ответ</summary>

**C.** Результат — объединение; сужается только проверкой `success`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему `JSON.parse(text)` опасен для типизированного кода?

- A) Бросает исключение всегда
- B) Возвращает `unknown`
- C) Не умеет читать числа
- D) Возвращает `any`, и компилятор ничего не проверяет

<details><summary>Ответ</summary>

**D.** Схема превращает `any` в проверенное значение.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой тип получит поле `d: z.string().default("x")` в `z.output`?

- A) `d: string` (обязательное)
- B) `d?: string`
- C) `d: string | undefined`
- D) `d: "x"`

<details><summary>Ответ</summary>

**A.** В `z.input` ключ необязателен, в `z.output` — всегда есть.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что даёт `z.object({ a: z.string() })` на входе `{ a: "x", extra: 1 }`?

- A) `undefined`
- B) `{ a: "x" }` — лишний ключ отброшен
- C) Ошибку
- D) `{ a: "x", extra: 1 }`

<details><summary>Ответ</summary>

**B.** Ошибку даёт `strictObject`, сохраняет `looseObject`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Чему равны `z.input` и `z.output` для `z.string().transform((s) => s.length)`?

- A) оба `number`
- B) вход `number`, выход `string`
- C) вход `string`, выход `number`
- D) оба `string`

<details><summary>Ответ</summary>

**C.** `transform` меняет тип выхода.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как заставить `tsc` ругаться, когда в `discriminatedUnion` добавили новый вариант, а `switch` не обновили?

- A) Добавить `strict` в схему
- B) Использовать `union` вместо `discriminatedUnion`
- C) Это невозможно
- D) В `default` присвоить значение переменной типа `never`

<details><summary>Ответ</summary>

**D.** Неучтённый вариант нельзя присвоить `never` — `TS2322`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как связать схему с уже существующим интерфейсом `Account`, не потеряв методы схемы?

- A) `schema satisfies z.ZodType<Account>`
- B) `const schema: z.ZodType<Account>`
- C) `schema as Account`
- D) `z.infer<Account>`

<details><summary>Ответ</summary>

**A.** Аннотация сужает тип схемы до `ZodType<Account>`, `satisfies` — нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `brand<"UserId">()` во время выполнения?

- A) Замораживает значение
- B) Ничего: влияет только на тип
- C) Добавляет поле `UserId` к значению
- D) Проверяет, что значение — UUID

<details><summary>Ответ</summary>

**B.** Номинальность обеспечивает компилятор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему рекурсивной схеме нужна явная аннотация `z.ZodType<Category>`?

- A) Так быстрее во время выполнения
- B) Требует режим `strict`
- C) Тип, зависящий от самого себя, TypeScript не выводит
- D) Без неё не работает `parse`

<details><summary>Ответ</summary>

**C.** Тип объявляют вручную, ссылку на себя пишут геттером или `z.lazy`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему при `exactOptionalPropertyTypes` значение `{ a: undefined }` допустимо для `z.infer<z.object({ a: z.string().optional() })>`?

- A) Опция не действует на выведенные типы
- B) Это баг zod
- C) Опция работает только для классов
- D) Тип поля — `a?: string | undefined`: `undefined` указан явно

<details><summary>Ответ</summary>

**D.** Именно явный `| undefined` отключает запрет.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что произойдёт при `node file.ts` с `enum Color { Red = "red" }`?

- A) `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`: enum не поддерживается в режиме стирания типов
- B) Работает как обычно
- C) Предупреждение, но работает
- D) Ошибка типов `tsc`

<details><summary>Ответ</summary>

**A.** `tsx` или `tsc` умеют генерировать код для enum; Node.js — нет.
→ [Экспертная теория](expert.ru.md)

</details>

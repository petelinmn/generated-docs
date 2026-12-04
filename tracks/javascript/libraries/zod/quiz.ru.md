---
title: "Квиз: Zod"
lang: ru
track: javascript
kind: library
doc: quiz
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Zod

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `safeParse` при неверных данных?

- A) Исправляет данные
- B) Возвращает `{ success: false, error }`
- C) Бросает `ZodError`
- D) Возвращает `null`

<details><summary>Ответ</summary>

**B.** Бросает как раз `parse`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что по умолчанию делает `z.object` с лишними ключами?

- A) Сохраняет
- B) Переименовывает
- C) Отбрасывает их
- D) Бросает ошибку

<details><summary>Ответ</summary>

**C.** Ошибку даёт `strictObject`, сохраняет `looseObject`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `z.string().default("x")` на входе `null`?

- A) `"x"`
- B) `null`
- C) `undefined`
- D) Ошибку проверки

<details><summary>Ответ</summary>

**D.** `default` работает только на `undefined`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как получить тип TypeScript из схемы `User`?

- A) `z.infer<typeof User>`
- B) `typeof User`
- C) `User.type`
- D) `z.type(User)`

<details><summary>Ответ</summary>

**A.** Тип выводится из схемы.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чему равно `z.coerce.boolean().parse("false")`?

- A) `undefined`
- B) `true`
- C) `false`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Используется `Boolean(value)`; для строк нужен `z.stringbool()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно, если в схеме есть `async` `refine`?

- A) `await` перед `parse`
- B) `z.async()`
- C) `parseAsync` или `safeParseAsync`
- D) Ничего

<details><summary>Ответ</summary>

**C.** Обычный `parse` бросит ошибку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `discriminatedUnion`?

- A) Объединение объектов
- B) Перебор всех вариантов
- C) Асинхронная проверка
- D) Выбор варианта по полю-метке

<details><summary>Ответ</summary>

**D.** Ошибка точнее, проверка быстрее, чем у `union`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как проверить уже преобразованное значение?

- A) `pipe` в следующую схему
- B) `transform` дважды
- C) `catch`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** `schema.transform(...).pipe(next)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `refine` на объекте иногда не вызывается?

- A) Только в strict-режиме
- B) Поле имеет неверный тип
- C) Это баг
- D) Нужен `await`

<details><summary>Ответ</summary>

**B.** На мягкие ошибки вроде `too_small` оно всё же срабатывает.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `brand` во время выполнения?

- A) Добавляет поле
- B) Замораживает значение
- C) Ничего: влияет только на тип
- D) Проверяет тип

<details><summary>Ответ</summary>

**C.** Это номинальная типизация на уровне TypeScript.
→ [Экспертная теория](expert.ru.md)

</details>

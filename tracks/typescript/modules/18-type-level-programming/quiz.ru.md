---
title: "Квиз: Программирование на уровне типов"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Программирование на уровне типов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что в типах играет роль цикла?

- A) `typeof`
- B) Рекурсия
- C) `for`
- D) `keyof`

<details><summary>Ответ</summary>

**B.** Рекурсивные условные типы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как на уровне типов получить длину кортежа `T`?

- A) `keyof T`
- B) `T.length`
- C) `T["length"]`
- D) `length<T>`

<details><summary>Ответ</summary>

**C.** Это числовой литерал для кортежа.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даст `Head<[1, 2, 3]>` для `T extends readonly [infer H, ...unknown[]] ? H : never`?

- A) `[2, 3]`
- B) `never`
- C) `number`
- D) `1`

<details><summary>Ответ</summary>

**D.** `infer H` захватывает первый элемент.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `CamelCase<"user_first_name">` из примера?

- A) `"userFirstName"`
- B) `"user_first_name"`
- C) `string`
- D) `never`

<details><summary>Ответ</summary>

**A.** Рекурсия по `_` и `Capitalize`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт `get(cfg, "db.nope")`, если `P extends Paths<T>`?

- A) `any`
- B) Ошибку компиляции
- C) `undefined`
- D) `never`

<details><summary>Ответ</summary>

**B.** Путь не входит в объединение допустимых.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `...p: E[K] extends undefined ? [] : [E[K]]` в `emit`?

- A) Запрещает вызов
- B) Ничего
- C) Убирает аргумент для событий без данных
- D) Делает все аргументы необязательными

<details><summary>Ответ</summary>

**C.** Для `undefined` кортеж аргументов пуст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даст `Count<1000>` (хвостовая рекурсия) в TypeScript 7.0.2?

- A) Тип `1000`
- B) `never`
- C) `any`
- D) Ошибка TS2589

<details><summary>Ответ</summary>

**D.** 900 ещё проходит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что отличает brand-тип с `unique symbol` в ключе?

- A) Метку нельзя подделать обычным свойством
- B) Он быстрее
- C) Он проверяется во время выполнения
- D) Он шифрует значение

<details><summary>Ответ</summary>

**A.** Ключ — уникальный символ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `IsUnion` и `UnionToIntersection` рискованны в публичных API?

- A) Они не работают с `string`
- B) Результат зависит от распределения, контравариантности и порядка
- C) Они слишком медленны
- D) Они запрещены

<details><summary>Ответ</summary>

**B.** Нужны тесты типов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что вызывает TS2589?

- A) Отсутствие `strict`
- B) Неверный `module`
- C) Слишком глубокое или бесконечное раскрытие типа
- D) Ошибка синтаксиса

<details><summary>Ответ</summary>

**C.** «Type instantiation is excessively deep».
→ [Экспертная теория](expert.ru.md)

</details>

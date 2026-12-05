---
title: "Квиз: Устройство системы типов"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Устройство системы типов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Присвоится ли объект класса с полями `x, y, z` переменной типа `{ x: number; y: number }`?

- A) Только через `as`
- B) Да: типизация структурная
- C) Нет: лишнее поле `z`
- D) Только при `strict: false`

<details><summary>Ответ</summary>

**B.** Для переменной проверки избыточных свойств нет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип у `let a = "x"`?

- A) `unknown`
- B) `never`
- C) `string`
- D) `"x"`

<details><summary>Ответ</summary>

**C.** `let` расширяет литерал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `satisfies`?

- A) Приводит значение к типу
- B) Расширяет тип
- C) Ничего
- D) Проверяет значение, сохраняя его точный тип

<details><summary>Ответ</summary>

**D.** Аннотация, наоборот, расширяет тип.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Присваивается ли `never` переменной типа `string`?

- A) Да
- B) Нет
- C) Только при `any`
- D) Только через `!`

<details><summary>Ответ</summary>

**A.** `never` — подтип любого типа.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт при `const bad: Handler<Animal> = onDog` (`Handler<T> = (x: T) => void`, `strictFunctionTypes`)?

- A) Ошибка выполнения
- B) Ошибка: параметры контравариантны
- C) Всё компилируется
- D) Только предупреждение

<details><summary>Ответ</summary>

**B.** Обработчик `Dog` не примет любое `Animal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем метод `put(x: T): void` отличается от свойства `put: (x: T) => void`?

- A) Метод быстрее
- B) Свойство нельзя вызвать
- C) Параметры метода сравниваются двувариантно
- D) Ничем

<details><summary>Ответ</summary>

**C.** Это сделано для совместимости с реальными API.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что решает бренд `string & { __brand: "UserId" }`?

- A) Шифрует значение
- B) Проверяет формат во время выполнения
- C) Ускоряет сравнение
- D) Не даёт подставить обычную строку вместо `UserId`

<details><summary>Ответ</summary>

**D.** Бренд существует только в типах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт аннотация `interface P<out T>`?

- A) Явную ковариантность параметра `T`
- B) Явную контравариантность
- C) Приватность `T`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Компилятор проверяет её по членам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `Dog[]` присваивается `Animal[]`, хотя это небезопасно?

- A) Из-за `any`
- B) Массивы ковариантны по соображениям удобства
- C) Это ошибка компилятора
- D) Из-за `strictFunctionTypes`

<details><summary>Ответ</summary>

**B.** Решение — `readonly Animal[]`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что выведет проверка `Equal<typeof t, readonly [1, "a"]>` для `tuple(1, "a")` с `<const T extends readonly unknown[]>`?

- A) Ошибка компиляции
- B) `never`
- C) `true`
- D) `false`

<details><summary>Ответ</summary>

**C.** `const` на параметре типа выводит литералы.
→ [Экспертная теория](expert.ru.md)

</details>

---
title: "Квиз: Функции"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Функции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сообщит компилятор для `add(1)` при `add(a: number, b: number)`?

- A) `b` получит `0`
- B) Ошибку: ожидается 2 аргумента
- C) Ничего: `b` будет `undefined`
- D) Предупреждение

<details><summary>Ответ</summary>

**B.** Число аргументов проверяется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип у `n` в `[1, 2].map((n) => n * 2)`?

- A) `unknown`
- B) Ошибка: нужна аннотация
- C) `number` (из контекста)
- D) `any`

<details><summary>Ответ</summary>

**C.** Контекстная типизация.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Можно ли присвоить `() => 42` типу `() => void`?

- A) Нет: типы различаются
- B) Только с приведением
- C) Только в `strict: false`
- D) Да: результат игнорируется

<details><summary>Ответ</summary>

**D.** Это правило void-колбэков.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как задать параметр, который можно не передавать?

- A) `name?: string` или значение по умолчанию
- B) `name: string?`
- C) `name = undefined: string`
- D) `optional name: string`

<details><summary>Ответ</summary>

**A.** `?` ставится после имени.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какую сигнатуру видит внешний код у перегруженной функции?

- A) Никакую
- B) Только объявленные перегрузки
- C) Только реализацию
- D) Обе

<details><summary>Ответ</summary>

**B.** Реализация скрыта.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `this: Counter` в параметрах?

- A) Привязывает `this` во время выполнения
- B) Ничего
- C) Задаёт тип `this`, при компиляции стирается
- D) Добавляет параметр

<details><summary>Ответ</summary>

**C.** Только проверка типов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что вернёт `const f = () => { ok: true }`?

- A) `{ ok: true }`
- B) Ошибка компиляции
- C) `true`
- D) `undefined`: это блок с меткой

<details><summary>Ответ</summary>

**D.** Нужны скобки `({ ok: true })`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 В чём отличие `asserts x is string` от `x is string`?

- A) `asserts` бросает исключение и сужает тип после вызова
- B) Ничем
- C) `asserts` возвращает `boolean`
- D) `x is string` нельзя использовать в `if`

<details><summary>Ответ</summary>

**A.** Первый — утверждение, второй — предикат.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `(e: { type: "click" }) => void` нельзя присвоить `(e: { type: string }) => void` при `strictFunctionTypes`?

- A) Из-за `this`
- B) Параметры сравниваются контравариантно
- C) Литералы запрещены
- D) Ошибка в `void`

<details><summary>Ответ</summary>

**B.** Узкий обработчик получит значение шире ожидаемого.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему методы интерфейса сравниваются бивариантно?

- A) Они всегда `any`
- B) Потому что они стираются
- C) `strictFunctionTypes` их не затрагивает — исторический компромисс
- D) Это ошибка компилятора

<details><summary>Ответ</summary>

**C.** Сохранена совместимость иерархий вроде `Array`.
→ [Экспертная теория](expert.ru.md)

</details>

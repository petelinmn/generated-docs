---
title: "Базовые типы: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Базовые типы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Тип | Значения | Замечания |
|---|---|---|
| `string` | текст | не `String` |
| `number` | числа с плавающей точкой, `NaN`, `Infinity` | целых и дробных типов нет |
| `bigint` | целые произвольной длины (`1n`) | нельзя смешивать с `number` без приведения |
| `boolean` | `true`, `false` | |
| `symbol`, `unique symbol` | символы | `unique symbol` — для `const` |
| `null`, `undefined` | отдельные типы | вне `strictNullChecks` входят во все типы |
| `void` | отсутствие результата функции | не равен `undefined` в присваиваниях колбэков |
| `object` | любое не-примитивное значение | не `Object`, не `{}` |
| `{}` | любое значение, кроме `null` и `undefined` | включает примитивы |
| `any` | всё | отключает проверку |
| `unknown` | всё | требует сужения |
| `never` | ничего | дно решётки типов |
| `T[]`, `Array<T>`, `readonly T[]` | массивы | |
| `[A, B]`, `[A, B?]`, `[...A[]]` | кортежи | именованные элементы |
| `"a"`, `1`, `true`, `` `x${string}` `` | литеральные типы | |
| `enum`, `const enum` | перечисления | `const enum` ограничен режимами сборки |

Параметры `tsconfig`, влияющие на базовые типы: `strict`, `strictNullChecks`, `noImplicitAny`, `useUnknownInCatchVariables`, `exactOptionalPropertyTypes`, `noUncheckedIndexedAccess`, `erasableSyntaxOnly`.

## Внутреннее устройство

Типы стираются при компиляции: в JavaScript остаются только значения. Отношение «подтип» (assignability) компилятор проверяет структурно: `never` — подтип всех типов, `unknown` — их общий надтип, `any` отключает проверку с обеих сторон. Тип `number` включает все числа, поэтому `1 | 2` — подтип `number`. Объекты `enum` и `namespace` — исключение: они порождают код времени выполнения, поэтому флаг `erasableSyntaxOnly` их запрещает (нужен для запуска `.ts` в Node.js без компиляции).

## Подвохи

- **Числовой enum принимает любое значение типа `number`** (см. пример в продвинутой теории): литерал `42` отвергается, но переменная `n: number` — нет.
- **`typeof null` — `"object"`:**

```ts
const a: object = { x: 1 };
const b: {} = 5;                    // {} means "any non-null value"
const c: Object = "text";           // Object is the wrapper type: avoid it
console.log(typeof a, typeof b, typeof c);
```

```text
object number string
```

Типы `{}` и `object` различаются: `{}` принимает примитивы, `object` — нет. Тип `Object` лучше не использовать.

- **Точность `number`:**

```ts
console.log(Number.MAX_SAFE_INTEGER + 2, 9007199254740991n + 2n);
console.log(0.1 + 0.2, typeof NaN, Number.isNaN(NaN));   // NaN === NaN is rejected by the compiler (TS2845)
```

```text
9007199254740992 9007199254740993n
0.30000000000000004 number true
```

- **Утверждения не проверяются:** `raw as { b: string }` в основах скомпилировалось, а `wrong.b` во время выполнения — `undefined`.
- **`as const` не замораживает объект**: он лишь меняет тип; `Object.freeze` — отдельная операция времени выполнения.
- **`readonly` — только проверка компиляции:** при приведении к обычному массиву защита исчезает.

## Компромиссы и альтернативы

- **`enum` или объединение литералов:** `enum` даёт объект и обратный поиск, объединение — отсутствие кода времени выполнения и лучшую совместимость с `erasableSyntaxOnly`.
- **`unknown` или `any`:** `unknown` безопасен, но требует кода сужения; `any` короче, но скрывает ошибки.
- **Кортеж или объект:** кортеж короче для пар, объект самодокументируется и расширяем.
- **`bigint` или `number`:** `bigint` — точные большие целые, но не работает с `Math` и JSON.

## Вопросы с собеседований

<details><summary>1. Чем `unknown` отличается от `any`?</summary>

`any` отключает проверку; `unknown` принимает любое значение, но использовать его можно только после сужения (`typeof`, `instanceof`).

→ [основы](basics.ru.md#any-unknown-и-never)

</details>

<details><summary>2. Когда используется `never`?</summary>

Для функций, которые не возвращаются (`throw`), для невозможных веток и исчерпывающих проверок: присваивание `never` ломается при появлении нового варианта.

→ [продвинутая теория](advanced.ru.md#исчерпывающая-проверка-через-never)

</details>

<details><summary>3. Чем `number[]` отличается от `Array<number>`?</summary>

Ничем: это два синтаксиса одного типа.

→ [основы](basics.ru.md#массивы-и-кортежи)

</details>

<details><summary>4. Что такое кортеж и чем он отличается от массива?</summary>

Массив фиксированной длины с типом для каждой позиции; обращение за пределы длины — ошибка компиляции.

→ [основы](basics.ru.md#массивы-и-кортежи)

</details>

<details><summary>5. Почему `let l = "up"` имеет тип `string`, а `const c = "up"` — `"up"`?</summary>

Для изменяемой переменной тип расширяется до `string`, для `const` сохраняется литерал.

→ [продвинутая теория](advanced.ru.md#расширение-литералов)

</details>

<details><summary>6. Чем `enum` отличается от объединения литералов?</summary>

`enum` создаёт объект времени выполнения (и обратный поиск для числовых); объединение стирается при компиляции.

→ [продвинутая теория](advanced.ru.md#enum-или-объединение-литералов)

</details>

<details><summary>7. Какая дыра есть у числовых `enum`?</summary>

Значение типа `number` присваивается числовому `enum` без проверки (литерал вне диапазона отвергается, а переменная `n: number` проходит).

→ [продвинутая теория](advanced.ru.md#enum-или-объединение-литералов)

</details>

<details><summary>8. Проверяет ли `as` значение во время выполнения?</summary>

Нет: это инструкция для компилятора. Неверное утверждение даст ошибку только при использовании.

→ [основы](basics.ru.md#объекты-и-утверждения-типов)

</details>

<details><summary>9. Чем `object` отличается от `{}` и `Object`?</summary>

`object` — любое не-примитивное значение; `{}` — любое, кроме `null`/`undefined` (включая примитивы); `Object` — тип обёртки, использовать не следует.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Что делает `as const`?</summary>

Делает литералы неизменяемыми и узкими: массив становится `readonly`-кортежем, свойства — `readonly` с литеральными типами. Объект при этом не замораживается.

→ [продвинутая теория](advanced.ru.md#расширение-литералов)

</details>

<details><summary>11. Почему `strictNullChecks` важен?</summary>

Без него `null` и `undefined` присваиваются любому типу, и ошибки обращения к `null` не ловятся; с ним нужно явное `T | null`.

→ [основы](basics.ru.md#примитивы-и-аннотации)

</details>

<details><summary>12. Зачем `erasableSyntaxOnly`?</summary>

Он запрещает синтаксис, который порождает код времени выполнения (`enum`, `namespace`, свойства-параметры), чтобы `.ts` можно было запускать в Node.js простым стиранием типов.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [02 · Типы и значения (JavaScript)](../../../javascript/modules/02-types-and-values/overview.ru.md)

## Источники

- [TypeScript: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript: TSConfig Reference — strict](https://www.typescriptlang.org/tsconfig/#strict)
- [TypeScript: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)

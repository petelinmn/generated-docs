---
title: "Функции: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Функции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `(a: T): R` | сигнатура функции | результат выводится, если не указан |
| `a?: T` | необязательный параметр | тип `T \| undefined`, после обязательных |
| `a = v` | значение по умолчанию | делает параметр необязательным |
| `...r: T[]` | остаточные параметры | допускаются и кортежи `...r: [A, B?]` |
| `this: T` | тип `this` | стирается при компиляции |
| `: void` | нет значимого результата | `() => void` принимает любой результат |
| `: never` | функция не возвращается | `throw`, бесконечный цикл |
| `x is T` | защитник типа | возвращает `boolean` |
| `asserts x is T` / `asserts x` | утверждение | бросает исключение, если неверно |
| перегрузки | несколько сигнатур | реализация не входит в публичный тип |
| `new (a: T): R` | сигнатура конструктора | для классов и фабрик |
| `typeof fn` | тип функции-значения | вместе с `Parameters`, `ReturnType` |
| `fn.prop = v` | свойства функции | допустимы для объявления и `const`-стрелки |

Параметры `tsconfig`: `noImplicitAny`, `strictFunctionTypes`, `noImplicitThis`, `strictBindCallApply`, `noImplicitReturns`, `noUnusedParameters`.

## Внутреннее устройство

Тип функции — объектный тип с сигнатурами вызова. Результат сравнивается ковариантно (можно вернуть больше), параметры — контравариантно при `strictFunctionTypes` (для свойств-функций) и бивариантно для методов и конструкторов. Контекстная типизация работает «сверху вниз»: ожидаемый тип передаёт типы параметров литералу функции. Для перегрузок компилятор перебирает сигнатуры по порядку и выбирает первую, которой подходят аргументы; реализация не участвует в выборе. Параметры и аннотации стираются, поэтому перегрузки, `this`-параметр и `asserts` не оставляют следов в JavaScript.

## Подвохи

- **Перегрузка и реализация:** реализация должна быть совместима с каждой перегрузкой, иначе ошибка:

```ts
function f(x: string): number;
function f(x: string | number): string {
  return String(x);
}
```

```text
snippet.ts(1,10): error TS2394: This overload signature is not compatible with its implementation signature.
```

- **Контравариантность параметров:**

```ts
type Handler = (e: { type: string }) => void;
const wider: Handler = (e: { type: string; extra?: number }) => console.log(e.type);   // ok: accepts more
const narrower: Handler = (e: { type: "click" }) => console.log(e.type);              // error under strictFunctionTypes
```

```text
snippet.ts(3,7): error TS2322: Type '(e: { type: "click"; }) => void' is not assignable to type 'Handler'.
  Types of parameters 'e' and 'e' are incompatible.
    Type '{ type: string; }' is not assignable to type '{ type: "click"; }'.
      Types of property 'type' are incompatible.
        Type 'string' is not assignable to type '"click"'.
```

- **Лишние свойства в результате допустимы:**

```ts
type Producer = () => { a: number };
const p: Producer = () => ({ a: 1, b: 2 });      // returning more is fine (covariant result)
console.log(p());
```

```text
{ a: 1, b: 2 }
```

- **Меньше параметров — можно, больше — нельзя:**

```ts
const nums = [1, 2, 3];
nums.forEach((n) => console.log(n));          // fewer parameters than the callback type: fine
const f: (a: number, b: number) => void = (a) => console.log(a);
f(1, 2);
const g: (a: number) => void = (a, b) => {};  // more parameters than allowed: error
```

```text
snippet.ts(5,7): error TS2322: Type '(a: any, b: any) => void' is not assignable to type '(a: number) => void'.
  Target signature provides too few arguments. Expected 2 or more, but got 1.
snippet.ts(5,33): error TS7006: Parameter 'a' implicitly has an 'any' type.
snippet.ts(5,36): error TS7006: Parameter 'b' implicitly has an 'any' type.
```

- **Свойства на функции** (`counter.calls`) — отдельная возможность TypeScript:

```ts
function counter() {
  counter.calls++;
  return counter.calls;
}
counter.calls = 0;                 // expando property on a function declaration
console.log(counter(), counter());
```

```text
1 2
```

- **`: void` не означает `undefined`:** результат callback-а с типом `void` присваивать нельзя.
- **Параметр по умолчанию перед обязательным** требует явной передачи `undefined`.

## Компромиссы и альтернативы

- **Перегрузки или объединение:** перегрузки дают точные результаты по форме вызова, но шумят в документации; объединения проще, но теряют связь «вход — выход» (его возвращает дженерик).
- **Стрелка или объявление:** объявление поднимается и допускает свойства; стрелка не имеет собственного `this`.
- **Объект параметров:** для более чем трёх аргументов лучше один объект с именованными полями.

## Вопросы с собеседований

<details><summary>1. Нужно ли аннотировать тип результата функции?</summary>

Обычно нет: он выводится из `return`. Для публичного API его указывают явно, чтобы изменение тела не меняло контракт.

→ [основы](basics.ru.md#вывод-типа-результата)

</details>

<details><summary>2. Что такое контекстная типизация?</summary>

Вывод типов параметров литерала функции из ожидаемого типа (например, колбэка `map`), поэтому параметры не аннотируют.

→ [основы](basics.ru.md#типы-функций)

</details>

<details><summary>3. Чем `void` отличается от `undefined`?</summary>

Функция `: void` не возвращает значения, но тип `() => void` принимает функции с любым результатом: возвращённое значение игнорируется.

→ [основы](basics.ru.md#void)

</details>

<details><summary>4. Как работают перегрузки?</summary>

Объявляют несколько сигнатур и одну реализацию; снаружи видны только сигнатуры, реализация не участвует в выборе, а компилятор берёт первую подходящую.

→ [продвинутая теория](advanced.ru.md#перегрузки)

</details>

<details><summary>5. Когда лучше дженерик, чем перегрузки?</summary>

Когда результат зависит от типа аргумента единообразно (`first<T>(items: T[]): T`); перегрузки нужны для разных форм вызова.

→ [продвинутая теория](advanced.ru.md#дженерики-в-функциях)

</details>

<details><summary>6. Что делает параметр `this` в сигнатуре?</summary>

Задаёт ожидаемый тип контекста вызова; существует только при проверке типов и стирается.

→ [продвинутая теория](advanced.ru.md#параметр-this)

</details>

<details><summary>7. Чем `x is T` отличается от `asserts x is T`?</summary>

Первый возвращает `boolean` и сужает тип в ветке; второй ничего не возвращает, бросает исключение при неверном условии и сужает тип после вызова.

→ [продвинутая теория](advanced.ru.md#защитники-типов-и-утверждения)

</details>

<details><summary>8. Почему параметры функций сравниваются контравариантно?</summary>

Функция, принимающая более общий тип, безопасно заменяет функцию с более узким параметром; обратная замена небезопасна и отвергается при `strictFunctionTypes`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>9. Почему методы сравниваются бивариантно?</summary>

Исторически, ради удобства типизации иерархий (массивов, DOM): `strictFunctionTypes` не действует на методы и конструкторы.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Что даёт `Parameters<typeof fn>`?</summary>

Кортеж типов параметров функции; вместе с `...args: A` позволяет оборачивать функции без потери типов.

→ [продвинутая теория](advanced.ru.md#служебные-типы-для-функций)

</details>

<details><summary>11. Допустимо ли передать колбэк с меньшим числом параметров?</summary>

Да: лишние аргументы игнорируются; обратное — ошибка.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>12. Для чего тип `never` в результате функции?</summary>

Для функций, которые не возвращаются (бросают исключение, бесконечный цикл); компилятор считает код после вызова недостижимым.

→ [продвинутая теория](advanced.ru.md#функции-возвращающие-never)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)
- [TypeScript Handbook: Type Compatibility — Comparing two functions](https://www.typescriptlang.org/docs/handbook/type-compatibility.html#comparing-two-functions)

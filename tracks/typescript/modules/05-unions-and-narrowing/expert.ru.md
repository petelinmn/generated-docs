---
title: "Объединения и сужение типов: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объединения и сужение типов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Способ сужения | Пример | Что сужается |
|---|---|---|
| `typeof` | `typeof x === "string"` | примитивы: `string`, `number`, `boolean`, `bigint`, `symbol`, `undefined`, `function`, `object` |
| truthiness | `if (x)` | отсекает `null`, `undefined`, `0`, `""`, `false`, `0n` |
| равенство | `x === y`, `x === null`, `x == null` | до общего типа / литерала |
| `instanceof` | `x instanceof Date` | классы и конструкторы |
| `in` | `"id" in x` | типы с указанным свойством |
| дискриминант | `x.kind === "a"` | размеченное объединение |
| предикат | `x is T` | по своей функции |
| утверждение | `asserts x is T` | после вызова |
| присваивание | `x = 5` | по присвоенному значению |
| `Array.isArray` | `Array.isArray(x)` | массивы |

| Оператор | Смысл | Замечания |
|---|---|---|
| `A \| B` | одно из | общие свойства доступны |
| `A & B` | оба сразу | конфликт примитивов даёт `never` |
| `Exclude<U, X>` | убрать из объединения | распределяется по членам |
| `Extract<U, X>` | оставить подходящие | распределяется по членам |
| `NonNullable<T>` | убрать `null` и `undefined` | |

## Внутреннее устройство

Сужение реализовано как анализ потока управления (control flow analysis): компилятор строит граф потока и в каждой точке хранит «суженный» тип переменной, пересекая и объединяя типы на ветвлениях. Присваивание, проверка, `return`, `throw` и вызовы функций с `asserts` меняют тип в последующих точках. Размеченные объединения сужаются по литеральному свойству; если свойство-дискриминант не литерал (например, `string`), сужения не будет. Объединения нормализуются: вложенные объединения «разворачиваются», дубликаты и подтипы (по определённым правилам) сокращаются, а `never` исчезает из объединения.

## Подвохи

- **`typeof` на свойстве не сужает родителя:**

```ts
type U = { kind: "a"; v: number } | { kind: "b"; v: string };
function f(u: U) {
  if (typeof u.v === "number") {
    const k: "a" = u.kind;            // error: u is still the whole union
    return k;
  }
  return "other";
}
```

```text
snippet.ts(4,11): error TS2322: Type '"a" | "b"' is not assignable to type '"a"'.
  Type '"b"' is not assignable to type '"a"'.
```

Без размеченного поля компилятор не связывает проверку свойства с типом всего объекта.

- **Truthiness отбрасывает `0`:**

```ts
function count(n: number | undefined) {
  if (n) return `has ${n}`;
  return "none";                      // 0 is falsy too
}
console.log(count(0), count(undefined), count(5));
```

```text
none none has 5
```

- **Литерал объекта может подойти нескольким вариантам:**

```ts
type A = { a: number };
type B = { b: number };
const both: A | B = { a: 1, b: 2 };   // an object literal can satisfy several members
console.log(both);
```

```text
{ a: 1, b: 2 }
```

- **Вызов объединения функций** требует аргумента, подходящего всем сигнатурам сразу (пересечение параметров):

```ts
type F = ((x: string) => void) | ((x: number) => void);
declare const f: F;
f("a");                              // the argument must fit both parameters: string & number
```

```text
snippet.ts(3,3): error TS2345: Argument of type '"a"' is not assignable to parameter of type 'never'.
```

- **Замыкания и `let`:** сужение не переносится в колбэки, если переменную можно переприсвоить позже.
- **Деструктурированный дискриминант** сужает остальные переменные (TS 4.6+):

```ts
type Msg = { kind: "text"; body: string } | { kind: "num"; body: number };
function f({ kind, body }: Msg) {
  if (kind === "text") {
    return body.toUpperCase();        // narrowing through destructured discriminants (TS 4.6+)
  }
  return body.toFixed(1);
}
console.log(f({ kind: "text", body: "hi" }), f({ kind: "num", body: 2 }));
```

```text
HI 2.0
```

- **Фирменные (branded) типы** — пересечение с «меткой»; значение остаётся совместимым с базовым типом:

```ts
type Mixed = string & { __brand: "id" };
const id = "abc" as Mixed;
const s: string = id;                // a branded string is still a string
console.log(s, typeof id);
```

```text
abc string
```

## Компромиссы и альтернативы

- **Размеченные объединения или классы с наследованием:** объединения проще сериализовать и сопоставлять, классы лучше для поведения.
- **`Result<T>` или исключения:** `Result` делает ошибки частью типа, исключения короче в «счастливом» пути.
- **Приведение `as` или сужение:** сужение проверяется во время выполнения, `as` — нет.
- **Типы-утилиты `Extract` и `Exclude`** сокращают код, но усложняют чтение сообщений об ошибках.

## Вопросы с собеседований

<details><summary>1. Что такое сужение типов?</summary>

Уточнение типа переменной внутри ветки кода по проверке (`typeof`, `instanceof`, `in`, `===`, truthiness, предикат); реализовано анализом потока управления.

→ [основы](basics.ru.md#сужение-через-typeof)

</details>

<details><summary>2. Что такое размеченное объединение?</summary>

Объединение объектных типов с общим литеральным полем (`kind`); проверка поля сужает тип до конкретного варианта.

→ [основы](basics.ru.md#размеченные-объединения)

</details>

<details><summary>3. Как гарантировать, что обработаны все варианты?</summary>

В `default` присвоить значение переменной типа `never` (или передать в `assertNever`): при новом варианте код перестанет компилироваться.

→ [продвинутая теория](advanced.ru.md#проверка-исчерпывающести)

</details>

<details><summary>4. Чем `x is T` отличается от обычной проверки?</summary>

Это предикат-типа: функция возвращает `boolean`, а компилятор сужает аргумент в вызывающем коде; ответственность за корректность лежит на авторе.

→ [продвинутая теория](advanced.ru.md#свои-предикаты)

</details>

<details><summary>5. Почему `if (n)` плох для числа?</summary>

Truthiness отбрасывает и `0`: для `number | undefined` корректнее `n !== undefined`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>6. Что делает `A & B` для двух примитивов, например `string & number`?</summary>

Даёт `never`: значений, подходящих обоим типам, нет.

→ [основы](basics.ru.md#пересечения)

</details>

<details><summary>7. Что можно делать со значением типа `string | number` без сужения?</summary>

Только то, что общее у обоих (`toString`, `valueOf`); специфичные методы недоступны.

→ [основы](basics.ru.md#объединения)

</details>

<details><summary>8. Почему `typeof u.v === "number"` не сужает `u`?</summary>

Компилятор связывает проверку только с самим свойством; чтобы сузить объект, нужно размеченное поле-дискриминант.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>9. Что такое распределение условных типов?</summary>

`T extends U ? X : Y` для объединения применяется к каждому члену отдельно; `ToArray<string | number>` даёт `string[] | number[]`.

→ [продвинутая теория](advanced.ru.md#распределение-условных-типов)

</details>

<details><summary>10. Что делают `Exclude` и `Extract`?</summary>

`Exclude<U, X>` убирает из объединения подходящие под `X`, `Extract<U, X>` оставляет только их.

→ [экспертная теория](expert.ru.md#справочник)

</details>

<details><summary>11. Как сузить `unknown`?</summary>

Цепочкой проверок: `typeof`, `Array.isArray`, `x !== null`, `"id" in x`.

→ [продвинутая теория](advanced.ru.md#сужение-unknown)

</details>

<details><summary>12. Для чего подходит `Result<T>`?</summary>

Для ожидаемых ошибок: два размеченных варианта (`ok: true`/`false`) заставляют вызывающего проверить результат.

→ [продвинутая теория](advanced.ru.md#результат-успех-или-ошибка)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript Handbook: Utility Types — Exclude, Extract](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript 4.6: Control-Flow Analysis for Destructured Discriminated Unions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-6.html#control-flow-analysis-for-destructured-discriminated-unions)

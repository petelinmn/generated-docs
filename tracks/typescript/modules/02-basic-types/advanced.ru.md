---
title: "Базовые типы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Базовые типы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Расширение литералов

Для `const` компилятор сохраняет литеральный тип, для `let` и свойств объекта — расширяет до `string`/`number`. Суффикс `as const` делает значение неизменяемым и литеральным:

```ts
const c = "up";                  // const: the literal type "up"
let l = "up";                    // let: widened to string
const obj = { dir: "up" };       // properties are mutable: string
const fixed = { dir: "up" } as const;   // readonly and literal

type T1 = typeof c;
type T2 = typeof l;
type T3 = typeof obj.dir;
type T4 = typeof fixed.dir;
const check: [T1, T2, T3, T4] = ["up", "any string", "any string", "up"];
console.log(check);
```

```text
[ 'up', 'any string', 'any string', 'up' ]
```

## Кортежи: необязательные, rest и именованные

```ts
type Range = [start: number, end?: number];
type Row = [label: string, ...values: number[]];

const a: Range = [1];
const b: Range = [1, 5];
const r: Row = ["sum", 1, 2, 3];
const [label, ...values] = r;
console.log(a.length, b.length, label, values);
```

```text
1 2 sum [ 1, 2, 3 ]
```

Имена элементов (`start:`, `label:`) служат только документацией и подсказками в редакторе.

## readonly и as const

```ts
const frozen = [1, 2, 3] as const;            // readonly [1, 2, 3]
type First = (typeof frozen)[0];              // 1
const f: First = 1;
console.log(frozen, f, frozen.length);
```

```text
[ 1, 2, 3 ] 1 3
```

`as const` превращает массив в `readonly`-кортеж с литеральными элементами.

## enum или объединение литералов

Числовой `enum` порождает объект времени выполнения:

```ts
enum Color { Red, Green = 5, Blue }
console.log(Color);
```

```text
{ '0': 'Red', '5': 'Green', '6': 'Blue', Red: 0, Green: 5, Blue: 6 }
```

Обратите внимание: числовой `enum` содержит и прямые, и обратные ключи. Альтернатива без кода времени выполнения — объект `as const` и объединение его значений:

```ts
const Level = { Low: "low", High: "high" } as const;
type Level = (typeof Level)[keyof typeof Level];     // "low" | "high"

function describe(l: Level) {
  return l === Level.High ? "careful" : "relax";
}
console.log(describe(Level.High), describe("low"));
```

```text
careful relax
```

Литерал вне диапазона перечисления отвергается:

```ts
enum Color { Red, Green }
const c: Color = 42;
```

```text
snippet.ts(2,7): error TS2322: Type '42' is not assignable to type 'Color'.
```

Но значение типа `number` присваивается числовому перечислению без проверки — это известная дыра в типизации:

```ts
enum Color { Red, Green }
const n: number = 42;
const c: Color = n;                // a plain number is still assignable to a numeric enum
console.log(c, Color[c]);
```

```text
42 undefined
```

Поэтому в новом коде чаще выбирают объединения литералов; `enum` остаётся там, где нужен объект времени выполнения.

## null и undefined

```ts
function len(s: string | null): number {
  return s?.length ?? 0;           // optional chaining and nullish coalescing
}
console.log(len("abc"), len(null));

let u: string | undefined;
console.log(u ?? "default", typeof null, typeof undefined);
```

```text
3 0
default object undefined
```

```ts
function len(s: string | null): number {
  return s.length;
}
```

```text
snippet.ts(2,10): error TS18047: 's' is possibly 'null'.
```

Операторы `?.` и `??` работают с типами: компилятор понимает, что после `?.` результат может быть `undefined`.

## Исчерпывающая проверка через never

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; side: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.r ** 2;
    case "square": return s.side ** 2;
    default: {
      const _never: never = s;      // a compile error appears if a new kind is added
      return _never;
    }
  }
}
console.log(area({ kind: "square", side: 3 }));
```

```text
9
```

Если в `Shape` добавить новый вариант, присваивание `never` перестанет компилироваться — компилятор сам покажет места, которые нужно обновить. Подробнее о размеченных объединениях — в модуле 05.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Literal types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#literal-types)
- [TypeScript Handbook: Tuple types](https://www.typescriptlang.org/docs/handbook/2/objects.html#tuple-types)
- [TypeScript Handbook: const assertions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-3-4.html#const-assertions)

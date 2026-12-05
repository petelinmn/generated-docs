---
title: "Объекты и интерфейсы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объекты и интерфейсы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Слияние деклараций и повторное объявление

```ts
interface Config { host: string }
interface Config { port: number }       // declarations of the same name are merged

const cfg: Config = { host: "localhost", port: 8080 };
console.log(cfg);
```

```text
{ host: 'localhost', port: 8080 }
```

Интерфейсы с одним именем сливаются, поэтому библиотеки позволяют расширять свои типы (см. модуль 15). Псевдонимы `type` слиянию не подлежат:

```ts
type Config = { host: string };
type Config = { port: number };
```

```text
snippet.ts(1,6): error TS2300: Duplicate identifier 'Config'.
snippet.ts(2,6): error TS2300: Duplicate identifier 'Config'.
```

## Совместимость: подтип и надтип

```ts
interface Wide { a: number; b: string }
interface Narrow { a: number }

declare const wide: Wide;
declare const narrow: Narrow;

const n: Narrow = wide;       // ok: a subtype is assignable to a supertype
const w: Wide = narrow;       // error: b is missing
```

```text
snippet.ts(8,7): error TS2741: Property 'b' is missing in type 'Narrow' but required in type 'Wide'.
```

Тип с большим числом свойств — подтип типа с меньшим числом: его можно передать туда, где ожидают меньший.

## readonly поверхностен

```ts
interface Box { readonly items: string[] }
const b: Box = { items: ["a"] };
b.items.push("b");                  // readonly is shallow: the array itself is mutable
console.log(b.items);
```

```text
[ 'a', 'b' ]
```

```ts
interface Box { readonly items: string[] }
const b: Box = { items: ["a"] };
b.items = [];
```

```text
snippet.ts(3,3): error TS2540: Cannot assign to 'items' because it is a read-only property.
```

`readonly` защищает присваивание свойства, но не содержимое массива или объекта, на которые оно указывает. Глубокую защиту даёт `ReadonlyArray`, `as const` или `Readonly` в служебных типах (модуль 09).

## Необязательное поле и `undefined`

```ts
interface Opts { retries?: number }
const o: Opts = {};
const withUndef: Opts = { retries: undefined };
console.log("retries" in o, "retries" in withUndef, Object.keys(withUndef));
```

```text
false true [ 'retries' ]
```

Необязательное поле допускает `undefined`, но по умолчанию не различает «поля нет» и «поле равно `undefined`». Различать заставляет опция `exactOptionalPropertyTypes`:

```ts
interface Opts { retries?: number }
const o: Opts = { retries: undefined };
```

```text
snippet.ts(2,7): error TS2375: Type '{ retries: undefined; }' is not assignable to type 'Opts' with 'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of the target's properties.
  Types of property 'retries' are incompatible.
    Type 'undefined' is not assignable to type 'number'.
```

## Индексные сигнатуры и noUncheckedIndexedAccess

```ts
interface Dict { [key: string]: number }
const d: Dict = { ann: 10 };
const n: number = d.missing;            // typed as number, but it is undefined at runtime
console.log(n);
```

```text
undefined
```

По умолчанию доступ по индексу типизируется как `number`, хотя во время выполнения значения может не быть. Опция `noUncheckedIndexedAccess` добавляет `undefined`:

```ts
interface Dict { [key: string]: number }
const d: Dict = { ann: 10 };
const n: number = d.missing;
```

```text
snippet.ts(3,7): error TS2322: Type 'number | undefined' is not assignable to type 'number'.
  Type 'undefined' is not assignable to type 'number'.
```

## keyof и обобщённый доступ

```ts
interface User { id: number; name: string }
type Key = keyof User;                       // "id" | "name"

function get<K extends keyof User>(u: User, k: K): User[K] {
  return u[k];
}
const u: User = { id: 1, name: "Ann" };
const name: string = get(u, "name");
console.log(name, get(u, "id"));
```

```text
Ann 1
```

## Сужение через in

```ts
interface Cat { meow(): void }
interface Dog { bark(): void }

function speak(pet: Cat | Dog) {
  if ("meow" in pet) pet.meow();       // the in operator narrows the union
  else pet.bark();
}
speak({ meow: () => console.log("meow") });
speak({ bark: () => console.log("woof") });
```

```text
meow
woof
```

## Классы и интерфейсы

```ts
interface Shape { area(): number }

class Square implements Shape {
  constructor(private side: number) {}
  area() { return this.side ** 2; }
}
console.log(new Square(3).area());
```

```text
9
```

`implements` лишь проверяет соответствие; наследования и кода он не добавляет.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)

## Источники

- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TypeScript: exactOptionalPropertyTypes](https://www.typescriptlang.org/tsconfig/#exactOptionalPropertyTypes)
- [TypeScript: noUncheckedIndexedAccess](https://www.typescriptlang.org/tsconfig/#noUncheckedIndexedAccess)

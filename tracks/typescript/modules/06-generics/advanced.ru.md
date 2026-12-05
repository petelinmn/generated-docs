---
title: "Дженерики: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Дженерики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Как выводятся параметры типов

```ts
function first<T>(xs: readonly T[]): T | undefined { return xs[0]; }
const a = first([1, 2, 3]);                  // number | undefined
const b = first(["a", 1]);                   // string | number | undefined
const c = first([]);                         // undefined (T is never)
console.log(a, b, c);
```

```text
1 a undefined
```

Пустой массив даёт `T = never` (и результат `undefined`); смешанный — объединение элементов. Если один параметр встречается в нескольких аргументах, подходящие кандидаты объединяются только когда это возможно; иначе `T` определяется по первому аргументу (для литерала `1` это тип `1`), и остальные аргументы проверяются против него:

```ts
function pick<T>(a: T, b: T): T { return a; }
const ok = pick("a", "b");                   // T = string
const lit = pick<"a" | "b">("a", "b");
console.log(ok, lit);
```

```text
a a
```

```ts
function pick<T>(a: T, b: T): T { return a; }
pick(1, "x");
```

```text
snippet.ts(2,9): error TS2345: Argument of type '"x"' is not assignable to parameter of type '1'.
```

Выбор кандидатов описан в [экспертной теории](expert.ru.md).

## const-параметры типов

```ts
function tuple<const T extends readonly unknown[]>(...xs: T): T { return xs; }
const t = tuple("a", 1);                     // readonly ["a", 1]
const check: readonly ["a", 1] = t;
console.log(t);

function plain<T extends readonly unknown[]>(...xs: T): T { return xs; }
const u = plain("a", 1);                     // [string, number]: widened elements
const wide: [string, number] = u;
console.log(u);
```

```text
[ 'a', 1 ]
[ 'a', 1 ]
```

Модификатор `const` у параметра типа (TS 5.0+) сохраняет литералы и делает кортеж `readonly`, как `as const` в вызове.

## Дженерики и колбэки

```ts
function apply<T>(x: T, f: (v: T) => void) { f(x); }
apply(5, (v) => v.toUpperCase());
```

```text
snippet.ts(2,19): error TS2339: Property 'toUpperCase' does not exist on type 'number'.
```

Тип параметра колбэка берётся из `T`, выведенного по первому аргументу.

```ts
async function fetchAll<T>(loaders: Array<() => Promise<T>>): Promise<T[]> {
  return Promise.all(loaders.map((l) => l()));
}
const r = await fetchAll([async () => 1, async () => 2]);
console.log(r);
```

```text
[ 1, 2 ]
```

## Конструкторы и фабрики

```ts
function make<T>(ctor: new () => T): T {
  return new ctor();
}
class Cat { name = "tom"; }
console.log(make(Cat).name);
```

```text
tom
```

## Дженерик-типы функций

```ts
type Mapper<T, U> = (x: T) => U;
const toLen: Mapper<string, number> = (s) => s.length;

type Identity = <T>(x: T) => T;
const id: Identity = (x) => x;
console.log(toLen("four"), id(1), id("a"));
```

```text
4 1 a
```

## Условные типы внутри дженериков

```ts
type ElementOf<T> = T extends readonly (infer E)[] ? E : never;
type A = ElementOf<string[]>;
type B = ElementOf<[number, boolean]>;
const a: A = "x";
const b: B = true;
console.log(a, b);
```

```text
x true
```

Подробно — в модуле 10.

## Вариантность: in и out

```ts
interface Producer<out T> { get(): T }
interface Consumer<in T> { set(v: T): void }

declare const pStr: Producer<string>;
declare const cStr: Consumer<string>;
const p: Producer<string | number> = pStr;     // ok: out (covariant)
const c: Consumer<"a"> = cStr;                 // ok: in (contravariant)
const bad: Consumer<string | number> = cStr;   // error
```

```text
snippet.ts(8,7): error TS2322: Type 'Consumer<string>' is not assignable to type 'Consumer<string | number>'.
  Type 'string | number' is not assignable to type 'string'.
    Type 'number' is not assignable to type 'string'.
```

`out T` — ковариантный параметр (производитель), `in T` — контравариантный (потребитель). Аннотации проверяются компилятором и ускоряют сравнение типов.

## Явные аргументы типов и пустые контейнеры

```ts
const empty = [];                         // evolving array type
empty.push(1);
const m = new Map();                      // Map<any, any>
const typed = new Map<string, number>();
typed.set("a", 1);
console.log(empty, m.size, typed);
```

```text
[ 1 ] 0 Map(1) { 'a' => 1 }
```

`new Map()` без аргументов — `Map<any, any>`: задавайте типы явно.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript Handbook: Generics — Generic Constraints](https://www.typescriptlang.org/docs/handbook/2/generics.html#generic-constraints)
- [TypeScript 5.0: const Type Parameters](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#const-type-parameters)
- [TypeScript 4.7: Variance Annotations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html#optional-variance-annotations-for-type-parameters)

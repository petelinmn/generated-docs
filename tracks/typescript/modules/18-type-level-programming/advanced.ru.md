---
title: "Программирование на уровне типов: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Программирование на уровне типов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Пути объекта: Paths и Get

`Paths<T>` собирает объединение всех путей вида `"db.host"`, а `Get<T, P>` вычисляет тип по пути. Функция `get` принимает только существующие пути и возвращает точный тип:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
type _1 = Expect<Equal<Paths<Cfg>, "db" | "db.host" | "db.port" | "name">>;
type _2 = Expect<Equal<Get<Cfg, "db.port">, number>>;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg: Cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _3 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

Опечатка в пути не компилируется, а подсказка перечисляет допустимые значения:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}
declare const cfg: Cfg;
get(cfg, "db.nope");
```

```text
snippet.ts(15,10): error TS2345: Argument of type '"db.nope"' is not assignable to parameter of type '"db" | "db.host" | "db.port" | "name"'.
```

## Builder с накоплением типа

Каждый вызов `set` возвращает builder с более точным типом: к накопленному типу добавляется пересечение с новым ключом, а `build()` сворачивает его в обычный объект:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
class Builder<T extends object = {}> {
  private constructor(private readonly v: T) {}
  static create(): Builder {
    return new Builder({});
  }
  set<K extends string, V>(k: K, value: V): Builder<T & { [P in K]: V }> {
    return new Builder({ ...this.v, [k]: value } as T & { [P in K]: V });
  }
  build(): { [K in keyof T]: T[K] } {
    return this.v;
  }
}

const r = Builder.create().set("host", "h").set("port", 80).build();
type _1 = Expect<Equal<typeof r, { host: string; port: number }>>;
console.log(r);
```

```text
{ host: 'h', port: 80 }
```

## Типизированные события

Условный тип в rest-параметре убирает аргумент для событий без данных и требует его для остальных:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Events = { open: { id: number }; close: undefined };

class Emitter<E extends Record<string, unknown>> {
  private h: { [K in keyof E]?: ((p: E[K]) => void)[] } = {};
  on<K extends keyof E>(k: K, f: (p: E[K]) => void): void {
    (this.h[k] ??= []).push(f);
  }
  emit<K extends keyof E>(k: K, ...p: E[K] extends undefined ? [] : [E[K]]): void {
    this.h[k]?.forEach((f) => f(p[0] as E[K]));
  }
}

const e = new Emitter<Events>();
e.on("open", (p) => console.log("open", p.id));
e.on("close", () => console.log("closed"));
e.emit("open", { id: 1 });
e.emit("close");
```

```text
open 1
closed
```

Нарушения ловятся при компиляции:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Events = { open: { id: number }; close: undefined };
declare class Emitter<E extends Record<string, unknown>> {
  emit<K extends keyof E>(k: K, ...p: E[K] extends undefined ? [] : [E[K]]): void;
}
declare const e: Emitter<Events>;
e.emit("open");
e.emit("close", 1);
```

```text
snippet.ts(8,3): error TS2554: Expected 2 arguments, but got 1.
snippet.ts(9,17): error TS2554: Expected 1 arguments, but got 2.
```

## Объединения и пересечения

`UnionToIntersection` превращает объединение в пересечение (приём с контравариантностью параметров функции), а `IsUnion` проверяет, составной ли тип:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type UnionToIntersection<U> =
  (U extends unknown ? (x: U) => void : never) extends (x: infer I) => void ? I : never;
type IsUnion<T, U = T> =
  [T] extends [never] ? false : T extends unknown ? ([U] extends [T] ? false : true) : never;

type _1 = Expect<Equal<UnionToIntersection<{ a: 1 } | { b: 2 }>, { a: 1 } & { b: 2 }>>;
type _2 = Expect<Equal<IsUnion<"a" | "b">, true>>;
type _3 = Expect<Equal<IsUnion<"a">, false>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Brand-типы для единиц измерения

Бренд на числовом типе не даёт передать секунды вместо метров. Уникальный символ (`unique symbol`) в ключе исключает случайные совпадения:

```ts
declare const brand: unique symbol;
type Brand<T, B extends string> = T & { readonly [brand]: B };

type Meters = Brand<number, "Meters">;
type Seconds = Brand<number, "Seconds">;
const m = (n: number) => n as Meters;
const s = (n: number) => n as Seconds;

function speed(d: Meters, t: Seconds): number {
  return d / t;
}
console.log(speed(m(100), s(10)));
speed(s(100), m(10));
```

```text
snippet.ts(13,7): error TS2345: Argument of type 'Seconds' is not assignable to parameter of type 'Meters'.
  Type 'Seconds' is not assignable to type '{ readonly [brand]: "Meters"; }'.
    Types of property '[brand]' are incompatible.
      Type '"Seconds"' is not assignable to type '"Meters"'.
```

Корректный вызов проходит:

```ts
declare const brand: unique symbol;
type Brand<T, B extends string> = T & { readonly [brand]: B };

type Meters = Brand<number, "Meters">;
type Seconds = Brand<number, "Seconds">;
const m = (n: number) => n as Meters;
const s = (n: number) => n as Seconds;

function speed(d: Meters, t: Seconds): number {
  return d / t;
}
console.log(speed(m(100), s(10)));
```

```text
10
```

## Пределы рекурсии

Хвостовая рекурсия условного типа поддерживает глубину порядка сотен шагов — `Count<900>` работает:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Count<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : Count<N, [...T, 0]>;

type Big = Count<900>["length"];             // a tail-recursive type: depth up to the limit
const x: Big = 900;
console.log(x);
```

```text
900
```

Для 1000 компилятор останавливается с ошибкой:

```ts
type Count<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : Count<N, [...T, 0]>;

type Big = Count<1000>["length"];
const x: Big = 1000;
```

```text
snippet.ts(4,12): error TS2589: Type instantiation is excessively deep and possibly infinite.
```

## Частые ошибки

- **Рекурсия без хвостовой формы** — упирается в предел глубины гораздо раньше.
- **Распределение условного типа по объединению** — оберните параметр в `[T]`, если нужен тип целиком (см. [модуль 10](../10-conditional-types/overview.ru.md)).
- **Тип `Paths` для объекта со вложенными массивами или рекурсивными типами** — может не завершиться.
- **Сложные типы ради мелкой выгоды** — читаемость ошибок страдает.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)
- [type-fest](../../libraries/type-fest/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types — Distributive](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
- [TypeScript 4.5: tail-recursion elimination on conditional types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html)
- [TypeScript 4.7: extends constraints on infer](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html)

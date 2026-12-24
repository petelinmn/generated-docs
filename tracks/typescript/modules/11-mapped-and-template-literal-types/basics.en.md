---
title: "Mapped and template literal types: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Mapped and template literal types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are verified by the `Equal`/`Expect` helper: on a mismatch the example does not compile.

## What this module is about

Often the structure of one type repeats the structure of another: settings and their handlers, form fields and their errors, object keys and method names. Writing such pairs by hand means sooner or later getting a discrepancy. Mapped types iterate over the keys of an object and build a new type and template literal types assemble string types from parts. The running example is a shop settings store with change handlers. It builds on the `keyof` constraints from [module 06](../06-generics/basics.en.md), the utility types `Partial`/`Record` which are themselves mapped ([module 09](../09-utility-types/basics.en.md)) and conditional types ([module 10](../10-conditional-types/basics.en.md)).

By the end of the module the reader can:

- get keys and value types through `keyof`, `T[K]` and `typeof`;
- build a union of values from an `as const` array;
- write mapped types with `readonly` and `?` modifiers and renaming keys through `as`;
- assemble string types with the templates `` `on${...}` `` and `Capitalize`;
- understand the border between types and values.

## keyof and indexed access

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string }

type K = keyof User;                       // "id" | "name"
type V = User[keyof User];                 // string | number
type N = User["name"];                     // string
type _1 = Expect<Equal<K, "id" | "name">>;
type _2 = Expect<Equal<V, string | number>>;
type _3 = Expect<Equal<N, string>>;

const user: User = { id: 1, name: "Ann" };
const k: K = "name";
console.log(user[k]);
```

```text
Ann
```

## typeof and as const

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
const config = { host: "localhost", port: 8080, tls: false };
type Config = typeof config;
type Keys = keyof typeof config;
type _1 = Expect<Equal<Config, { host: string; port: number; tls: boolean }>>;
type _2 = Expect<Equal<Keys, "host" | "port" | "tls">>;

const roles = ["admin", "user"] as const;
type Role = (typeof roles)[number];              // "admin" | "user"
type _3 = Expect<Equal<Role, "admin" | "user">>;
const r: Role = "admin";
console.log(r, config.port);
```

```text
admin 8080
```

`typeof` takes the type of a *value*, and `as const` turns an array into a `readonly` tuple of literals from which `(typeof roles)[number]` builds a union.

## Mapped types

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Flags<T> = { [K in keyof T]: boolean };
interface Features { dark: string; beta: number }

type F = Flags<Features>;                  // { dark: boolean; beta: boolean }
type _1 = Expect<Equal<F, { dark: boolean; beta: boolean }>>;
const f: F = { dark: true, beta: false };
console.log(f);

type Getters<T> = { [K in keyof T]: () => T[K] };
type G = Getters<Features>;
const g: G = { dark: () => "x", beta: () => 1 };
console.log(g.beta());
```

```text
{ dark: true, beta: false }
1
```

A mapped type walks over each key `K` of `keyof T` and builds a new property.

## Modifiers

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface U { id: number; name?: string; readonly tag: string }

type Mutable<T> = { -readonly [K in keyof T]: T[K] };
type Req<T> = { [K in keyof T]-?: T[K] };
type Opt<T> = { [K in keyof T]+?: T[K] };

type _1 = Expect<Equal<Mutable<U>, { id: number; name?: string; tag: string }>>;
type _2 = Expect<Equal<Req<U>, { id: number; name: string; readonly tag: string }>>;
type _3 = Expect<Equal<Opt<U>, { id?: number; name?: string; readonly tag?: string }>>;
console.log("ok");
```

```text
ok
```

The prefixes `+`/`-` add or remove modifiers; without a prefix `+` is implied.

## Template literal types

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Greeting = `Hello, ${string}!`;
const g1: Greeting = "Hello, Ann!";

type Color = "red" | "green";
type Size = "s" | "m";
type Variant = `${Color}-${Size}`;
type _1 = Expect<Equal<Variant, "red-s" | "red-m" | "green-s" | "green-m">>;

type Event = `on${Capitalize<"click" | "hover">}`;
type _2 = Expect<Equal<Event, "onClick" | "onHover">>;
const v: Variant = "green-m";
console.log(g1, v);
```

```text
Hello, Ann! green-m
```

```ts
type Greeting = `Hello, ${string}!`;
const bad: Greeting = "Hi, Ann!";
type Variant = `${"a" | "b"}-${1 | 2}`;
const v: Variant = "a-3";
```

```text
snippet.ts(2,7): error TS2322: Type '"Hi, Ann!"' is not assignable to type '`Hello, ${string}!`'.
snippet.ts(4,7): error TS2322: Type '"a-3"' is not assignable to type '"a-1" | "a-2" | "b-1" | "b-2"'.
```

## Indexed access over tuples and arrays

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Roles = ["admin", "user", "guest"];
type R = Roles[number];                              // an element of any index
type First = Roles[0];
type Len = Roles["length"];
type _1 = Expect<Equal<R, "admin" | "user" | "guest">>;
type _2 = Expect<Equal<First, "admin">>;
type _3 = Expect<Equal<Len, 3>>;

interface Api { users: { id: number }[]; version: string }
type Item = Api["users"][number];
type _4 = Expect<Equal<Item, { id: number }>>;
console.log("ok");
```

```text
ok
```

## An analogy: a stencil stamp

A mapped type is a stencil: it takes each line of the source form (a key) and puts a new line in its place by a rule — "make it optional", "replace the value with a function" or "rename to onNameChange". A template literal type is a set of letter stamps: from the parts `on`, a field name and `Change` a word is assembled. But the stencil works only on paper (at compilation): in the finished program only ordinary JavaScript remains of it.

```mermaid
flowchart LR
    S["Settings: theme, pageSize, beta"] --> K["keyof Settings"]
    K --> M["mapped: for each K"]
    M --> N["rename: on + Capitalize K + Change"]
    N --> L["Listeners: onThemeChange?, onPageSizeChange?, onBetaChange?"]
```

## A scenario: settings and their change handlers

The `THEMES` array with `as const` is the single source of allowed themes: `Theme` is derived from it. The type `Listeners<T>` builds optional handlers with names like `onThemeChange` from the setting keys. The class `Store` reads and changes values and `Patch<T>` describes a partial update. The file `settings.ts` passes `tsc --strict` and runs directly:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

const THEMES = ["dark", "light"] as const;
type Theme = (typeof THEMES)[number];

interface Settings {
  theme: Theme;
  pageSize: number;
  beta: boolean;
}

// one handler per setting, names derived from the keys
type Listeners<T> = {
  [K in keyof T & string as `on${Capitalize<K>}Change`]?: (value: T[K], old: T[K]) => void;
};

type SettingsListeners = Listeners<Settings>;
type _1 = Expect<Equal<keyof SettingsListeners, "onThemeChange" | "onPageSizeChange" | "onBetaChange">>;

// all settings optional and writable: a patch
type Patch<T> = { -readonly [K in keyof T]?: T[K] };
type Flags<T> = { [K in keyof T]: boolean };
type _2 = Expect<Equal<Flags<Settings>, { theme: boolean; pageSize: boolean; beta: boolean }>>;

class Store {
  private values: Settings = { theme: "dark", pageSize: 20, beta: false };
  private listeners: SettingsListeners;

  constructor(listeners: SettingsListeners) {
    this.listeners = listeners;
  }

  get<K extends keyof Settings>(key: K): Settings[K] {
    return this.values[key];
  }

  set<K extends keyof Settings>(key: K, value: Settings[K]): void {
    const old = this.values[key];
    this.values[key] = value;
    const name = `on${key[0]!.toUpperCase()}${key.slice(1)}Change` as keyof SettingsListeners;
    const listener = this.listeners[name] as ((v: Settings[K], o: Settings[K]) => void) | undefined;
    listener?.(value, old);
  }

  patch(changes: Patch<Settings>): void {
    for (const key of Object.keys(changes) as (keyof Settings)[]) {
      this.set(key, changes[key] as never);
    }
  }
}

const log: string[] = [];
const store = new Store({
  onThemeChange: (value, old) => log.push(`theme ${old} -> ${value}`),
  onPageSizeChange: (value) => log.push(`pageSize = ${value}`),
});

store.set("theme", "light");
store.patch({ pageSize: 50, beta: true });
console.log(log);
console.log(store.get("theme"), store.get("pageSize"), store.get("beta"));
console.log(THEMES);

type Route = `/${"orders" | "products"}/${number}`;
const ok: Route = "/orders/42";
console.log(ok);
```

```text
[ 'theme dark -> light', 'pageSize = 50' ]
light 50 true
[ 'dark', 'light' ]
/orders/42
```

### Walkthrough

- `(typeof THEMES)[number]` takes the type of the value `THEMES` (the tuple `readonly ["dark", "light"]`) and indexes it by any number: the union `"dark" | "light"` results. Without `as const` the array would have the type `string[]` and `Theme` would be just `string`. Adding a theme to the array automatically widens `Theme`.
- In `Listeners<T>` the construct `[K in keyof T & string as ...]` iterates over keys and the `as` part renames each: `theme` → `onThemeChange`. The check `Expect<Equal<keyof SettingsListeners, ...>>` fixes the result at compile time. The `?` sign makes the handlers optional so `Store` in the scenario received handlers for only two of three settings.
- The method `set<K extends keyof Settings>(key: K, value: Settings[K])` links a key and a value ([module 06](../06-generics/basics.en.md)): `set("theme", "blue")` is the error `Argument of type '"blue"' is not assignable to parameter of type '"dark" | "light"'` and `set("color", ...)` is an unknown key error. Handlers are called with the old and the new value so the log contains `theme dark -> light` and `pageSize = 50`; there is no handler for `beta` and the call `listener?.()` does nothing.
- Types exist only at compilation so the handler name in `set` has to be assembled again as a string (`on${...}Change`) and cast through `as keyof SettingsListeners`; in `patch` the value has to be cast through `as never`. This is the border between types and values: the compiler cannot prove that a string assembled at run time matches the type. Such casts should be few and located inside one class with a safe interface outside.
- `Route` is the template literal type `` `/${"orders" | "products"}/${number}` ``: the value `"/orders/42"` fits while `"/orders/abc"` and `"/users/1"` do not. Only the shape of the string is checked; the `number` value inside the string is parsed by the compiler as a number.

## When to use what

| Task | Construct |
|---|---|
| the keys of a type | `keyof T` |
| the type of a field | `T["name"]`, `T[K]` |
| the type of a value | `typeof value` |
| array values as a union | `(typeof arr)[number]` with `as const` |
| transform all fields | `{ [K in keyof T]: ... }` |
| remove/add a modifier | `-readonly`, `-?`, `+?` |
| rename keys | `[K in keyof T as Name<K>]` |
| assemble a string type | `` `${A}-${B}` ``, `Capitalize<S>` |

Comparison: in other languages something comparable is obtained by code generation (C# source generators, Java annotations) or by reflection at run time; in TypeScript all of this is solved at the type level without run-time code but also without guarantees: types do not check values coming from outside ([module 13](../13-errors-and-validation/basics.en.md)). For simple transformations utility types are enough ([module 09](../09-utility-types/basics.en.md)); a custom mapped type is needed when there is no ready-made one.

## Try it yourself

1. Assign `"/orders/abc"` and `"/users/1"` to a value of type `Route`. What does `tsc` say?
2. Remove `as const` from the roles array `["admin", "user"]` and assign `"whatever"` to a value of `(typeof roles)[number]`.
3. Call `store.set("theme", "blue")` and `store.set("color", "dark")`. What errors result?

<details>
<summary>Answers</summary>

1. Both assignments give `error TS2322: Type '"/orders/abc"' is not assignable to type '`/orders/${number}` | `/products/${number}`'` (and similarly for `"/users/1"`): the template checks both the prefix and that the tail is a number.
2. There is no error: without `as const` the array type is `string[]` and `(typeof roles)[number]` is `string`. With `as const` assigning `"whatever"` is rejected: `Type '"whatever"' is not assignable to type '"admin" | "user"'`.
3. `error TS2345: Argument of type '"blue"' is not assignable to parameter of type '"dark" | "light"'` for the first and `Argument of type '"color"' is not assignable to parameter of type '"theme"'` for the second (in the check fragment the interface has one field).

</details>

## Summary

- `keyof`, `T[K]` and `typeof` give keys and value types; `as const` turns an array into a tuple of literals.
- A mapped type `{ [K in keyof T]: ... }` iterates over keys; the modifiers `+`/`-` add and remove `readonly` and `?`.
- The `as` clause renames keys, template types assemble strings from parts.
- Types are erased: names assembled at run time have to be cast to types with `as` and there should be few such places.
- Types do not check data from outside.

**Next:** in the scenario the setting values were already in memory while code that waits for a network or file response returns a `Promise`: how to type asynchronous code is in the module [Async types](../12-async-types/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)

## Sources

- [TypeScript Handbook: Mapped Types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Indexed Access Types](https://www.typescriptlang.org/docs/handbook/2/indexed-access-types.html)
- [TypeScript Handbook: Typeof Type Operator](https://www.typescriptlang.org/docs/handbook/2/typeof-types.html)

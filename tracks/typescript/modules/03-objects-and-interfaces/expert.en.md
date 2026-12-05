---
title: "Objects and interfaces: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Objects and interfaces: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `interface I { a: T }` | an object shape | merges on redeclaration |
| `type A = { a: T }` | an alias | does not merge, can name any type |
| `a?: T` | an optional property | type `T \| undefined` |
| `readonly a: T` | forbids assignment | type only, shallow |
| `[k: string]: T` | an index signature | all properties must be compatible with `T` |
| `[k: number]: T` | a numeric index | for array-likes |
| `(x: A): B` | a call signature | a function object with properties |
| `new (x: A): B` | a construct signature | |
| `m(): void` / `m: () => void` | a method / a function property | methods are compared bivariantly |
| `extends` | extends an interface | a type conflict is an error |
| `&` | intersection | a conflict gives `never` for the property |
| `keyof T` | property names | a union of literals |
| `T[K]` | a property type | indexed access |
| `implements` | a class check | adds no code |

`tsconfig` options: `exactOptionalPropertyTypes`, `noUncheckedIndexedAccess`, `noPropertyAccessFromIndexSignature` (requires `d["x"]` for index properties).

## Internals

Compatibility is determined structurally: the compiler compares property sets recursively and caches the results of comparing type pairs. Excess property checking is a separate rule applied to "fresh" object literals (the literal's type is marked "fresh" until its first assignment). Interfaces are stored as named types and are compared by reference faster than intersections; so for large shapes `interface ... extends` is usually cheaper than `&`. All object types are erased at compile time: only the value remains at runtime.

## Gotchas

- **A conflict in an intersection:**

```ts
type A = { a: string } & { a: number };
declare const x: A;
const t: A["a"] = x.a;      // the property type is never
type IsNever = [A["a"]] extends [never] ? "never" : "not never";
const check: IsNever = "never";
console.log(check);
```

The property `a` becomes `never`, and a variable of such a type cannot be created.

- **Methods are bivariant:** a method parameter is compared in both directions while a function-property parameter is compared only contravariantly (under `strictFunctionTypes`):

```ts
interface Animal { name: string }
interface Dog extends Animal { bark(): void }

interface WithMethod { handle(a: Animal): void }
interface WithProp { handle: (a: Animal) => void }

const narrow = (d: Dog) => d.bark();
const m: WithMethod = { handle: narrow };      // accepted: methods are bivariant
const p: WithProp = { handle: narrow };        // rejected under strictFunctionTypes
```

```text
snippet.ts(9,23): error TS2322: Type '(d: Dog) => void' is not assignable to type '(a: Animal) => void'.
  Types of parameters 'd' and 'a' are incompatible.
    Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```
- **An index signature forces all properties to be compatible:**

```ts
interface Bad {
  [key: string]: number;
  name: string;
}
```

```text
snippet.ts(3,3): error TS2411: Property 'name' of type 'string' is not assignable to 'string' index type 'number'.
```

- **`readonly` does not prevent obtaining a mutable reference:** `const copy: { items: string[] } = b;` compiles because `readonly` does not affect compatibility.
- **The types `Object` and `{}`:** accept almost everything, including primitives.
- **A class with a `private` field is structurally not matched with a plain object**, even if the shape is the same.

## Trade-offs and alternatives

- **`interface` or `type`:** for public contracts and extensible types — `interface`; for unions and computation over types — `type`.
- **Classes or objects:** functions and plain objects often replace classes; structural typing does not need hierarchies.
- **A dictionary or `Map`:** `Map` is safe for arbitrary keys and does not suffer from prototype keys (`__proto__`).

## Interview questions

<details><summary>1. How does `interface` differ from `type`?</summary>

For objects almost not at all; `interface` merges on redeclaration and extends with `extends`, `type` can name any type (a union, a tuple) and does not merge.

→ [basics](basics.en.md#type-aliases)

</details>

<details><summary>2. What is structural typing?</summary>

Compatibility is determined by shape (a set of properties), not by the name or origin of the type: a class, a literal and a function result are interchangeable when the shape matches.

→ [basics](basics.en.md#structural-typing)

</details>

<details><summary>3. What is excess property checking?</summary>

An object literal assigned directly to a type cannot have extra properties; for a variable holding the same value there is no check.

→ [basics](basics.en.md#excess-property-checking)

</details>

<details><summary>4. Does `readonly` protect from modification?</summary>

Only at the type level and shallowly: array contents stay mutable and a cast to a mutable type compiles.

→ [advanced theory](advanced.en.md#readonly-is-shallow)

</details>

<details><summary>5. What does `exactOptionalPropertyTypes` do?</summary>

It distinguishes an absent property from the value `undefined`: `{ retries: undefined }` stops fitting `retries?: number`.

→ [advanced theory](advanced.en.md#an-optional-property-and-undefined)

</details>

<details><summary>6. Why `noUncheckedIndexedAccess`?</summary>

It adds `undefined` to the result of index and dictionary-key access because the value may be absent.

→ [advanced theory](advanced.en.md#index-signatures-and-nouncheckedindexedaccess)

</details>

<details><summary>7. How does declaration merging work?</summary>

Several `interface`s with one name are combined into one; this is how library types and globals are extended. For `type` it is an error.

→ [advanced theory](advanced.en.md#declaration-merging-and-redeclaration)

</details>

<details><summary>8. What results from intersecting `{ a: string } & { a: number }`?</summary>

The type of property `a` is `never`; values of such a type cannot be created.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. What does `keyof T` describe?</summary>

A union of `T`'s property names as literal types; together with `T[K]` it allows type-safe reading of properties by key.

→ [advanced theory](advanced.en.md#keyof-and-generic-access)

</details>

<details><summary>10. Why does an index signature restrict other properties?</summary>

All properties must be compatible with the index value type: `[k: string]: number` does not allow `name: string`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. What does `implements` do?</summary>

It checks that a class conforms to an interface; it adds neither code nor inheritance.

→ [advanced theory](advanced.en.md#classes-and-interfaces)

</details>

<details><summary>12. What is faster for the compiler: `interface extends` or `&`?</summary>

Usually `interface extends`: interfaces are named types, cached and compared by reference.

→ [expert theory](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Wiki: Performance — Preferring Interfaces Over Intersections](https://github.com/microsoft/TypeScript/wiki/Performance#preferring-interfaces-over-intersections)
- [TypeScript: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)

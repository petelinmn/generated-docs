---
title: "Mapped and template literal types: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Mapped and template literal types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Example | Notes |
|---|---|---|
| `keyof T` | `keyof { a: 1 }` → `"a"` | for a `string` index signature `string \| number` |
| `typeof x` | `typeof config` | value → type |
| `T[K]` | `User["name"]` | indexed access |
| `T[number]` | `Roles[number]` | an array/tuple element |
| `{ [K in U]: X }` | a mapped type | `U` is any union of keys |
| `-?`, `+?`, `-readonly`, `+readonly` | modifiers | |
| `as` | `[K in keyof T as \`get${K}\`]` | renaming/filtering |
| `` `${A}${B}` `` | a template type | the product of unions |
| `` `${number}` ``, `` `${string}` `` | string classes | `bigint`, `boolean` are also allowed |
| `infer` in a template | `` S extends `${infer H}.${infer T}` `` | parsing strings |
| `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` | case | intrinsic |
| `satisfies` | a check without widening | see module 17 |

## Internals

A mapped type is evaluated lazily: when a parameter is substituted the compiler expands `keyof T` into a union of keys and creates a property for each. For "homomorphic" mappings (over `keyof T` with `T` a type parameter) the compiler copies property modifiers and extends the mapping to the elements of arrays and tuples. Template literal types expand into a union of strings (a Cartesian product); exceeding the limit of members produces an error. Template matching in conditional types goes left to right: each `infer` between literal delimiters captures a substring greedily or lazily by the template matching rules.

## Gotchas

- **Union explosion:** the product of two unions of 1000 members each gives 1,000,000 — an error.
- **Symbol and number keys:** `keyof` includes `symbol`, and `keyof` for a `string` index signature is `string | number`.
- **`as` with `string & K`:** without `string &` there is an error for `Capitalize<K>` because `K` may be a `symbol`.
- **A mapping over a union of literals does not keep modifiers** (non-homomorphic):

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Copy<T> = { [K in keyof T]: T[K] };
type A = Copy<string[]>;                         // a homomorphic mapping over an array stays an array
type B = Copy<[number, string]>;                 // and a tuple stays a tuple
type _1 = Expect<Equal<A, string[]>>;
type _2 = Expect<Equal<B, [number, string]>>;

type KeyMap = { [K in "a" | "b"]: number };      // not homomorphic: a union of literals
type _3 = Expect<Equal<KeyMap, { a: number; b: number }>>;
console.log("ok");
```

```text
ok
```

- **`Object.keys`/`entries` return `string`**, not `keyof T`: the key type has to be set by hand.
- **Recursive mapped types** (`DeepPartial`) are costly and limited in depth.

## Trade-offs and alternatives

- **Mapped types or listing properties by hand:** automatic types do not diverge from the source but are less readable.
- **Template types or enumerations:** for a small set it is simpler to write a union of literals explicitly.
- **Libraries:** type-fest contains proven implementations.

## Interview questions

<details><summary>1. What does `keyof T` return?</summary>

A union of the names of `T`'s properties as literal types (for a `string` index signature — `string | number`).

→ [basics](basics.en.md#keyof-and-indexed-access)

</details>

<details><summary>2. How does `typeof` in types differ from `typeof` in expressions?</summary>

In a type position `typeof x` takes the static type of `x`; in an expression it returns a runtime string.

→ [basics](basics.en.md#typeof-and-as-const)

</details>

<details><summary>3. What is a mapped type?</summary>

A type of the form `{ [K in keyof T]: X }` that walks the keys and builds new properties.

→ [basics](basics.en.md#mapped-types)

</details>

<details><summary>4. How do you remove `readonly` and `?` from a type?</summary>

With the modifiers `-readonly` and `-?` in a mapping.

→ [basics](basics.en.md#modifiers)

</details>

<details><summary>5. What does `as` do in a mapped type?</summary>

It renames the key (for example `` `get${Capitalize<K>}` ``) or excludes it if the result is `never`.

→ [advanced theory](advanced.en.md#renaming-and-filtering-keys-with-as)

</details>

<details><summary>6. What is a template literal type?</summary>

A string type with substitutions: `` `${A}-${B}` ``; for unions it gives the product.

→ [basics](basics.en.md#template-literal-types)

</details>

<details><summary>7. How to type route parameters from a path string?</summary>

With a recursive conditional type with `infer` in a template that collects names after `:`; the handler gets `Record<Names, string>`.

→ [advanced theory](advanced.en.md#route-types)

</details>

<details><summary>8. What is a homomorphic mapping?</summary>

A mapping over `keyof T`: it keeps property modifiers and works with arrays and tuples.

→ [advanced theory](advanced.en.md#homomorphic-mappings)

</details>

<details><summary>9. Why `string & K` in `Capitalize<string & K>`?</summary>

`K` from `keyof T` may be a `symbol` or `number`; the intersection keeps only string keys.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What is the danger of template types with unions?</summary>

The Cartesian product grows fast; with too many members an error occurs and compilation slows.

→ [advanced theory](advanced.en.md#union-explosion-and-symbols)

</details>

<details><summary>11. How to get the element type of a constant array?</summary>

`as const` and `(typeof arr)[number]`.

→ [basics](basics.en.md#typeof-and-as-const)

</details>

<details><summary>12. Why does `Object.keys(obj)` return `string[]` and not `(keyof T)[]`?</summary>

An object may have extra properties at runtime; a safe key type is given by a manual cast.

→ [expert theory](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

## Sources

- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
- [TypeScript Handbook: Mapped Types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)

---
title: "Mapped and template literal types"
lang: en
track: typescript
kind: module
doc: overview
slug: 11-mapped-and-template-literal-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Mapped and template literal types

🌐 [Русский](overview.ru.md) · **English**

> TypeScript mapped and template literal types: `keyof`, `typeof`, indexed access, `{ [K in keyof T]: ... }` and string types with templates.

## In short

These are tools that build new types from existing ones. `keyof T` gives property names, `typeof x` the type of a value, `T[K]` the type of a property. A **mapped type** walks over keys and creates a new object: `{ [K in keyof T]: boolean }`; the modifiers `?`, `readonly` can be added and removed (`-?`, `-readonly`), and `as` renames or filters keys. **Template literal types** build and parse strings at the type level: `` `on${Capitalize<E>}` ``. Utility types ([module 09](../09-utility-types/overview.en.md)) are ready-made mapped types. The previous module is [10 · Conditional types and `infer`](../10-conditional-types/overview.en.md).

## Key ideas

- `keyof T` is a union of keys, `T[K]` is indexed access, `typeof x` is the type of a value.
- `{ [K in keyof T]: X }` is a homomorphic mapping: it keeps `?` and `readonly` and works with arrays and tuples.
- Modifiers: `+?`, `-?`, `+readonly`, `-readonly`.
- `as` in a mapping renames a key or excludes it (via `never`).
- Template types `` `${A}-${B}` `` give the Cartesian product of unions.
- `infer` inside templates parses strings.
- The built-in `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` change case.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| Transform all fields of a type | a mapped type |
| Rename or filter keys | `as` in a mapping |
| Type event names, routes | template literal types |
| A type from a constant value | `typeof` and `as const` |
| Parsing a string at the type level | `infer` in a template |

- ❌ Do not create template types with a huge Cartesian product: the union grows quickly.
- ❌ Do not replace simple interfaces with complex mappings: they worsen error messages.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `keyof`, `typeof`, indexed access, mapped types, modifiers, template types |
| [2. Advanced theory](advanced.en.md) | `as` remapping, parsing strings, route types, homomorphic mappings, union explosion |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 11-mapped-and-template-literal-types level 5` |
| 6. Tests | not created yet — `/learn typescript 11-mapped-and-template-literal-types level 6` |

## Related materials

- [09 · Utility types](../09-utility-types/overview.en.md)
- [10 · Conditional types and `infer`](../10-conditional-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [type-fest (library)](../../libraries/type-fest/overview.en.md) — ready-made utility types
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

---
title: "Utility types"
lang: en
track: typescript
kind: module
doc: overview
slug: 09-utility-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Utility types

🌐 [Русский](overview.ru.md) · **English**

> TypeScript utility types: the built-in generic types `Partial`, `Pick`, `Omit`, `Record`, `ReturnType`, `Awaited` and others that transform existing types.

## In short

Utility types are ready-made generics of the TypeScript standard library that build a new type from an existing one: make fields optional, choose a subset of keys, compute a function's result type. They avoid duplication: instead of separate `UserPatch` and `UserPublic` you write `Partial<User>` and `Omit<User, "password">`. Inside they are mapped and conditional types (modules 10 and 11). The previous module is [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md).

## Key ideas

- `Partial<T>`, `Required<T>`, `Readonly<T>` change the modifiers of all properties (shallowly).
- `Pick<T, K>` and `Omit<T, K>` select and exclude properties; `Omit` does not check keys.
- `Record<K, V>` builds an object with a given set of keys.
- `Exclude`, `Extract`, `NonNullable` filter unions.
- `ReturnType`, `Parameters`, `ConstructorParameters`, `InstanceType` compute types from functions and classes.
- `Awaited<T>` unwraps `Promise`; `NoInfer<T>` forbids inference from a position.
- `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` transform string literals.

## Minimal example

```ts
interface User { id: number; name: string; email?: string }

type Patch = Partial<User>;           // every property optional
function update(u: User, patch: Patch): User {
  return { ...u, ...patch };
}
console.log(update({ id: 1, name: "Ann" }, { name: "Anna" }));

type Full = Required<User>;           // every property required (also removes ?)
const f: Full = { id: 1, name: "A", email: "a@x" };
const ro: Readonly<User> = { id: 1, name: "A" };
console.log(f, ro);
```

```text
{ id: 1, name: 'Anna' }
{ id: 1, name: 'A', email: 'a@x' } { id: 1, name: 'A' }
```

## When to use and when not

| Task | Choice |
|---|---|
| A partial update of an object | `Partial<T>` |
| The public part of a model | `Omit<T, "secret">` or `Pick<T, K>` |
| A dictionary by known keys | `Record<K, V>` |
| The result type of a function | `ReturnType<typeof f>` |
| Immutable configuration | `Readonly<T>` / `as const` |

- ❌ Do not rely on `Omit` to check keys: a typo gives no error.
- ❌ Do not consider `Readonly` deep: nested objects stay mutable.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `Partial`, `Pick`, `Omit`, `Record`, `Exclude`, `ReturnType`, `Awaited` |
| [2. Advanced theory](advanced.en.md) | combinations, deep versions, `NoInfer`, `Omit` and unions, homomorphic mappings |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 09-utility-types level 5` |
| 6. Tests | not created yet — `/learn typescript 09-utility-types level 6` |

## Related materials

- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [type-fest (library)](../../libraries/type-fest/overview.en.md) — ready-made utility types

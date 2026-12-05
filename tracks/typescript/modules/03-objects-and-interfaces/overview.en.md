---
title: "Objects and interfaces"
lang: en
track: typescript
kind: module
doc: overview
slug: 03-objects-and-interfaces
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Objects and interfaces

🌐 [Русский](overview.ru.md) · **English**

> TypeScript object types: `interface` and `type`, optional and `readonly` properties, structural typing, index signatures and declaration merging.

## In short

Most data in a program is objects, and TypeScript describes them by shape: a set of properties and their types. There are two tools for this: `interface` and `type`. The main property of the type system is **structural typing**: a value fits a type if it has the needed properties, however it was created. So a class, a literal and a function result are interchangeable while the shape matches. The previous module is [02 · Basic types](../02-basic-types/overview.en.md); JS objects are in [05 · Objects and prototypes](../../../javascript/modules/05-objects-and-prototypes/overview.en.md).

## Key ideas

- `interface` and `type` describe the shape of an object; for objects they are almost interchangeable.
- `?` makes a property optional, `readonly` forbids assignment (at the type level only, shallow).
- Typing is structural: the shape matters, not the name of the type.
- Extra properties are forbidden only in a "fresh" object literal (excess property check).
- An index signature `[key: string]: T` describes dictionaries; `Record<K, V>` is its short form.
- `interface` is extended with `extends` and merges on redeclaration; `type` — with `&`.
- Call and construct signatures describe functions and classes.
- The type `keyof T` is a union of property names.

## Minimal example

```ts
interface User {
  id: number;
  name: string;
  email?: string;            // optional
  readonly createdAt: Date;  // cannot be reassigned
}

const u: User = { id: 1, name: "Ann", createdAt: new Date(0) };
u.name = "Anna";
console.log(u.name, u.email ?? "no email", u.createdAt.getTime());
```

```text
Anna no email 0
```

## When to use and when not

| Task | Choice |
|---|---|
| Describing an object shape, a public contract | `interface` |
| A union, a tuple, a primitive alias | `type` |
| A dictionary with arbitrary keys | an index signature or `Record` |
| Extending a library's type | `interface` (declaration merging) |
| Combining several shapes | `&` or `extends` |

- ❌ Do not rely on `readonly` as protection from modification at runtime.
- ❌ Do not describe a dictionary with an interface without an index signature.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `interface` and `type`, optional properties, structural typing, dictionaries |
| [2. Advanced theory](advanced.en.md) | declaration merging, `readonly`, `exactOptionalPropertyTypes`, `keyof`, `in` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 03-objects-and-interfaces level 5` |
| 6. Tests | not created yet — `/learn typescript 03-objects-and-interfaces level 6` |

## Related materials

- [02 · Basic types](../02-basic-types/overview.en.md)
- [04 · Functions](../04-functions/overview.en.md)
- [07 · Classes](../07-classes/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [05 · Objects and prototypes (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.en.md)
- Analogue: [C#: interfaces, structs and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)

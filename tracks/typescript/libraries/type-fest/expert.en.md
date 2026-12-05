---
title: "type-fest: expert"
lang: en
track: typescript
kind: library
doc: expert
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15.

## Reference

| Type | Purpose | Verified |
|---|---|---|
| `Simplify<T>` | flattens an intersection | yes |
| `IsEqual<A, B>` | exact type equality | yes |
| `SetOptional<T, K>`, `SetRequired<T, K>` | make fields optional or required | yes |
| `Except<T, K>` | remove fields | yes |
| `RequireAtLeastOne<T, K>` | at least one key | yes |
| `ValueOf<T>` | a union of values | yes |
| `PartialDeep<T>`, `ReadonlyDeep<T>` | deep versions | yes |
| `LiteralUnion<L, B>` | literals plus any value of the base type | yes |
| `Tagged<T, Tag>` | a nominal type | yes |
| `CamelCase`, `KebabCase`, `CamelCasedProperties` | case conversion | yes |
| `Paths<T>`, `Get<T, P>` | paths and the values at them | yes |
| `Jsonify<T>` | the type after JSON | yes |
| `Merge`, `Writable`, `OverrideProperties`, `TupleToUnion`, `UnionToTuple`, `Promisable` | other types of the package | exported; not run |

> ⚠️ Check: the behaviour of the types not run here (`Merge`, `Writable`, `OverrideProperties`, `UnionToTuple` and the rest of the 300+ exports) — see the type-fest 6 documentation and sources.

## Internals

The types are built on conditional, mapped and template literal types ([module 10](../../modules/10-conditional-types/overview.en.md), [module 18](../../modules/18-type-level-programming/overview.en.md)). The package contains only `.d.ts` files in `source/`; there is no run-time code.

## Gotchas

- **`import` without `type`** can create an unneeded run-time dependency; under `verbatimModuleSyntax` `import type` is required.
- **A `Tagged` type is an intersection;** a value is converted with `as`, with no check.
- **`Jsonify` does not know your serialization:** for your own `toJSON` the result is defined by its type.
- **Complex types are expensive for the compiler:** deep `PartialDeep` on large types slows checking.
- **The minimum TypeScript version** keeps growing: type-fest 6 has its own checks on TypeScript 7 and 6 in `devDependencies`.

> ⚠️ Check: the minimum supported TypeScript and Node.js versions for type-fest 6 — in the package's `engines` field and README.

## Trade-offs and alternatives

- **type-fest or your own types:** the package is better tested; your own types remove a dependency and are better understood by the team.
- **type-fest or `ts-toolbelt`:** both are type collections; the comparison was not verified.
- **A type or a schema check** (see [zod](../zod/overview.en.md)): a type does not validate data, a schema validates and infers the type.

## Interview questions

<details><summary>1. What is type-fest and does it have run-time code?</summary>

A collection of utility types; only `.d.ts`, no run-time code, imported through `import type`.

→ [basics](basics.en.md#targeted-changes-to-objects)

</details>

<details><summary>2. How does `SetOptional` differ from `Partial`?</summary>

`Partial` makes all fields optional, `SetOptional<T, K>` only the listed ones.

→ [basics](basics.en.md#targeted-changes-to-objects)

</details>

<details><summary>3. How do you check that a type is what you intended?</summary>

`IsEqual<A, B>` and assigning the constant `true` or `false`: a wrong answer does not compile.

→ [basics](basics.en.md#how-to-check-types)

</details>

<details><summary>4. What does `Simplify` do?</summary>

It flattens an intersection into one object: hints read more easily.

→ [basics](basics.en.md#how-to-check-types)

</details>

<details><summary>5. How do you require at least one of the fields?</summary>

`RequireAtLeastOne<T, "id" | "name">`.

→ [basics](basics.en.md#at-least-one-field)

</details>

<details><summary>6. Why `LiteralUnion`?</summary>

It gives suggestions of known literals and accepts any string, which a plain union cannot do.

→ [advanced theory](advanced.en.md#open-unions-literalunion)

</details>

<details><summary>7. What is `Tagged` for?</summary>

Nominal types: identifiers of different entities are incompatible although both are strings.

→ [advanced theory](advanced.en.md#nominal-types-tagged)

</details>

<details><summary>8. What do `Paths` and `Get` do?</summary>

`Paths` lists the paths of a nested object, `Get` the type of the value at a path.

→ [advanced theory](advanced.en.md#paths-and-values-paths-and-get)

</details>

<details><summary>9. What does `Jsonify` describe?</summary>

The type after `JSON.stringify`/`JSON.parse`: `Date` becomes a string, functions disappear.

→ [advanced theory](advanced.en.md#json-jsonify)

</details>

<details><summary>10. Why write `import type`?</summary>

To avoid a run-time dependency; it is mandatory under `verbatimModuleSyntax`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. When should you not add type-fest?</summary>

When one simple type is needed: it is easier to write it yourself.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [18 · Type-level programming](../../modules/18-type-level-programming/overview.en.md)
- [zod](../zod/overview.en.md)

## Sources

- [type-fest: README](https://github.com/sindresorhus/type-fest)
- [type-fest: source](https://github.com/sindresorhus/type-fest/tree/main/source)

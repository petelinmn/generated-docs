---
title: "Schema and types: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Schema and types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Null propagation

An execution error in a field gives `null` there; if the type is non-null, in the nearest nullable ancestor. Sibling fields of that ancestor are lost, while `errors` keeps one entry.

## Choosing the type

For interfaces and unions the server determines the concrete type: `resolveType`, `isTypeOf` or `__typename` in data.

## Gotchas

- Adding an `enum` value or a `union` member breaks clients with an exhaustive `switch`.
- An interface may implement an interface.
- Input types cannot be unions; for "one of" there is `@oneOf`.
- An empty object type is forbidden.

## Trade-offs

Strict `!` is convenient to clients but fragile under partial failures.

## Code review

Bad:

```graphql
type Query { me: User! recommendations: [Product!]! }
```

Comments: a failure of the recommendation service nulls the whole response including the profile.

Better: `recommendations: [Product!]` — then only recommendations are lost.

## Code review checklist

- What goes null when each source fails?
- Are there descriptions and deprecation reasons?
- Is structure not hidden in `JSON`?
- Are input types separate?

## Interview questions

**1. Which built-in scalars exist?**

<details><summary>Answer</summary>

`Int`, `Float`, `String`, `Boolean`, `ID`.

</details>

**2. Nullable or not by default?**

<details><summary>Answer</summary>

Nullable.

</details>

**3. What is `[T!]`?**

<details><summary>Answer</summary>

The list may be `null`, items may not.

</details>

**4. Where does `null` propagate?**

<details><summary>Answer</summary>

To the nearest nullable ancestor.

</details>

**5. Interface versus union?**

<details><summary>Answer</summary>

Shared fields versus none.

</details>

**6. What is `__typename`?**

<details><summary>Answer</summary>

The concrete type name.

</details>

**7. Why `input`?**

<details><summary>Answer</summary>

Argument types are separate from output ones.

</details>

**8. How to pass a date?**

<details><summary>Answer</summary>

With a custom scalar.

</details>

**9. Is adding an enum value dangerous?**

<details><summary>Answer</summary>

For clients, yes.

</details>

**10. What does `@skip` do?**

<details><summary>Answer</summary>

Skips a field on a condition.

</details>

## Cheat sheet

- `!` only where a value always exists.

## Related materials

- [Databases: SQL](../../../sql/overview.en.md)

## Sources

- [Spec: Type System](https://spec.graphql.org/September2025/#sec-Type-System)
- [graphql-js: custom scalars](https://www.graphql-js.org/docs/custom-scalars/)

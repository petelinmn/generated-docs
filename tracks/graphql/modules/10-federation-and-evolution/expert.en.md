---
title: "Federation and evolution: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Federation and evolution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Ownership

Every type and field has a team; changes of shared parts pass a schema review.

## Alternatives to federation

Schema stitching, a gateway with hand-written resolvers, a BFF. An open composition standard is being developed by a GraphQL working group.

## Gotchas

- Extending a `union` or `enum` is "dangerous", not breaking, yet breaks exhaustive `switch` statements.
- Tightening an input type breaks, relaxing does not; for output it is the reverse.
- A failed subgraph gives partial responses: nullable fields are needed.
- Composition may fail because of a type conflict.

## Trade-offs

Team autonomy against platform complexity.

## Code review

Bad:

```graphql
# "small cleanup"
type Product { id: ID! title: String! }
```

Comments: the field `name` is removed at once: all old clients get a validation error.

Better: add `title`, deprecate `name`, remove after metrics.

## Code review checklist

- Are there breaking changes?
- Is the deprecation reason given?
- Who uses what is removed?
- Who owns the type?

## Interview questions

**1. How is GraphQL versioned?**

<details><summary>Answer</summary>

Usually not: addition and deprecation.

</details>

**2. What breaks a client?**

<details><summary>Answer</summary>

Removal, type change, a new required argument.

</details>

**3. Is adding a field safe?**

<details><summary>Answer</summary>

Yes.

</details>

**4. An enum value?**

<details><summary>Answer</summary>

Dangerous.

</details>

**5. What is a supergraph?**

<details><summary>Answer</summary>

The composed schema.

</details>

**6. What does `@key` do?**

<details><summary>Answer</summary>

Declares the entity key.

</details>

**7. The router's role?**

<details><summary>Answer</summary>

Planning and merging.

</details>

**8. When is federation justified?**

<details><summary>Answer</summary>

Several independent teams.

</details>

**9. How to know a field is unneeded?**

<details><summary>Answer</summary>

Usage metrics.

</details>

**10. What to check in CI?**

<details><summary>Answer</summary>

Schema compatibility.

</details>

## Cheat sheet

- Add → deprecate → measure → remove.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Federation directives](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/reference/directives)
- [GraphQL composite schemas working group](https://github.com/graphql/composite-schemas-spec)

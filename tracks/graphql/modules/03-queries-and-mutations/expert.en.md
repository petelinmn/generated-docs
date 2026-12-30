---
title: "Queries and mutations: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Queries and mutations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Field merging

Equal response names merge only if field and arguments match; otherwise an alias is needed.

## Aliases and load

With aliases an expensive field or a login mutation can be called hundreds of times in one request — limiters on HTTP request count do not see it.

## Gotchas

- An omitted argument and an explicit `null` differ.
- Default values of a variable and of an argument apply in different cases.
- Cycles in fragments are forbidden.
- A transaction around a whole mutation is an implementation choice, not the language.

## Trade-offs

Specific mutations per action (`cancelOrder`) against generic ones (`updateOrder`): the former are clearer, the latter compact.

## Code review

Bad:

```graphql
type Mutation { updateOrder(id: ID, status: String, total: Float, note: String): Boolean }
```

Comments: everything is optional, a client can change the total, the result says nothing.

Better: `cancelOrder(input: CancelOrderInput!): CancelOrderPayload!` with the order and `userErrors`.

## Code review checklist

- Is there one `input` and a payload?
- What happens on a repeated call?
- Which refusals are expected and described?
- Does a `query` change no data?

## Interview questions

**1. Query versus mutation?**

<details><summary>Answer</summary>

Read versus change; mutations run serially.

</details>

**2. Why variables?**

<details><summary>Answer</summary>

Safety, caching, types.

</details>

**3. What is an alias?**

<details><summary>Answer</summary>

Another field name in the response.

</details>

**4. What is a fragment?**

<details><summary>Answer</summary>

A named field set.

</details>

**5. Is a mutation of two fields transactional?**

<details><summary>Answer</summary>

No.

</details>

**6. Where do business refusals go?**

<details><summary>Answer</summary>

In payload data.

</details>

**7. What is `input`?**

<details><summary>Answer</summary>

The object argument type.

</details>

**8. How to make a retry safe?**

<details><summary>Answer</summary>

An idempotency key.

</details>

**9. Why are aliases dangerous?**

<details><summary>Answer</summary>

They multiply work in one request.

</details>

**10. `null` versus an omitted argument?**

<details><summary>Answer</summary>

They differ.

</details>

## Cheat sheet

- `input` + payload + `userErrors`.

## Related materials

- [SQL](../../../sql/overview.en.md), [microservices](../../../microservices/overview.en.md)

## Sources

- [Spec: Normal and Serial Execution](https://spec.graphql.org/September2025/#sec-Normal-and-Serial-Execution)
- [graphql-js: mutations](https://www.graphql-js.org/docs/mutations-and-input-types/)

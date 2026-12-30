---
title: "Access and security: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Access and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Attacks

Deep recursion, wide aliases, operation batches (if the server accepts an array), password guessing through aliased mutations, SQL injection through arguments.

## Trusted documents

The server executes only queries registered at build time — the strongest defence for your own clients, inapplicable to a public API.

## Gotchas

- Introspection is recursive itself; graphql-js has a rule limiting its depth.
- A DataLoader cache must not outlive a user change.
- "Not found" versus "forbidden" reveals whether an object exists.

## Trade-offs

Client flexibility against predictability.

## Code review

Bad:

```js
user: ({ id }, context) => {
  if (context.viewer.id !== id) throw new Error('forbidden');
  return db.user(id);
}
```

Comments: other paths (`review.author`) return the same user without a check.

Better: put the check into user loading or on the fields of the `User` type.

## Code review checklist

- Are all paths to data checked?
- Are there depth, cost and `first` limits?
- What do errors reveal?
- Are aliases and batches limited?

## Interview questions

**1. Where is authorisation?**

<details><summary>Answer</summary>

In the data layer or on types.

</details>

**2. Why is one endpoint risky?**

<details><summary>Answer</summary>

No limiting by path.

</details>

**3. What is a depth limit?**

<details><summary>Answer</summary>

A bound on nesting.

</details>

**4. Is it enough?**

<details><summary>Answer</summary>

No: aliases and lists.

</details>

**5. How to compute cost?**

<details><summary>Answer</summary>

Weights and list multipliers.

</details>

**6. Introspection and security?**

<details><summary>Answer</summary>

Disabling does not protect.

</details>

**7. What are trusted documents?**

<details><summary>Answer</summary>

Only queries known beforehand.

</details>

**8. CSRF in GraphQL?**

<details><summary>Answer</summary>

Possible with cookies and `GET`.

</details>

**9. Password guessing with aliases?**

<details><summary>Answer</summary>

Many mutations in one request.

</details>

**10. When to reject an expensive query?**

<details><summary>Answer</summary>

Before execution.

</details>

## Cheat sheet

- Rights at data; depth, cost, timeout.

## Related materials

- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [OWASP API Security Top 10](https://owasp.org/API-Security/)
- [graphql-js: MaxIntrospectionDepthRule](https://www.graphql-js.org/api-v16/validation/)

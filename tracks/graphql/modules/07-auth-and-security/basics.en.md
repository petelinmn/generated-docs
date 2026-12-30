---
title: "Access and security: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Access and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-resolvers/overview.en.md) · **Time:** ~4 h

## What this module is about

A Tea Shop customer's email is visible only to them. And friends of friends of friends is a three-line query that can bring a server down.

By the end you can protect a field and reject a query that is too deep.

## The model

A pass at the entrance and locks on rooms: the entrance confirms who you are, each door what you may do.

```mermaid
flowchart LR
  R["request"] --> A["authentication: who"] --> V["validation: depth, cost"] --> E["execution"] --> F["field checks: allowed?"]
```

## Key concepts

**Authentication** is who it is.

**Authorisation** is what they may do.

**Query depth** is the number of nested field levels.

**Cost** is a work estimate that accounts for list sizes.

**A validation rule** is a function inspecting the query tree before execution.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## A depth limit and field rights

```js
import { buildSchema, parse, validate, specifiedRules, GraphQLError, Kind, graphql } from 'graphql';

const schema = buildSchema(`
  type User { name: String! email: String friends: [User!]! }
  type Query { me: User! }
`);

function depthLimit(max) {
  return context => ({
    OperationDefinition(node) {
      const depth = n => !n.selectionSet ? 0
        : Math.max(...n.selectionSet.selections.map(s => (s.kind === Kind.FIELD ? 1 : 0) + depth(s)));
      const d = depth(node);
      if (d > max) context.reportError(new GraphQLError(`query depth ${d} exceeds ${max}`, { nodes: node }));
    },
  });
}

for (const source of ['{ me { friends { name } } }', '{ me { friends { friends { friends { name } } } } }']) {
  const errors = validate(schema, parse(source), [...specifiedRules, depthLimit(4)]);
  console.log(errors.length ? errors.map(e => e.message).join('; ') : 'ok');
}

const me = {
  name: 'Ann',
  email: (args, context) => {
    if (context.viewer !== 'Ann') throw new GraphQLError('not allowed', { extensions: { code: 'FORBIDDEN' } });
    return 'ann@tea.example';
  },
  friends: [],
};

for (const viewer of ['Ann', 'Bob']) {
  const result = await graphql({ schema, source: '{ me { name email } }', rootValue: { me }, contextValue: { viewer } });
  console.log(viewer, JSON.stringify(result));
}

const probe = await graphql({ schema, source: '{ me { emali } }', rootValue: { me } });
console.log(probe.errors[0].message);
```

```text
ok
query depth 5 exceeds 4
Ann {"data":{"me":{"name":"Ann","email":"ann@tea.example"}}}
Bob {"errors":[{"message":"not allowed","locations":[{"line":1,"column":13}],"path":["me","email"],"extensions":{"code":"FORBIDDEN"}}],"data":{"me":{"name":"Ann","email":null}}}
Cannot query field "emali" on type "User". Did you mean "email"?
```

Reading it:

- The first query has depth 3 and passes, the second 5 and is rejected at validation: no resolver was called.
- The user arrives in `context`. The `email` field itself decides whether it may be given. Bob got the name, and in place of the email `null` and an error with code `FORBIDDEN`.
- The last line: the server suggested the right field name for a typo. Suggestions help developers and also whoever explores a hidden schema.

This rule is simplified: it counts fields and inline fragments but does not expand named fragments `...Name`. A real server needs a ready library or a full traversal.

## Where to check rights

Many paths lead to one object: `me`, `user(id)`, `order.customer`, `review.author`. A check only in `Query.user` leaves the others open. So the rule lives in the data layer or on the type itself.

## When to use it

| Defence | Against |
|---|---|
| depth limit | recursive queries |
| cost and `first` limits | huge lists |
| alias and operation limits | multiplication in one request |
| timeout and body size | long and giant requests |
| trusted documents | everything not approved beforehand |

## Try it yourself

<details>
<summary>Raise the limit to 5.</summary>

The second query passes validation.

</details>

<details>
<summary>Declare <code>email: String!</code> and query as Bob.</summary>

<code>me</code> is non-null too, so the whole <code>data</code> vanishes.

</details>

<details>
<summary>Repeat <code>friends</code> with ten aliases.</summary>

The depth is the same but the work tenfold: a depth limit does not see it.

</details>

## Beginner mistakes

- ❌ Checking rights only in root fields.
- ❌ Thinking disabled introspection hides an API.
- ❌ Limiting only the number of HTTP requests.
- ❌ Returning internal error texts.

## Summary

- Rights next to data.
- Limit cost before execution.
- Defence in several layers.

**Next:** how to push updates to a client — [module 08](../08-subscriptions/overview.en.md).

## Related materials

- [Identity](../../../identity/overview.en.md), [application security](../../../application-security/overview.en.md)

## Sources

- [Learn: Authorization](https://graphql.org/learn/authorization/)
- [Learn: Security](https://graphql.org/learn/security/)
- [OWASP GraphQL Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/GraphQL_Cheat_Sheet.html)

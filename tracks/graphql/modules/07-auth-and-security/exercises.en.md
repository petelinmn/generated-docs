---
title: "Exercises: Access and security"
lang: en
track: graphql
kind: module
doc: exercises
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Access and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Another limit

**Task:** make the limit depend on the user.

**Expected result:** an admin may go deeper.

<details><summary>Hint</summary>

The rule is built per request.

</details>

<details><summary>Solution</summary>

```js
const max = viewer === 'admin' ? 10 : 4;
validate(schema, parse(source), [...specifiedRules, depthLimit(max)]);
```

</details>

## 2. 🟡 An alias limit

**Task:** reject more than 5 aliases.

**Expected result:** a validation error.

<details><summary>Hint</summary>

A `Field` visitor.

</details>

<details><summary>Solution</summary>

```js
const aliasLimit = max => context => {
  let count = 0;
  return {
    Field(node) {
      if (node.alias && ++count === max + 1) context.reportError(new GraphQLError(`more than ${max} aliases`));
    },
  };
};
```

</details>

## 3. 🔴 Rights on a type

**Task:** move the check into a function used by two fields.

**Expected result:** one rule.

<details><summary>Hint</summary>

A resolver wrapper.

</details>

<details><summary>Solution</summary>

```js
const ownerOnly = read => (args, context) => {
  if (context.viewer !== 'Ann') throw new GraphQLError('not allowed', { extensions: { code: 'FORBIDDEN' } });
  return read();
};

const me = { email: ownerOnly(() => 'ann@tea.example'), phone: ownerOnly(() => '+100') };
```

</details>

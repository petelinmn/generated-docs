---
title: "Schema and types: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Schema and types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Custom scalars

```js
import { GraphQLScalarType } from 'graphql';

export const DateTime = new GraphQLScalarType({
  name: 'DateTime',
  serialize: value => value.toISOString(),
  parseValue: value => new Date(value),
});
```

> ⚠️ Check: graphql 17 renames scalar methods (`coerceOutputValue` and others); the fragment was not run — check your version's documentation.

## Directives

`@deprecated(reason: "…")` in a schema, `@include(if:)` and `@skip(if:)` in queries.

## Descriptions

Triple-quoted strings before a type or field are visible in tools.

## Best practices

- Money is not a `Float`: integer minor units and a currency code.

## Common mistakes

- ❌ Removing `enum` values without a deprecation period.

## Related materials

- [Databases: SQL](../../../sql/overview.en.md)

## Sources

- [Spec: Type System](https://spec.graphql.org/September2025/#sec-Type-System)
- [graphql-js: custom scalars](https://www.graphql-js.org/docs/custom-scalars/)

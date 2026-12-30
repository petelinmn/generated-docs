---
title: "Caching and performance: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Caching and performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## GET and headers

Read queries by hash are sent with `GET` and answered with `Cache-Control`. A response lives as long as its shortest field.

## Client cache

A mutation should return the changed object with `id`: the client updates it everywhere. Adding to and removing from lists need an explicit update.

## Measuring

Time per field, database queries per operation, response size; the operation name labels metrics.

## Common mistakes

- ❌ A mutation without `id` in its response.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [OpenTelemetry semantic conventions: GraphQL](https://opentelemetry.io/docs/specs/semconv/graphql/)

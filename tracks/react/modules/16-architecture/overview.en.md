---
title: "Application architecture"
lang: en
track: react
kind: module
doc: overview
slug: 16-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Application architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

React does not say where files go or who owns the data. While an application is small this goes unnoticed; later any change starts touching half of the project. Architecture here is a few agreements: code is grouped by feature, logic is separated from display, dependencies point one way.

## Key ideas

- Group by application feature, not by file type.
- Calculations are plain functions without React.
- Every feature has a public entry; nobody reaches inside.
- State lives as close as possible to where it is used.
- Server data, the URL and local state are different things.
- Errors and loading are limited by boundaries per screen area.

## Minimal example

```text
src/
  app/          routes, providers
  features/
    cart/       CartPage.tsx, useCart.ts, total.ts, index.ts
    catalog/    CatalogPage.tsx, api.ts, index.ts
  shared/       ui/, lib/
```

## When to use and when not

- ✅ An application with several screens and a team.
- ✅ Calculations and rules that need tests.
- ❌ A prototype of three components: folders only get in the way.
- ❌ Layers "for the future" without a second use.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | structure by feature, layer boundaries |
| [2. Advanced](advanced.en.md) | kinds of state, DI, error boundaries, code splitting |
| [3. Expert](expert.en.md) | reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn react 16-architecture level 5` |
| 6. Tests | not generated yet — `/learn react 16-architecture level 6` |

## Related materials

- Prerequisites: [08 · Context and reducers](../08-context-and-reducers/overview.en.md), [09 · Custom hooks](../09-custom-hooks/overview.en.md)
- Libraries: [TanStack Query](../../libraries/tanstack-query/overview.en.md), [Zustand](../../libraries/zustand/overview.en.md), [React Router](../../libraries/react-router/overview.en.md)
- In other tracks: [architectural patterns](../../../software-design/modules/10-architectural-patterns/overview.en.md), [Angular: architecture](../../../angular/modules/19-architecture/overview.en.md), [Blazor: architecture](../../../blazor/modules/20-architecture/overview.en.md)
- [15 · Architecture and security (Vue)](../../../vue/modules/15-architecture-and-security/overview.en.md)

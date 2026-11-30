---
title: "Data fetching: production"
lang: en
track: react
kind: recipe
doc: advanced
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Data fetching: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A hand-written hook gives no cache, deduplication or retries. In production use something ready:

| Solution | When |
|---|---|
| [TanStack Query](../../libraries/tanstack-query/overview.en.md) | server data in any application |
| [RTK Query](../../libraries/redux/overview.en.md) | Redux is already in use |
| [React Router](../../libraries/react-router/overview.en.md) loader | data belongs to a route |
| Server Components | a framework with server rendering |

## What any solution needs

- Cancellation and race protection.
- Separate loading, empty and error states; a retry button.
- Validation of the response shape at the boundary (for example Zod).
- Old data kept on screen during a refresh.

## Common mistakes

- ❌ An `async` function passed straight to `useEffect` → ✅ it returns a promise instead of a cleanup function.
- ❌ One `loading` flag for several requests.
- ❌ Swallowing errors.

## Sources

- [useEffect](https://react.dev/reference/react/useEffect)

---
title: "Data fetching"
lang: en
track: react
kind: recipe
doc: overview
slug: data-fetching
part: 2
levels: [1, 2, 3, 4]
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Data fetching

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A data loading recipe: three states, cancelling old requests, and a caching library for production.

## Key ideas

- The effect cleanup aborts the request.
- Check `r.ok`.
- Caching and retries are a library's job.

## Minimal example

```ts
useEffect(() => { const c = new AbortController(); fetch(url, { signal: c.signal }); return () => c.abort(); }, [url]);
```

## When to use and when not

- ✅ Your own hook for learning and one-off cases.
- ❌ Your own hook for many requests and a shared cache.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | a hook with cancellation |
| [2. Production](advanced.en.md) | choosing a tool |
| [3. Scale](expert.en.md) | waterfalls, Strict Mode, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react data-fetching level 5` |
| 6. Tests | not created yet — `/learn react data-fetching level 6` |

## Related materials

- Prerequisites: [effects](../../modules/06-effects/overview.en.md)
- Libraries: [TanStack Query](../../libraries/tanstack-query/overview.en.md)

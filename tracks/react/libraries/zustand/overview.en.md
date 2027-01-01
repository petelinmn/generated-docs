---
title: "Zustand"
lang: en
track: react
kind: library
doc: overview
slug: zustand
part: 2
levels: [1, 2, 3, 4]
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Zustand is a compact store for React: a hook from `create`, no provider, no boilerplate.

## Key ideas

- Selectors define the subscription.
- `set` shallow-merges.
- New objects from a selector go through `useShallow`.
- `persist` saves a chosen part.

## Minimal example

```ts
const useCount = create<{ n: number; inc: () => void }>()((set) => ({ n: 0, inc: () => set((s) => ({ n: s.n + 1 })) }));
```

## When to use and when not

- ✅ Small and medium client state.
- ❌ You need a strict action log or a server cache.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `create`, selectors |
| [2. Advanced](advanced.en.md) | `useShallow`, `persist` |
| [3. Expert](expert.en.md) | reference, context, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react zustand level 5` |
| 6. Tests | not created yet — `/learn react zustand level 6` |

## Related materials

- Prerequisites: [custom hooks](../../modules/09-custom-hooks/overview.en.md)
- Alternatives: [Redux Toolkit](../redux/overview.en.md), [MobX](../mobx/overview.en.md)
- [08 · Shared state (Vue)](../../../vue/modules/08-state/overview.en.md)

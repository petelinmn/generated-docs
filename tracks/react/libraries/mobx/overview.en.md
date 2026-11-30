---
title: "MobX"
lang: en
track: react
kind: library
doc: overview
slug: mobx
part: 2
levels: [1, 2, 3, 4]
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MobX manages state through reactivity: observer components subscribe automatically to the values they read.

## Key ideas

- `observable`, `computed`, `action`, reactions.
- Property reads are tracked at run time.
- Changes belong in actions; after `await` use `runInAction`.
- Components need `observer`.
- MobX 7 renamed annotations and supports Stage 3 decorators only.

## Minimal example

```ts
const counter = makeAutoObservable({ n: 0, inc() { this.n++; } });
autorun(() => console.log(counter.n));
counter.inc();
```

## When to use and when not

- ✅ A rich domain model with many derived values.
- ❌ The team needs an explicit change log, or there is hardly any state.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | store, reactions, observer |
| [2. Advanced](advanced.en.md) | tracking, async, computeds |
| [3. Expert](expert.en.md) | MobX 7, annotations, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react mobx level 5` |
| 6. Tests | not created yet — `/learn react mobx level 6` |

## Related materials

- Prerequisites: [state and events](../../modules/03-state-and-events/overview.en.md)
- Alternatives: [Redux Toolkit](../redux/overview.en.md), [Zustand](../zustand/overview.en.md)

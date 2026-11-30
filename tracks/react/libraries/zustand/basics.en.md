---
title: "Zustand: basics"
lang: en
track: react
kind: library
doc: basics
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state](../../modules/03-state-and-events/basics.en.md), [custom hooks](../../modules/09-custom-hooks/basics.en.md) · **Time:** ~2 h

Zustand is a small store library: `create` returns a hook and no provider is needed.

```bash
npm install zustand
```

```tsx
import { create } from 'zustand';

type Counter = { n: number; label: string; inc: () => void };
export const useCounter = create<Counter>()((set) => ({
  n: 0,
  label: 'x',
  inc: () => set((s) => ({ n: s.n + 1 })),
}));

function Label() {
  const label = useCounter((s) => s.label);     // re-renders only when label changes
  return <p>{label}</p>;
}
```

- `set` **shallow-merges** the object into the state: `setState({ label: 'y' })` leaves `n` alone.
- State is immutable: return new objects.
- A component selecting `label` does not re-render when `n` changes.
- Outside React: `useCounter.getState()`, `setState`, `subscribe`.

## Beginner mistakes

- ❌ `useCounter()` without a selector → ✅ the component subscribes to everything.
- ❌ Mutating a nested object → ✅ copy it.
- ❌ Forgetting the `()` in `create<T>()(...)` → ✅ that is the TypeScript form.

## Related materials

- [Redux Toolkit](../redux/overview.en.md)
- [MobX](../mobx/overview.en.md)

## Sources

- [create](https://zustand.docs.pmnd.rs/reference/apis/create)

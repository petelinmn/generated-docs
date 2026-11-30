---
title: "Exercises: Zustand"
lang: en
track: react
kind: library
doc: exercises
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Exercises: Zustand

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A cart

**Task:** a store with `add(title)` and `clear`.

<details><summary>Solution</summary>

```ts
import { create } from 'zustand';

const useCart = create<{ items: string[]; add: (t: string) => void; clear: () => void }>()((set) => ({
  items: [],
  add: (t) => set((s) => ({ items: [...s.items, t] })),
  clear: () => set({ items: [] }),
}));
useCart.getState().add('pen');
console.log(useCart.getState().items);
useCart.getState().clear();
console.log(useCart.getState().items);
```

</details>

## 2. 🟡 Reset between tests

**Task:** return the store to its initial state.

<details><summary>Solution</summary>

```ts
import { create } from 'zustand';

const useFlag = create<{ on: boolean; toggle: () => void }>()((set) => ({
  on: false,
  toggle: () => set((s) => ({ on: !s.on })),
}));
useFlag.getState().toggle();
useFlag.setState(useFlag.getInitialState(), true);
console.log(useFlag.getState().on);
```

It prints `false`.

</details>

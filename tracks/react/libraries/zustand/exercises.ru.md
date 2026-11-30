---
title: "Упражнения: Zustand"
lang: ru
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

# Упражнения: Zustand

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Корзина

**Задача:** хранилище с `add(title)` и `clear`.

<details><summary>Решение</summary>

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

## 2. 🟡 Сброс между тестами

**Задача:** верните хранилище в начальное состояние.

<details><summary>Решение</summary>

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

Выводит `false`.

</details>

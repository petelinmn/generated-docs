---
title: "Exercises: Application architecture"
lang: en
track: react
kind: module
doc: exercises
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Exercises: Application architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Extract a calculation

**Task:** an `itemCount` function counting the pieces in the cart.

**Expected result:** `3` for quantities 2 and 1.

<details><summary>Hint</summary>

`reduce`.

</details>

<details><summary>Solution</summary>

```ts
const itemCount = (lines: { quantity: number }[]) => lines.reduce((n, line) => n + line.quantity, 0);
```

It does not depend on React.

</details>

## 2. 🟡 Replacing the API

**Task:** give a component a source of product names through context.

**Expected result:** with a fake API it prints `<h1>Fake tea #7</h1>`.

<details><summary>Hint</summary>

`createContext` and a hook with a check.

</details>

<details><summary>Solution</summary>

The solution is the code from "Replacing dependencies" in [advanced theory](advanced.en.md). The key idea: the component depends on the `Api` type, not on a particular implementation.

</details>

## 3. 🔴 A cart reducer

**Task:** a pure reducer with `add` and `remove` actions.

**Expected result:** two `add`s of one product give quantity 2.

<details><summary>Hint</summary>

Do not mutate the array.

</details>

<details><summary>Solution</summary>

```ts
type Line = { id: number; quantity: number };
type Action = { type: 'add' | 'remove'; id: number };

function cartReducer(lines: Line[], { type, id }: Action): Line[] {
  if (type === 'remove') return lines.filter((l) => l.id !== id);
  return lines.some((l) => l.id === id)
    ? lines.map((l) => (l.id === id ? { ...l, quantity: l.quantity + 1 } : l))
    : [...lines, { id, quantity: 1 }];
}
```

The reducer is tested without rendering.

</details>

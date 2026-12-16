---
title: "04 · A cart reducer"
lang: en
track: typescript
kind: code-review
doc: task
slug: 04-cart-reducer
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 04 · A cart reducer 🟢

🌐 [Русский](04-cart-reducer.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The cart state is changed by a reducer (the UI redraws when the reference changes). Requirements:

- `reduce` does not modify the state passed in or its objects.
- `add` adds a product or increases the quantity.
- `remove` removes a product; for a missing one the state is returned as is.
- A new action forgotten in the reducer must be a compile error.

## Code

`cart-reducer.ts`:

```typescript
export interface Item {
  id: string
  quantity: number
}

export interface State {
  readonly items: Item[]
}

export type Action = { type: 'add'; id: string } | { type: 'remove'; id: string } | { type: 'clear' }

export function reduce(state: State, action: Action): State {
  switch (action.type) {
    case 'add': {
      const found = state.items.find((i) => i.id === action.id)
      if (found) {
        found.quantity++
        return state
      }
      state.items.push({ id: action.id, quantity: 1 })
      return { ...state }
    }
    case 'remove': {
      state.items.splice(state.items.findIndex((i) => i.id === action.id), 1)
      return { ...state }
    }
    default:
      return state
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · important · `readonly` protects the reference only**

`state.items` cannot be reassigned, but `push`, `splice` and field updates are allowed, so the compiler says nothing. Use `readonly Item[]` and `readonly` fields on `Item`: the errors below then become compile errors.

**PR comment:** "Use `readonly Item[]` and readonly fields"

</details>

<details><summary>Problem 2</summary>

**Line 17 · blocker · a mutation and the same reference**

The object is changed in place and the old state is returned: the UI does not redraw, history and undo are broken. Create a new array and a new item object.

**PR comment:** "Blocker: the quantity changes, the screen does not"

</details>

<details><summary>Problem 3</summary>

**Line 20 · important · the previous array is modified**

`{ ...state }` copies the outer object only, the array stays shared. Write `[...state.items, item]`.

**PR comment:** "`push` mutates the old state"

</details>

<details><summary>Problem 4</summary>

**Line 24 · blocker · removing a missing product removes the last one**

`findIndex` returns `-1`, and `splice(-1, 1)` removes the last element. Use `filter`.

**PR comment:** "Blocker: the wrong product disappears"

</details>

<details><summary>Problem 5</summary>

**Line 27 · important · the `clear` action is forgotten**

`default` returns the state and thereby disables the exhaustiveness check. Handle `clear`, and in `default` assign `action` to a `never` variable.

**PR comment:** "`clear` does nothing; add a `never` check"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 15.** Searching with `find` inside a reducer is safe: it changes nothing. The problem starts when the found object is modified.

</details>

<details><summary>Comments that do not count</summary>

A linear search on every action is O(n); it does not matter for a cart.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cart-reducer.ts](code/fixed/cart-reducer.ts), [code/tests/cart-reducer.test.ts](code/tests/cart-reducer.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run cart-reducer
```

</details>

<details><summary>Related materials</summary>

- [Unions and narrowing](../modules/05-unions-and-narrowing/overview.en.md)
- [Objects and interfaces](../modules/03-objects-and-interfaces/overview.en.md)

</details>

<details><summary>Sources</summary>

- [readonly properties](https://www.typescriptlang.org/docs/handbook/2/objects.html#readonly-properties)
- [The never type](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#the-never-type)

</details>

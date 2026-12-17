---
title: "03 · Cart state"
lang: en
track: rxjs
kind: code-review
doc: task
slug: 03-cart-state
part: 3
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 03 · Cart state 🔴

🌐 [Русский](03-cart-state.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Cart state is built from a stream of actions. Requirements:

- A subscriber gets the current state (a list of SKUs) at once, then a new one after every action.
- Each action is processed **once**, however many subscribers there are (`onAction` runs once per action); a late subscriber at once gets the current state.
- Lists already emitted never change: they are kept for history.
- Every call of `cartState` is independent of the others.
- `remove` of a SKU that is not in the cart changes nothing.

## Code

`cart-state.ts`:

```typescript
import { Observable, scan, startWith, tap } from 'rxjs';

export type Action = { type: 'add' | 'remove'; sku: string };

const empty: string[] = [];

export function cartState(actions$: Observable<Action>, onAction: (action: Action) => void): Observable<string[]> {
  return actions$.pipe(
    tap(onAction),
    scan((items, action) => {
      if (action.type === 'add') {
        items.push(action.sku);
      } else {
        items.splice(items.indexOf(action.sku), 1);
      }
      return items;
    }, empty),
    startWith(empty),
  );
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · blocker · one array for the whole module**

The `scan` seed and the `startWith` value are one and the same module-level object. Every call, every subscription and every subscriber put items into the same list: one user's cart leaks into another's. The seed must be created per call.

**PR comment:** "Blocker: a shared mutable array"

</details>

<details><summary>Problem 2</summary>

**Line 12 · important · the accumulator is mutated**

Every value is the same array changed in place: earlier "snapshots" change under their recipients, and reference comparison (`distinctUntilChanged`, `OnPush`) sees no change. Return a new array.

**PR comment:** "Mutating the accumulator: return a new array"

</details>

<details><summary>Problem 3</summary>

**Line 14 · blocker · `indexOf` returned -1**

`splice(-1, 1)` removes the **last** element. Removing an absent SKU erases another item. Check that the SKU is present.

**PR comment:** "Blocker: the last item is removed"

</details>

<details><summary>Problem 4</summary>

**Line 18 · important · the stream is not shared between subscribers**

A cold pipeline starts afresh for every subscription: `tap` runs once per action for each subscriber, each has its own `scan`, and together with the shared seed array this gives duplicates: one action lands in the list twice. Put `shareReplay({ bufferSize: 1, refCount: true })` after `startWith`.

**PR comment:** "`shareReplay` with `refCount: true`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** A side effect in `tap` is acceptable for logging and counters: it is here to show "once per action". The problem is that without `share` it repeats for every subscriber.

</details>

<details><summary>Comments that do not count</summary>

With `refCount: true` the state resets to empty when the last subscriber leaves; if the cart must survive having no subscribers, keep the state in a `BehaviorSubject` or a store, not in the pipeline.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cart-state.ts](code/fixed/cart-state.ts), [code/tests/cart-state.test.ts](code/tests/cart-state.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run cart-state
```

</details>

<details><summary>Related materials</summary>

- [07 · Subjects and sharing](../modules/07-subjects-and-sharing/overview.en.md)
- [12 · Patterns and pitfalls](../modules/12-patterns-and-pitfalls/overview.en.md)
- [03 · Basic operators](../modules/03-basic-operators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [scan](https://rxjs.dev/api/operators/scan)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [Array.prototype.splice](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/splice)

</details>

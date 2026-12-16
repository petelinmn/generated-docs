---
title: "01 · Order status transitions"
lang: en
track: typescript
kind: code-review
doc: task
slug: 01-order-status
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 01 · Order status transitions 🟢

🌐 [Русский](01-order-status.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A shop shows the order status. Requirements:

- The statuses are `new`, `paid`, `shipped`, `cancelled`.
- `label(status)` returns a caption for every status. When a new status is added, the **compiler** must point at this place.
- `canCancel`: only `new` and `paid` orders can be cancelled.
- `parseStatus` takes a string from a request and rejects unknown values.

## Code

`order-status.ts`:

```typescript
export type Status = 'new' | 'paid' | 'shipped' | 'cancelled'

const LABELS: Record<string, string> = {
  new: 'New',
  paid: 'Paid',
  shipped: 'Shipped',
}

export function label(status: Status): string {
  return LABELS[status]
}

export function canCancel(status: Status): boolean {
  return status !== 'shipped'
}

export function parseStatus(text: string): Status {
  return text as Status
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 3 · blocker · `Record<string, string>` does not check completeness**

Any string can be a key, so the missing `cancelled` goes unnoticed and `label` returns `undefined` typed as `string`. Write `Record<Status, string>`: a missing key becomes a compile error, for new statuses too.

**PR comment:** "Blocker: `cancelled` has no label. Key it by `Status`"

</details>

<details><summary>Problem 2</summary>

**Line 14 · important · an "everything but" condition lets too much through**

A cancelled order is also "not shipped". List the allowed statuses explicitly: a new status is then not cancellable by default.

**PR comment:** "List what is allowed, not what is not"

</details>

<details><summary>Problem 3</summary>

**Line 18 · blocker · `as` passes any string off as a status**

A type assertion checks nothing at run time. An unknown value goes into the database and on through the code. Check against a list and derive the type from it with `as const`.

**PR comment:** "Blocker: a run-time check is needed"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 1.** A union of string literals is a normal replacement for `enum`: it is erased at compile time and emits no code. The declaration itself needs no change.

</details>

<details><summary>Comments that do not count</summary>

The captions are hard-coded in one language. `parseStatus` could return a result instead of throwing, depending on the project style.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/order-status.ts](code/fixed/order-status.ts), [code/tests/order-status.test.ts](code/tests/order-status.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run order-status
```

</details>

<details><summary>Related materials</summary>

- [Unions and narrowing](../modules/05-unions-and-narrowing/overview.en.md)
- [Utility types](../modules/09-utility-types/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Exhaustiveness checking](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#exhaustiveness-checking)
- [Type assertions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#type-assertions)

</details>

---
title: "10 · Transferring money between accounts"
lang: en
track: typescript
kind: code-review
doc: task
slug: 10-money-transfer
part: 3
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 10 · Transferring money between accounts 🔴

🌐 [Русский](10-money-transfer.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service transfers money. Requirements:

- `store.get` and `store.set` are asynchronous; amounts are integer cents.
- The amount of a transfer is a positive integer.
- A balance is never negative, money neither appears nor vanishes, concurrent transfers included.
- A transfer to oneself does not change the balance.
- If crediting fails, the debit is rolled back.

## Code

`money-transfer.ts`:

```typescript
export interface Store {
  get(id: string): Promise<number | undefined>
  set(id: string, balance: number): Promise<void>
}

export async function transfer(store: Store, from: string, to: string, amount: number): Promise<boolean> {
  const source = (await store.get(from))!
  const target = (await store.get(to)) || 0

  if (source < amount) {
    return false
  }

  await store.set(from, source - amount)
  await store.set(to, target + amount)
  return true
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 3 blockers. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · blocker · a non-existent sender gets through**

`!` hides `undefined`. `undefined < amount` is `false`, the transfer "succeeds", the sender gets `NaN` and the recipient gets money from nowhere. Check both accounts explicitly.

**PR comment:** "Blocker: a transfer from a missing account works"

</details>

<details><summary>Problem 2</summary>

**Line 10 · blocker · the amount is unchecked and read and write are not atomic**

A negative amount moves money the other way. Two concurrent transfers read the same balance, both pass the check, and money is duplicated. Validate `amount` and serialise the transfers (in a database, a transaction with row locks).

**PR comment:** "Blocker: a race and negative amounts"

</details>

<details><summary>Problem 3</summary>

**Line 15 · blocker · money is lost on failure and doubled on a self-transfer**

If the credit throws, the debit has already happened. And with `from === to` the second write takes the old balance and adds the amount. A rollback (or a transaction) and a separate branch for a single account are needed.

**PR comment:** "Blocker: no rollback and no self-transfer case"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 8.** `||` instead of `??` does not change the result here: the only falsy balances are `0` (and `NaN`), and the replacement is `0` anyway. The real issue is different: an unknown recipient is silently created with a zero balance, which the fix handles together with the sender check.

</details>

<details><summary>Comments that do not count</summary>

An in-memory queue works within one process only. A `boolean` result does not explain a refusal. An operation log and an idempotency key are needed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/money-transfer.ts](code/fixed/money-transfer.ts), [code/tests/money-transfer.test.ts](code/tests/money-transfer.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run money-transfer
```

</details>

<details><summary>Related materials</summary>

- [Types for asynchronous code](../modules/12-async-types/overview.en.md)
- [Errors and data validation](../modules/13-errors-and-validation/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Number.isSafeInteger](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number/isSafeInteger)
- [Promise.prototype.then](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/then)

</details>

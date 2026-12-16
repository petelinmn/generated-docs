---
title: "06 · User synchronisation"
lang: en
track: javascript
kind: code-review
doc: task
slug: 06-user-sync
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 06 · User synchronisation 🟡

🌐 [Русский](06-user-sync.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A job moves users to another system. Requirements:

- `save(user)` is asynchronous and may fail.
- The function returns only after all saves have finished.
- One failure does not stop the others; the result is `{ saved, failed }`, where `failed` is a list of `id`s.
- No more than `limit` saves at a time.

## Code

`user-sync.js`:

```javascript
export async function syncUsers(users, save, limit = 3) {
  let saved = 0
  const failed = []

  users.forEach(async (user) => {
    try {
      save(user).then(() => saved++)
    } catch (error) {
      failed.push(user.id)
    }
  })

  return { saved, failed }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · important · the concurrency limit is not implemented**

The parameter is declared and never used: all requests leave at once. Start `limit` workers that share one iterator.

**PR comment:** "`limit` is never applied"

</details>

<details><summary>Problem 2</summary>

**Line 5 · blocker · `forEach` does not wait for async functions**

`forEach` discards the returned promises. The function returns `saved: 0` at once while the saves run on their own. Use `for...of` with `await` or `Promise.all`.

**PR comment:** "Blocker: we return before anything is saved"

</details>

<details><summary>Problem 3</summary>

**Line 7 · blocker · `try/catch` does not catch a rejected promise**

Without `await` the error arrives later, after the `try` block is over. `failed` stays empty, and an unhandled rejection terminates a Node.js process by default.

**PR comment:** "Blocker: `await` it or the process crashes"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** `const` forbids assigning another array, not changing the content: `failed.push` is legal.

</details>

<details><summary>Comments that do not count</summary>

The reason of a failure is lost: log `error`. No retries for transient failures.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/user-sync.js](code/fixed/user-sync.js), [code/tests/user-sync.test.js](code/tests/user-sync.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/user-sync.test.js
```

</details>

<details><summary>Related materials</summary>

- [Promises and async/await](../modules/12-promises-and-async-await/overview.en.md)
- [Errors and debugging](../modules/14-errors-and-debugging/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Array.prototype.forEach](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/forEach)
- [unhandled rejections](https://nodejs.org/api/cli.html#--unhandled-rejectionsmode)

</details>

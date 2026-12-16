---
title: "08 · Active users, page by page"
lang: en
track: typescript
kind: code-review
doc: task
slug: 08-active-users
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 08 · Active users, page by page 🟡

🌐 [Русский](08-active-users.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A function collects active users from a paged API. Requirements:

- `getPage(cursor)` returns `{ items, next }`; `next` is `null` on the last page.
- `isActive(id)` is an asynchronous check.
- The result is the active users in the order received, without repeats by `id`.
- The same page is not requested twice: if the API returns a cursor already seen, it is an error.

## Code

`active-users.ts`:

```typescript
export interface User {
  id: number
  name: string
}

export interface Page {
  items: User[]
  next: string | null
}

export async function activeUsers(
  getPage: (cursor: string) => Promise<Page>,
  isActive: (id: number) => Promise<boolean>,
): Promise<User[]> {
  const all: User[] = []
  let cursor = ''

  do {
    const page = await getPage(cursor)
    all.concat(page.items)
    all.push(...page.items)
    cursor = page.next!
  } while (cursor)

  return [...new Set(all)].filter(async (user) => await isActive(user.id))
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 20 · minor · the result of `concat` is dropped**

`concat` does not change the array, it returns a new one. The line does nothing and misleads the reader. Delete it.

**PR comment:** "A dead line: `concat` does not mutate"

</details>

<details><summary>Problem 2</summary>

**Lines 22 and 23 · important · no protection against looping**

`!` hides that `next` can be `null` (the loop survives it, but the type lies), and a repeated cursor loops for ever. Declare `string | null`, check `!== null` and remember the cursors visited.

**PR comment:** "Guard against a repeated cursor"

</details>

<details><summary>Problem 3</summary>

**Line 25 · important · a `Set` does not remove equal users**

A `Set` compares objects by reference, and on different pages they are different objects with the same `id`. Key by `id` with a `Map`.

**PR comment:** "Deduplicate by `id`, not by reference"

</details>

<details><summary>Problem 4</summary>

**Line 25 · blocker · an async `filter` keeps everyone**

The callback returns a promise, always truthy, so inactive users stay. The compiler allows it: `filter` accepts `unknown`. First `await Promise.all`, then filter by the results.

**PR comment:** "Blocker: the filter filters nothing"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 21.** Spreading a page into `push` is fine for pages of ordinary size. It becomes a problem only with hundreds of thousands of elements at once: a call cannot take that many arguments.

</details>

<details><summary>Comments that do not count</summary>

`Promise.all` starts every check at once; thousands of users need a concurrency limit. There is no cancellation (`AbortSignal`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/active-users.ts](code/fixed/active-users.ts), [code/tests/active-users.test.ts](code/tests/active-users.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run active-users
```

</details>

<details><summary>Related materials</summary>

- [Types for asynchronous code](../modules/12-async-types/overview.en.md)
- [Basic types](../modules/02-basic-types/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Array.prototype.filter](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/filter)
- [Set: value equality](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Set#value_equality)

</details>

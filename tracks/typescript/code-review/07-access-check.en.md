---
title: "07 · Access check"
lang: en
track: typescript
kind: code-review
doc: task
slug: 07-access-check
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 07 · Access check 🟡

🌐 [Русский](07-access-check.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A server checks permissions. Requirements:

- A user is an `Admin` (`role: 'admin'`) or a `Member` (`role: 'member'`, a list of `projects`).
- The data comes from a token and cannot be trusted: `isUser` checks the structure.
- An admin may do anything, a member only their own projects.
- Access is granted only if every check has passed.

## Code

`access-check.ts`:

```typescript
export interface Admin {
  role: 'admin'
}

export interface Member {
  role: 'member'
  projects: string[]
}

export type User = Admin | Member

export function isUser(value: unknown): value is User {
  return typeof value === 'object' && value !== null && 'role' in value
}

async function inProject(user: Member, project: string): Promise<boolean> {
  return user.projects.includes(project)
}

export async function canEdit(value: unknown, project: string): Promise<boolean> {
  if (!isUser(value)) {
    return false
  }
  if (value.role === 'member') {
    if (!inProject(value, project)) {
      return false
    }
  }
  return true
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · blocker · the type guard lies**

Only the presence of `role` is checked, while the compiler is promised a `User`. A `guest` role or a member without `projects` passes, and `projects: "abc"` grants access by substring. Check the role value and every field.

**PR comment:** "Blocker: the guard lets through anything with `role`"

</details>

<details><summary>Problem 2</summary>

**Line 25 · blocker · no `await`: the check always passes**

`inProject` returns a promise, which is truthy. `!promise` is always `false`, so any member edits any project. Add `await` (or drop `async`: there is nothing asynchronous) and enable the `no-misused-promises` lint rule.

**PR comment:** "Blocker: a member gets into other projects"

</details>

<details><summary>Problem 3</summary>

**Line 29 · important · everything not denied is allowed**

The function reaches `return true` for every role but `member`. Allow explicitly per role: a `switch` without `default`, so that a new role is a compile error.

**PR comment:** "Deny by default"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** A discriminated union on `role` is the right choice: after `value.role === 'member'` the compiler knows about `projects`.

</details>

<details><summary>Comments that do not count</summary>

The token signature is not checked here: make sure it is done earlier. Denials are not logged.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/access-check.ts](code/fixed/access-check.ts), [code/tests/access-check.test.ts](code/tests/access-check.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run access-check
```

</details>

<details><summary>Related materials</summary>

- [Unions and narrowing](../modules/05-unions-and-narrowing/overview.en.md)
- [Types for asynchronous code](../modules/12-async-types/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Type predicates](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#using-type-predicates)
- [Discriminated unions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#discriminated-unions)

</details>

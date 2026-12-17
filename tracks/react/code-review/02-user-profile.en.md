---
title: "02 · A user profile"
lang: en
track: react
kind: code-review
doc: task
slug: 02-user-profile
part: 2
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# 02 · A user profile 🟡

🌐 [Русский](02-user-profile.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A component shows a user's name by `id`; `load` is a request function given by the parent. Requirements:

- While loading: "Loading…"; on an error: "Failed to load".
- When `id` changes it shows "Loading…", not the previous user's name.
- A reply to an earlier request must not overwrite a later one.
- A stale request is cancelled (an `AbortSignal` is passed to `load`).

## Code

`user-profile.tsx`:

```typescript
import { useEffect, useState } from 'react';

export type User = { name: string };

export function Profile({ id, load }: { id: string; load: (id: string, signal: AbortSignal) => Promise<User> }) {
  const [user, setUser] = useState<User>();

  useEffect(() => {
    load(id, new AbortController().signal).then(setUser);
  }, [id]);

  return <h1>{user ? user.name : 'Loading…'}</h1>;
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 6 · important · the old name stays when `id` changes**

While the new user loads, the previous one is shown, which misleads. The state should describe the phase (`loading`, `ready`, `error`) and go back to `loading` when `id` changes.

**PR comment:** "A phase state instead of a bare `user`"

</details>

<details><summary>Problem 2</summary>

**Line 9 · blocker · a race between requests and no cancellation**

The effect runs for every `id` but cancels nothing. If the reply for `id=1` arrives after the reply for `id=2`, the screen shows user 1 while 2 is selected. The controller is created and immediately lost, so there is nothing to cancel. Return a cleanup function from the effect that calls `controller.abort()` and ignore the result of a cancelled request.

**PR comment:** "Blocker: a race, the effect needs cleanup"

</details>

<details><summary>Problem 3</summary>

**Line 9 · important · errors are not handled**

A rejected promise stays unhandled and the screen shows "Loading…" for ever. An error state and a rejection handler are needed.

**PR comment:** "No error state"

</details>

<details><summary>Problem 4</summary>

**Line 10 · minor · `load` is missing from the dependencies**

The effect uses `load` but does not list it. If the parent passes another function (another API, another token) the request is not repeated. The `react-hooks/exhaustive-deps` rule catches this. The parent should provide a stable function (`useCallback`).

**PR comment:** "nit: add `load` to the dependencies"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 6.** State with no initial value (`undefined`) is acceptable in itself: the type `User | undefined` honestly says "no data yet". Its weakness is that it cannot tell loading from an error.

</details>

<details><summary>Comments that do not count</summary>

There is no `useEffect` computing data, and loading in an effect is standard while there is no query library. In a real application use TanStack Query or server-side loading.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/user-profile.tsx](code/fixed/user-profile.tsx), [code/tests/user-profile.test.tsx](code/tests/user-profile.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run user-profile
```

</details>

<details><summary>Related materials</summary>

- [Effects](../modules/06-effects/overview.en.md)
- [Data fetching](../recipes/data-fetching/overview.en.md)
- [Testing](../modules/10-testing/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Synchronizing with Effects: fetching data](https://react.dev/learn/synchronizing-with-effects#fetching-data)
- [You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect)

</details>

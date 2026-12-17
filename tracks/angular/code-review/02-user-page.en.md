---
title: "02 · A user page driven by the route"
lang: en
track: angular
kind: code-review
doc: task
slug: 02-user-page
part: 2
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# 02 · A user page driven by the route 🟡

🌐 [Русский](02-user-page.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The page `/users/:id` loads a user. The service (unchanged) and the router are set up so that when navigating between users Angular **reuses the same component instance**:

```ts
export interface User { id: number; name: string }

export abstract class UserApi {
  abstract get(id: number): Observable<User>;
}
```

Requirements:

- While the user loads: "Loading…", then their name; on an error: "Not found".
- When navigating to another `id` the page loads the new user without showing the previous one.
- A reply to an earlier request must not overwrite a later one.
- After the page is removed no subscriptions are left.

## Code

`user-page.ts`:

```typescript
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { User, UserApi } from '../shared/contracts';

@Component({
  selector: 'app-user-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<h1>{{ user?.name ?? 'Loading…' }}</h1>`,
})
export class UserPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(UserApi);
  user?: User;

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.api.get(id).subscribe((user) => (this.user = user));
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 16 · blocker · `snapshot` is read once**

When the route changes from `/users/1` to `/users/2` the same component instance is kept and `snapshot` stays as it was, so `ngOnInit` does not run again. Subscribe to `route.paramMap` (or use route input bindings). Replacing the request when the parameter changes needs `switchMap`: it unsubscribes from the previous one, so a late reply cannot overwrite the new one.

**PR comment:** "Blocker: use `paramMap` and `switchMap`"

</details>

<details><summary>Problem 2</summary>

**Line 17 · blocker · a plain field in an `OnPush` component**

The value is written into a plain property outside the template, while an `OnPush` component repaints only on a template event, an input change or a signal. The data arrived and the screen stays "Loading…" for ever. The state must be a signal (`toSignal`) or a stream with the `async` pipe.

**PR comment:** "Blocker: the data arrives but the screen does not change"

</details>

<details><summary>Problem 3</summary>

**Line 17 · important · no error handling**

`subscribe` has no error handler, so a failed request becomes an unhandled error and the page stays loading. Use `catchError` and a "not found" state.

**PR comment:** "Handle the error: `catchError`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 12.** Getting a dependency with `inject()` in a field initializer is the modern and correct way; a constructor with parameters is not needed. The abstract class `UserApi` serves as the injection token.

</details>

<details><summary>Comments that do not count</summary>

A subscription in `ngOnInit` without unsubscribing is a leak of its own when the stream is long-lived; this request completes by itself, but the habit matters. `toSignal` unsubscribes automatically when the component is destroyed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/app/fixed/user-page.ts](code/src/app/fixed/user-page.ts), [code/src/app/tests/user-page.spec.ts](code/src/app/tests/user-page.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/user-page.spec.ts
```

</details>

<details><summary>Related materials</summary>

- [07 · Routing](../modules/07-routing/overview.en.md)
- [10 · RxJS in Angular](../modules/10-rxjs-in-angular/overview.en.md)
- [03 · Signals](../modules/03-signals/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Reading route state](https://angular.dev/guide/routing/read-route-state)
- [RxJS interop: toSignal](https://angular.dev/ecosystem/rxjs-interop)
- [switchMap](https://rxjs.dev/api/operators/switchMap)

</details>

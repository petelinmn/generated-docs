---
title: "01 · Search suggestions"
lang: en
track: rxjs
kind: code-review
doc: task
slug: 01-search-suggestions
part: 1
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 01 · Search suggestions 🟢

🌐 [Русский](01-search-suggestions.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A search box shows suggestions. Requirements:

- A query is sent after a 300 ms pause.
- A query shorter than 2 characters after trimming is not sent.
- The same query twice in a row is not sent again.
- Only suggestions for the **latest** query are shown: a stale reply must not overwrite a newer one.
- A search error for one query does not stop later suggestions: an empty list is shown for it.

## Code

`search-suggestions.ts`:

```typescript
import { debounceTime, mergeMap, Observable } from 'rxjs';

export function suggestions(
  query$: Observable<string>,
  search: (query: string) => Observable<string[]>,
): Observable<string[]> {
  return query$.pipe(
    debounceTime(300),
    mergeMap((query) => search(query)),
  );
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · important · no trimming, no length filter and no `distinctUntilChanged`**

Queries `"ab"` and `"ab "`, single-letter and empty ones all go to the server. Add `map(trim)` before `debounceTime`, then `distinctUntilChanged()` and a length `filter`.

**PR comment:** "Superfluous requests: trim, distinct, filter"

</details>

<details><summary>Problem 2</summary>

**Line 9 · blocker · `mergeMap` does not cancel old requests**

Requests run in parallel and the reply to an earlier one may arrive later. The user sees suggestions for text that is no longer in the field. "The latest wins" needs `switchMap`, which unsubscribes from the previous inner stream.

**PR comment:** "Blocker: use `switchMap`"

</details>

<details><summary>Problem 3</summary>

**Line 9 · blocker · an error terminates the whole stream**

An inner error propagates outwards, the stream terminates and suggestions stop working until the subscription is recreated. Put `catchError` **inside** the `switchMap`, on the inner stream.

**PR comment:** "Blocker: `catchError` on the inner stream"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 8.** `debounceTime` sits before `switchMap` and that is right: the pause belongs before the request starts. After it, it would delay replies that are already there.

</details>

<details><summary>Comments that do not count</summary>

Cancelling through `switchMap` works only if `search` really stops its work on unsubscribe (for example `fromFetch` with an `AbortController`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/search-suggestions.ts](code/fixed/search-suggestions.ts), [code/tests/search-suggestions.test.ts](code/tests/search-suggestions.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run search-suggestions
```

</details>

<details><summary>Related materials</summary>

- [06 · Higher-order mapping](../modules/06-higher-order-mapping/overview.en.md)
- [08 · Error handling](../modules/08-error-handling/overview.en.md)
- [04 · Time operators](../modules/04-time-operators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [debounceTime](https://rxjs.dev/api/operators/debounceTime)
- [catchError](https://rxjs.dev/api/operators/catchError)

</details>

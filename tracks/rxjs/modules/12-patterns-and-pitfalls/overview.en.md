---
title: "12 · Patterns and pitfalls"
lang: en
track: rxjs
kind: module
doc: overview
slug: 12-patterns-and-pitfalls
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 12 · Patterns and pitfalls

🌐 [Русский](overview.ru.md) · **English**

> A few techniques cover most RxJS tasks: state with `scan`, search with `switchMap`, polling with `timer`, stopping with `takeUntil`. They are collected here with the typical mistakes.

## In short

All patterns run as complete programs on RxJS 7.8.2.

## Key ideas

- State is `scan` over a stream of actions.
- Search: `debounceTime`, `distinctUntilChanged`, `switchMap`.
- Every long-lived subscription must end.
- `takeUntil` goes last.
- Side effects belong in `tap`, not `map`.

## Minimal example

```ts
import { catchError, debounceTime, distinctUntilChanged, filter, map, merge, NEVER, of, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  const type = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const input$ = merge(type(0, 'r'), type(100, 'rx'), type(200, 'rxj'), type(900, 'rxj '), type(1500, 'boom'), type(2000, 'rxjs'), NEVER); // an input field never completes

  const search = (q: string) =>
    timer(100).pipe(
      map(() => {
        if (q === 'boom') throw new Error('500');
        return `results for ${q}`;
      }),
    );

  input$
    .pipe(
      map((text) => text.trim()),
      filter((text) => text.length >= 2),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap((q) => search(q).pipe(catchError(() => of(`failed for ${q}`)))),
    )
    .subscribe((v) => log(v));
});
```

```text
600 results for rxj
1900 failed for boom
2400 results for rxjs
```

## When to use and when not

| Task | Pattern |
|---|---|
| Small state | `BehaviorSubject` or `scan` |
| Search as you type | `debounceTime` + `switchMap` |
| Polling a status | `timer` + `exhaustMap` + `takeWhile` |
| Stopping with a component | `takeUntil` |
| A keyed cache | a `Map` and `shareReplay` |
| One request, no cancellation | `async`/`await` is simpler |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | state, search, polling, unsubscribing |
| [2. Advanced theory](advanced.en.md) | caching, leaks, upgrading |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 12-patterns-and-pitfalls level 5` |
| 6. Tests | not created yet — `/learn rxjs 12-patterns-and-pitfalls level 6` |

## Related materials

- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)
- [RxJS in Angular](../../../angular/modules/10-rxjs-in-angular/overview.en.md)

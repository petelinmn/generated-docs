---
title: "10 · RxJS in Angular"
lang: en
track: angular
kind: module
doc: overview
slug: 10-rxjs-in-angular
part: 2
levels: [1, 2, 3, 4]
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS in Angular

🌐 [Русский](overview.ru.md) · **English**

> Signals describe state, RxJS describes events over time. The `@angular/core/rxjs-interop` package converts between them with `toSignal`, `toObservable` and `takeUntilDestroyed`, while `resource` and `rxResource` load data driven by signals.

## In short

Subscriptions, timing and cancellation are checked by running on Angular 22.3.2 and RxJS 7.8.2.

## Key ideas

- `toSignal` subscribes at once and unsubscribes by itself.
- `toObservable` is asynchronous: intermediate values are lost.
- `takeUntilDestroyed` replaces a `destroy$` subject.
- `resource` cancels a stale load.
- Do not subscribe twice where once is enough.

## Minimal example

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';
import { catchError, debounceTime, distinctUntilChanged, filter, of, switchMap } from 'rxjs';

@Component({
  selector: 'app-search',
  template: `@for (hit of results(); track hit) { <li>{{ hit }}</li> }`,
})
class Search {
  private readonly http = inject(HttpClient);
  readonly query = signal('');

  // Signal in, RxJS for time and cancellation, signal out.
  protected readonly results = toSignal(
    toObservable(this.query).pipe(
      debounceTime(20),
      distinctUntilChanged(),
      filter((q) => q.length > 1),
      switchMap((q) =>
        this.http.get<string[]>('/api/search', { params: { q } }).pipe(catchError(() => of<string[]>([]))),
      ),
    ),
    { initialValue: [] as string[] },
  );
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const fixture = TestBed.createComponent(Search);
const wait = () => new Promise((resolve) => setTimeout(resolve, 60));

for (const query of ['t', 'te', 'tea']) {
  fixture.componentInstance.query.set(query);
  TestBed.tick();
}
await wait();
const request = backend.expectOne((r) => r.url === '/api/search');
console.log(request.request.urlWithParams);
request.flush(['green tea', 'black tea']);
await fixture.whenStable();
console.log(html(fixture));
```

```text
/api/search?q=tea
<li>green tea</li><li>black tea</li>
```

## When to use and when not

| Task | Tool |
|---|---|
| Show a stream in a template | `toSignal` or `async` |
| Search with a pause and cancellation | `toObservable` with RxJS |
| Loading by an identifier | `httpResource`, `resource`, `rxResource` |
| A manual subscription in a component | `takeUntilDestroyed` |
| A simple derived value | `computed`, no RxJS |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | async, toSignal, takeUntilDestroyed |
| [2. Advanced theory](advanced.en.md) | toObservable, resource, rxResource |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 10-rxjs-in-angular level 5` |
| 6. Tests | not created yet — `/learn angular 10-rxjs-in-angular level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)
- [RxJS: patterns and pitfalls](../../../rxjs/modules/12-patterns-and-pitfalls/overview.en.md)
- [Angular change detection](../12-change-detection/overview.en.md)

---
title: "10 · RxJS in Angular: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS in Angular: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). From a signal to a stream, and data loading.

## toObservable

```ts
import { signal } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';

const query = signal('a');

const query$ = TestBed.runInInjectionContext(() => toObservable(query));
query$.subscribe((v) => console.log('got', v));

console.log('subscribed');
TestBed.tick();
query.set('b');
query.set('c'); // b is never seen
console.log('set twice');
TestBed.tick();
```

```text
subscribed
got a
set twice
got c
```

## A complete search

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

## Errors in toSignal

```ts
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { catchError, of, Subject } from 'rxjs';

const source$ = new Subject<string>();

TestBed.runInInjectionContext(() => {
  const raw = toSignal(source$);
  const safe = toSignal(source$.pipe(catchError(() => of('fallback'))));

  source$.error(new Error('offline'));
  console.log(safe());
  try {
    raw();
  } catch (e) {
    console.log('reading throws:', (e as Error).message);
  }
});
```

```text
fallback
reading throws: offline
```

A stream error is thrown when the signal is read. Handle it before `toSignal`.

## requireSync

```ts
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';

try {
  TestBed.runInInjectionContext(() => toSignal(new Subject<number>(), { requireSync: true }));
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}
```

```text
NG0601
```

## resource

```ts
import { ApplicationRef, resource, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const settle = () => TestBed.inject(ApplicationRef).whenStable();
const id = signal<number | undefined>(undefined);

const user = TestBed.runInInjectionContext(() =>
  resource({
    params: () => id(),
    loader: async ({ params, abortSignal }) => {
      abortSignal.addEventListener('abort', () => console.log('aborted', params));
      await new Promise((resolve) => setTimeout(resolve, 10));
      return `user ${params}`;
    },
    defaultValue: 'nobody',
  }),
);

TestBed.tick();
console.log(user.status(), user.value());

id.set(1);
TestBed.tick();
console.log(user.status(), user.value());
id.set(2); // the first load is no longer wanted
TestBed.tick();
await settle();
console.log(user.status(), user.value());

user.reload();
console.log(user.status(), user.value());
await settle();

user.set('edited locally');
console.log(user.status(), user.value());
```

```text
idle nobody
loading nobody
aborted 1
resolved user 2
reloading user 2
local edited locally
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)
- [RxJS: patterns and pitfalls](../../../rxjs/modules/12-patterns-and-pitfalls/overview.en.md)

## Sources

- [RxJS interop](https://angular.dev/ecosystem/rxjs-interop)
- [Output interop](https://angular.dev/ecosystem/rxjs-interop/output-interop)
- [takeUntilDestroyed](https://angular.dev/ecosystem/rxjs-interop/take-until-destroyed)
- [Resource](https://angular.dev/guide/signals/resource)

---
title: "Exercises: 07 · Subjects and sharing"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 07 · Subjects and sharing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. An event bus

**Task:** a typed bus: `emit` and subscribing by event type.

**Expected result:** Only `login ann` is received.

<details><summary>Hint</summary>

A `Subject` plus `filter`.

</details>

<details><summary>Solution</summary>

```ts
import { filter, Subject } from 'rxjs';

type Event = { type: 'login'; user: string } | { type: 'logout' };

const events = new Subject<Event>();
events
  .pipe(filter((e): e is Extract<Event, { type: 'login' }> => e.type === 'login'))
  .subscribe((e) => console.log(e.type, e.user));

events.next({ type: 'logout' });
events.next({ type: 'login', user: 'ann' });
```

```text
login ann
```

</details>

## 2. Caching a request

**Task:** three subscribers, one request.

**Expected result:** `request` once and `config` three times.

<details><summary>Hint</summary>

`shareReplay`.

</details>

<details><summary>Solution</summary>

```ts
import { defer, of, shareReplay } from 'rxjs';

const config$ = defer(() => {
  console.log('request');
  return of('config');
}).pipe(shareReplay({ bufferSize: 1, refCount: false }));

for (let i = 0; i < 3; i++) config$.subscribe((v) => console.log(v));
```

```text
request
config
config
config
```

</details>

## 3. A stateful counter

**Task:** a class with `increment`, `reset` and a read-only value stream.

**Expected result:** `0 1 2 0`.

<details><summary>Hint</summary>

A private `BehaviorSubject`.

</details>

<details><summary>Solution</summary>

```ts
import { BehaviorSubject } from 'rxjs';

class Counter {
  readonly #state = new BehaviorSubject(0);
  readonly value$ = this.#state.asObservable();

  increment(): void {
    this.#state.next(this.#state.value + 1);
  }

  reset(): void {
    this.#state.next(0);
  }
}

const counter = new Counter();
const seen: number[] = [];
counter.value$.subscribe((v) => seen.push(v));
counter.increment();
counter.increment();
counter.reset();
console.log(seen.join(' '));
```

```text
0 1 2 0
```

</details>

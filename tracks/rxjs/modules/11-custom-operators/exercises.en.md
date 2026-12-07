---
title: "Exercises: 11 · Custom operators and internals"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 11 · Custom operators and internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. A statistics operator

**Task:** `stats()` emits count, minimum and maximum on completion.

**Expected result:** `3 1 9`.

<details><summary>Hint</summary>

`reduce`.

</details>

<details><summary>Solution</summary>

```ts
import { from, type OperatorFunction, reduce } from 'rxjs';

type Stats = { count: number; min: number; max: number };

const stats = (): OperatorFunction<number, Stats> =>
  reduce((s: Stats, x: number) => ({ count: s.count + 1, min: Math.min(s.min, x), max: Math.max(s.max, x) }), {
    count: 0,
    min: Infinity,
    max: -Infinity,
  });

from([5, 1, 9])
  .pipe(stats())
  .subscribe((s) => console.log(s.count, s.min, s.max));
```

```text
3 1 9
```

</details>

## 2. Every Nth

**Task:** `every(n)` passes every nth value; two subscriptions count independently.

**Expected result:** `3,6` twice.

<details><summary>Hint</summary>

`filter` with its index.

</details>

<details><summary>Solution</summary>

```ts
import { filter, type MonoTypeOperatorFunction, range, toArray } from 'rxjs';

// The index argument of filter is already counted per subscription.
const every = <T>(n: number): MonoTypeOperatorFunction<T> => filter((_value, index) => (index + 1) % n === 0);

const result$ = range(1, 7).pipe(every(3), toArray());
result$.subscribe((v) => console.log(v.join()));
result$.subscribe((v) => console.log(v.join()));
```

```text
3,6
3,6
```

</details>

## 3. A source from callbacks

**Task:** wrap an `on`/`off` API in an `Observable` without leaking handlers.

**Expected result:** `a`, then `listeners: 0`.

<details><summary>Hint</summary>

Return a function calling `off`.

</details>

<details><summary>Solution</summary>

```ts
import { Observable } from 'rxjs';

class Emitter {
  readonly handlers = new Set<(v: string) => void>();
  on(h: (v: string) => void) {
    this.handlers.add(h);
  }
  off(h: (v: string) => void) {
    this.handlers.delete(h);
  }
  emit(v: string) {
    this.handlers.forEach((h) => h(v));
  }
}

const listen = (emitter: Emitter) =>
  new Observable<string>((subscriber) => {
    const handler = (v: string) => subscriber.next(v);
    emitter.on(handler);
    return () => emitter.off(handler);
  });

const emitter = new Emitter();
const subscription = listen(emitter).subscribe((v) => console.log(v));
emitter.emit('a');
subscription.unsubscribe();
emitter.emit('b');
console.log('listeners:', emitter.handlers.size);
```

```text
a
listeners: 0
```

</details>

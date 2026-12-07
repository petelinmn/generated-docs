---
title: "Exercises: 01 · Observables and subscriptions"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 01 · Observables and subscriptions

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Your own of

**Task:** write `fromArray` that emits the elements of an array and completes.

**Expected result:** `1 2 3 done`.

<details><summary>Hint</summary>

A loop and `complete` inside `new Observable`.

</details>

<details><summary>Solution</summary>

```ts
import { Observable } from 'rxjs';

function fromArray<T>(items: readonly T[]): Observable<T> {
  return new Observable<T>((subscriber) => {
    for (const item of items) {
      if (subscriber.closed) return;
      subscriber.next(item);
    }
    subscriber.complete();
  });
}

const seen: string[] = [];
fromArray([1, 2, 3]).subscribe({
  next: (v) => seen.push(String(v)),
  complete: () => seen.push('done'),
});
console.log(seen.join(' '));
```

```text
1 2 3 done
```

</details>

## 2. A stream from events

**Task:** wrap an `EventTarget` in an `Observable` that removes its listener correctly.

**Expected result:** One event received, the second one not.

<details><summary>Hint</summary>

`addEventListener`, and `removeEventListener` in the teardown.

</details>

<details><summary>Solution</summary>

```ts
import { Observable } from 'rxjs';

function listen(target: EventTarget, type: string): Observable<Event> {
  return new Observable<Event>((subscriber) => {
    const handler = (event: Event) => subscriber.next(event);
    target.addEventListener(type, handler);
    return () => target.removeEventListener(type, handler);
  });
}

const target = new EventTarget();
let received = 0;
const subscription = listen(target, 'ping').subscribe(() => (received += 1));
target.dispatchEvent(new Event('ping'));
subscription.unsubscribe();
target.dispatchEvent(new Event('ping'));
console.log('received', received);
```

```text
received 1
```

</details>

## 3. A cancellable timer

**Task:** write `after(ms)` that emits once after `ms` and clears the timer on unsubscribe.

**Expected result:** Only `fast`.

<details><summary>Hint</summary>

`setTimeout` and `clearTimeout`.

</details>

<details><summary>Solution</summary>

```ts
import { Observable } from 'rxjs';

function after(ms: number): Observable<void> {
  return new Observable<void>((subscriber) => {
    const id = setTimeout(() => {
      subscriber.next();
      subscriber.complete();
    }, ms);
    return () => clearTimeout(id);
  });
}

after(10).subscribe(() => console.log('fast'));
after(10_000).subscribe(() => console.log('slow')).unsubscribe();
```

```text
fast
```

</details>

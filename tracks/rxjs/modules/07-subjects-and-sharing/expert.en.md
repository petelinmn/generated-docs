---
title: "07 · Subjects and sharing: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Subjects and sharing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Manual connection, options and pitfalls.

## connectable

```ts
import { connectable, of, Subject } from 'rxjs';

const source$ = connectable(of(1, 2), { connector: () => new Subject<number>() });

source$.subscribe((v) => console.log('A', v));
source$.subscribe((v) => console.log('B', v));
console.log('connecting');
source$.connect();
```

```text
connecting
A 1
B 1
A 2
B 2
```

## A synchronous source and share

```ts
import { of, share } from 'rxjs';

const shared$ = of(1, 2).pipe(share());

// A synchronous source finishes before the second subscriber arrives.
shared$.subscribe((v) => console.log('A', v));
shared$.subscribe((v) => console.log('B', v));
```

```text
A 1
A 2
B 1
B 2
```

After completion `share` resets and `B` restarts the source. Nothing was shared.

## shareReplay and an error

```ts
import { defer, of, shareReplay, throwError } from 'rxjs';

let attempts = 0;
const request$ = defer(() => {
  attempts += 1;
  console.log('request', attempts);
  return attempts === 1 ? throwError(() => new Error('offline')) : of('data');
});
const cached$ = request$.pipe(shareReplay({ bufferSize: 1, refCount: false }));

const print = { next: (v: string) => console.log(v), error: (e: Error) => console.log('error:', e.message) };
cached$.subscribe(print);
cached$.subscribe(print); // the error is not cached
cached$.subscribe(print); // the success is
```

```text
request 1
error: offline
request 2
data
data
```

## A closed Subject

```ts
import { BehaviorSubject } from 'rxjs';

const subject = new BehaviorSubject(1);
const readOnly$ = subject.asObservable();

console.log('next' in subject, 'next' in readOnly$);
subject.unsubscribe();
try {
  subject.next(2);
} catch (e) {
  console.log((e as Error).name);
}
```

```text
true false
ObjectUnsubscribedError
```

## share reference

| `share` option | Default | Meaning |
|---|---|---|
| `connector` | `() => new Subject()` | which `Subject` hands out values |
| `resetOnError` | `true` | start over after an error |
| `resetOnComplete` | `true` | start over after completion |
| `resetOnRefCountZero` | `true` | unsubscribe from the source with no subscribers |

Each `reset…` accepts `true`, `false` or a function returning a signal stream for a delayed reset.

`shareReplay({ bufferSize, windowTime, refCount })` corresponds to `share` with a `ReplaySubject`, `resetOnError: true`, `resetOnComplete: false` and `resetOnRefCountZero: refCount`. With no arguments the buffer is unbounded and `refCount` is `false`.

The `multicast`, `publish`, `publishReplay` and `refCount` operators are deprecated: use `connectable`, `connect` and `share`.

> ⚠️ Check: The defaults and the deprecation list come from the documentation and the source; not every combination was run.

## Pitfalls

- `shareReplay(1)` over `interval` or a WebSocket keeps working after all subscribers leave.
- A `Subject` exposed to the outside lets anyone call `next`, `error` or `complete`.
- Subscribing to a `Subject` after `next` misses the value, a common cause of "the event never came".
- `Subject.error` makes it unusable: new subscribers get the same error.
- `share` inside a new `pipe` on every method call shares nothing: keep the result in a field.
- `source$.subscribe(subject)` forwards `error` and `complete` too.
- Mutating an object held by a `BehaviorSubject` without `next` notifies nobody.

> ⚠️ Check: These points follow from `Subject` semantics; they were not run separately here.

## Interview questions

<details><summary>1. How many times does a cold producer run for two subscriptions?</summary>

Twice.

→ [basics](basics.en.md#a-cold-source)

</details>

<details><summary>2. Does a new `Subject` subscriber get past values?</summary>

No.

→ [basics](basics.en.md#subject)

</details>

<details><summary>3. What does the `BehaviorSubject` constructor require?</summary>

An initial value.

→ [basics](basics.en.md#behaviorsubject)

</details>

<details><summary>4. Why `asObservable`?</summary>

To hide `next`.

→ [basics](basics.en.md#encapsulation)

</details>

<details><summary>5. What does a late `share` subscriber get?</summary>

New values only.

→ [advanced](advanced.en.md#share)

</details>

<details><summary>6. What does `share` do with no subscribers?</summary>

Unsubscribes from the source.

→ [advanced](advanced.en.md#when-the-last-subscriber-leaves)

</details>

<details><summary>7. What is the risk of `refCount: false` on an endless source?</summary>

A leak.

→ [advanced](advanced.en.md#sharereplay-without-refcount)

</details>

<details><summary>8. When does `connectable` start?</summary>

On `connect()`.

→ [expert](expert.en.md#connectable)

</details>

<details><summary>9. Why is `of(...).pipe(share())` not shared?</summary>

It completes before the second subscription.

→ [expert](expert.en.md#a-synchronous-source-and-share)

</details>

<details><summary>10. Does `shareReplay` cache an error?</summary>

No, the next subscriber retries.

→ [expert](expert.en.md#sharereplay-and-an-error)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)

## Sources

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)

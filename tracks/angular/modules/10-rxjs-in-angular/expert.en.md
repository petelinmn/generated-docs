---
title: "10 · RxJS in Angular: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS in Angular: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). rxResource, sharing and reference.

## rxResource

```ts
import { ApplicationRef, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { map, throwError, timer } from 'rxjs';

const settle = () => TestBed.inject(ApplicationRef).whenStable();
const id = signal(1);

const item = TestBed.runInInjectionContext(() =>
  rxResource({
    params: () => id(),
    stream: ({ params }) =>
      params > 0 ? timer(5).pipe(map(() => `item ${params}`)) : throwError(() => new Error('bad id')),
  }),
);

TestBed.tick();
await settle();
console.log(item.status(), item.value());

id.set(-1);
TestBed.tick();
await settle();
console.log(item.status(), item.hasValue(), item.error()?.message);
```

```text
resolved item 1
error false bad id
```

## One subscription for everyone

```ts
import { inject, Service } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { defer, of } from 'rxjs';

let subscriptions = 0;

@Service()
class Config {
  private readonly source$ = defer(() => {
    subscriptions += 1;
    return of('dark');
  });

  // One signal in the service, not one toSignal per consumer.
  readonly theme = toSignal(this.source$, { requireSync: true });
}

const a = TestBed.runInInjectionContext(() => inject(Config).theme());
const b = TestBed.runInInjectionContext(() => inject(Config).theme());
console.log(a, b, 'subscriptions:', subscriptions);
```

```text
dark dark subscriptions: 1
```

## Reference

| API | Package | Purpose |
|---|---|---|
| `toSignal` | `@angular/core/rxjs-interop` | stream to signal |
| `toObservable` | same | signal to stream |
| `takeUntilDestroyed` | same | unsubscribe on destroy |
| `outputFromObservable`, `outputToObservable` | same | component outputs |
| `rxResource` | same | a resource from an `Observable` |
| `resource` | `@angular/core` | a resource from a `Promise` |
| `httpResource` | `@angular/common/http` | a resource from HTTP |

| `toSignal` option | Meaning |
|---|---|
| `initialValue` | the value before the first emission |
| `requireSync` | the stream must emit immediately |
| `injector` | call outside a context |
| `manualCleanup` | do not unsubscribe automatically |
| `equal` | custom comparison |

| Resource `status` | When |
|---|---|
| `idle` | `params` returned `undefined` |
| `loading` | loading because parameters changed |
| `reloading` | after `reload()`, the value is kept |
| `resolved` | loaded |
| `error` | failed; reading `value()` throws |
| `local` | the value was set with `set` or `update` |

Besides `loader`, `resource` has `stream` for sources with several values. For component outputs see [module 04](../04-component-interaction/expert.en.md).

> ⚠️ Check: `injector`, `manualCleanup`, `equal`, the `stream` of `resource` and reading `value()` on error come from the documentation; they were not run here.

## Pitfalls

- `toSignal` in a method or `computed` creates a new subscription on every call.
- Two `async` on one cold stream mean two requests.
- `toObservable` does not emit every intermediate signal value.
- `takeUntilDestroyed()` without an argument works only in an injection context.
- An error without `catchError` surfaces when the signal is read, that is in the template.
- A signal read inside `loader` is not tracked: pass it through `params`.
- `resource` is for reading; perform writes with an ordinary call.

> ⚠️ Check: Repeated `toSignal` calls and reading a signal in `loader` were not run here.

## Interview questions

<details><summary>1. When does `toSignal` subscribe?</summary>

Immediately.

→ [basics](basics.en.md#tosignal)

</details>

<details><summary>2. What is the signal before the first value?</summary>

`undefined` or `initialValue`.

→ [basics](basics.en.md#the-initial-value)

</details>

<details><summary>3. How many subscriptions do two `async` make?</summary>

Two.

→ [basics](basics.en.md#async-in-a-template)

</details>

<details><summary>4. When does `takeUntilDestroyed` unsubscribe?</summary>

On destroy.

→ [basics](basics.en.md#takeuntildestroyed)

</details>

<details><summary>5. Does a `toObservable` subscriber see every value?</summary>

No.

→ [advanced](advanced.en.md#toobservable)

</details>

<details><summary>6. Where does a stream error surface?</summary>

On reading the signal.

→ [advanced](advanced.en.md#errors-in-tosignal)

</details>

<details><summary>7. What does `requireSync` demand?</summary>

A synchronous emission.

→ [advanced](advanced.en.md#requiresync)

</details>

<details><summary>8. What does `abortSignal` do?</summary>

Signals that the load was cancelled.

→ [advanced](advanced.en.md#resource)

</details>

<details><summary>9. How does `rxResource` differ?</summary>

Its `stream` returns an `Observable`.

→ [expert](expert.en.md#rxresource)

</details>

<details><summary>10. Where to create a shared signal from a stream?</summary>

In a service.

→ [expert](expert.en.md#one-subscription-for-everyone)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)
- [RxJS: patterns and pitfalls](../../../rxjs/modules/12-patterns-and-pitfalls/overview.en.md)

## Sources

- [RxJS interop](https://angular.dev/ecosystem/rxjs-interop)
- [Output interop](https://angular.dev/ecosystem/rxjs-interop/output-interop)
- [takeUntilDestroyed](https://angular.dev/ecosystem/rxjs-interop/take-until-destroyed)
- [Resource](https://angular.dev/guide/signals/resource)

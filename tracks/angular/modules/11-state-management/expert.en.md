---
title: "11 · State management: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · State management: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Custom store features, testing and choosing an approach.

## A custom store feature

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  patchState, signalStore, signalStoreFeature, withComputed, withMethods, withState,
} from '@ngrx/signals';

function withRequestStatus() {
  return signalStoreFeature(
    withState({ pending: false, error: null as string | null }),
    withComputed(({ pending, error }) => ({ ok: computed(() => !pending() && error() === null) })),
  );
}

const OrdersStore = signalStore(
  { providedIn: 'root' },
  withRequestStatus(),
  withMethods((store) => ({
    start: () => patchState(store, { pending: true, error: null }),
    fail: (error: string) => patchState(store, { pending: false, error }),
  })),
);

const store = TestBed.inject(OrdersStore);
console.log(store.ok());
store.start();
console.log(store.ok(), store.pending());
store.fail('timeout');
console.log(store.ok(), store.error());
```

```text
true
false true
false timeout
```

## signalState

```ts
import { signalState, patchState } from '@ngrx/signals';

const state = signalState({ filter: { text: '', done: false } });

console.log(state.filter.text() === '', state.filter.done());
patchState(state, ({ filter }) => ({ filter: { ...filter, done: true } }));
console.log(JSON.stringify(state()));
```

```text
true false
{"filter":{"text":"","done":true}}
```

## Testing

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withState } from '@ngrx/signals';
import { unprotected } from '@ngrx/signals/testing';

const CounterStore = signalStore(
  { providedIn: 'root' },
  withState({ count: 1 }),
  withComputed(({ count }) => ({ double: computed(() => count() * 2) })),
);

const store = TestBed.inject(CounterStore);
patchState(unprotected(store), { count: 21 }); // only in tests
console.log(store.double());
```

```text
42
```

## SignalStore reference

| Part | Purpose |
|---|---|
| `withState` | state |
| `withComputed` | derivations |
| `withProps` | other members, such as dependencies |
| `withMethods` | methods |
| `withHooks` | `onInit`, `onDestroy` |
| `withLinkedState` | state recomputed from a source |
| `withEntities` | a collection keyed by id |
| `signalStoreFeature`, `withFeature` | reuse |
| `patchState`, `getState`, `watchState` | writing, a snapshot, watching |
| `rxMethod`, `signalMethod` | reacting to values and signals |
| `{ providedIn: 'root' }` | one per application |
| `{ protectedState }` | no outside writes, on by default |

| Entity updater | If it already exists |
|---|---|
| `addEntity`, `addEntities` | keeps the old one |
| `setEntity`, `setEntities` | replaces it |
| `updateEntity` | changes the given fields |
| `upsertEntity` | merges with the old one |
| `removeEntity`, `removeAllEntities` | removes |

> ⚠️ Check: `withLinkedState`, `withFeature`, `watchState`, `signalMethod`, `upsertEntity` and `removeAllEntities` are named from the package typings; they were not run here.

## Pitfalls

- A copy of an object in a separate signal drifts from the original.
- A value read before `await` is stale by the time of writing.
- Mutating an array in state notifies nobody.
- A root store lives as long as the application: reset it when the user signs out.
- A store in component `providers` is invisible to siblings.
- A global store for everything couples parts of the application.
- Server data in a store has to be refreshed somewhere: decide when it goes stale.

> ⚠️ Check: Reset on sign-out, coupling and staleness are design considerations; they were not run here.

## Interview questions

<details><summary>1. Where to keep state one component needs?</summary>

In that component.

→ [basics](basics.en.md#in-a-component)

</details>

<details><summary>2. Why a private writable signal?</summary>

So changes go through methods.

→ [basics](basics.en.md#in-a-service)

</details>

<details><summary>3. Store the object or its `id`?</summary>

The `id`, and derive the object.

→ [basics](basics.en.md#do-not-duplicate-data)

</details>

<details><summary>4. What changes SignalStore state?</summary>

`patchState`.

→ [basics](basics.en.md#a-first-signalstore)

</details>

<details><summary>5. May `patchState` be called from outside?</summary>

Not by default.

→ [advanced](advanced.en.md#state-is-protected)

</details>

<details><summary>6. How to read a nested field?</summary>

`store.user.theme()`.

→ [advanced](advanced.en.md#nested-signals-and-a-store-per-component)

</details>

<details><summary>7. Does `addEntities` replace an existing record?</summary>

No.

→ [advanced](advanced.en.md#entities)

</details>

<details><summary>8. Where does `catchError` go in `rxMethod`?</summary>

Inside `switchMap`.

→ [advanced](advanced.en.md#rxmethod)

</details>

<details><summary>9. How to reuse part of a store?</summary>

`signalStoreFeature`.

→ [expert](expert.en.md#a-custom-store-feature)

</details>

<details><summary>10. How to write state in a test?</summary>

`unprotected`.

→ [expert](expert.en.md#testing)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [Context and reducers in React](../../../react/modules/08-context-and-reducers/overview.en.md)

## Sources

- [SignalStore](https://ngrx.io/guide/signals/signal-store)
- [NgRx source](https://github.com/ngrx/platform/tree/main/modules/signals)
- [Signals](https://angular.dev/guide/signals)

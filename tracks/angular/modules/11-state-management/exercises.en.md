---
title: "Exercises: 11 · State management"
lang: en
track: angular
kind: module
doc: exercises
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 11 · State management

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in Node.js.

## 1. A theme store

**Task:** a service with a theme and a toggle; read-only outside.

**Expected result:** `light dark`.

<details><summary>Hint</summary>

`asReadonly`.

</details>

<details><summary>Solution</summary>

```ts
import { Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class ThemeStore {
  private readonly value = signal<'light' | 'dark'>('light');
  readonly theme = this.value.asReadonly();

  toggle(): void {
    this.value.update((t) => (t === 'light' ? 'dark' : 'light'));
  }
}

const store = TestBed.inject(ThemeStore);
const before = store.theme();
store.toggle();
console.log(before, store.theme());
```

```text
light dark
```

</details>

## 2. A SignalStore counter

**Task:** `increment`, `reset` and a computed `even`.

**Expected result:** `1 false`, `0 true`.

<details><summary>Hint</summary>

`withComputed` and `withMethods`.

</details>

<details><summary>Solution</summary>

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';

const CounterStore = signalStore(
  { providedIn: 'root' },
  withState({ count: 0 }),
  withComputed(({ count }) => ({ even: computed(() => count() % 2 === 0) })),
  withMethods((store) => ({
    increment: () => patchState(store, ({ count }) => ({ count: count + 1 })),
    reset: () => patchState(store, { count: 0 }),
  })),
);

const store = TestBed.inject(CounterStore);
store.increment();
console.log(store.count(), store.even());
store.reset();
console.log(store.count(), store.even());
```

```text
1 false
0 true
```

</details>

## 3. A selected entity

**Task:** `withEntities`, a selected id and a computed object.

**Expected result:** `Bob`, then `none`.

<details><summary>Hint</summary>

`entityMap()[id]`.

</details>

<details><summary>Solution</summary>

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { removeEntity, setAllEntities, withEntities } from '@ngrx/signals/entities';

type User = { id: number; name: string };

const Store = signalStore(
  { providedIn: 'root' },
  withEntities<User>(),
  withState({ selectedId: 0 }),
  withComputed(({ entityMap, selectedId }) => ({ selected: computed(() => entityMap()[selectedId()]) })),
  withMethods((store) => ({
    load: (users: User[]) => patchState(store, setAllEntities(users)),
    select: (selectedId: number) => patchState(store, { selectedId }),
    remove: (id: number) => patchState(store, removeEntity(id)),
  })),
);

const store = TestBed.inject(Store);
store.load([{ id: 1, name: 'Ann' }, { id: 2, name: 'Bob' }]);
store.select(2);
console.log(store.selected()?.name ?? 'none');
store.remove(2);
console.log(store.selected()?.name ?? 'none');
```

```text
Bob
none
```

</details>

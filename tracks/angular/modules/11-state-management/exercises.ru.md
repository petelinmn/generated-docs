---
title: "Упражнения: 11 · Управление состоянием"
lang: ru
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

# Упражнения: 11 · Управление состоянием

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в Node.js.

## 1. Стор темы

**Задача:** сервис с темой и методом переключения; наружу — только чтение.

**Ожидаемый результат:** `light dark`.

<details><summary>Подсказка</summary>

`asReadonly`.

</details>

<details><summary>Решение</summary>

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

## 2. Счётчик на SignalStore

**Задача:** `increment`, `reset` и вычисляемое `even`.

**Ожидаемый результат:** `1 false`, `0 true`.

<details><summary>Подсказка</summary>

`withComputed` и `withMethods`.

</details>

<details><summary>Решение</summary>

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

## 3. Выбранная сущность

**Задача:** `withEntities`, идентификатор выбранной и вычисляемый объект.

**Ожидаемый результат:** `Bob`, затем `none`.

<details><summary>Подсказка</summary>

`entityMap()[id]`.

</details>

<details><summary>Решение</summary>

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

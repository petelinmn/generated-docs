---
title: "11 · State management"
lang: en
track: angular
kind: module
doc: overview
slug: 11-state-management
part: 2
levels: [1, 2, 3, 4]
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · State management

🌐 [Русский](overview.ru.md) · **English**

> State belongs as close as possible to its user: in a component, then in a service, and only then in a dedicated library. NgRx SignalStore provides a ready structure for it on top of signals.

## In short

The examples ran on Angular 22.3.2 with `@ngrx/signals` 22.0.1.

## Key ideas

- Start with a signal in the component.
- Shared state goes into a service with methods.
- Compute derived values instead of storing them.
- A SignalStore is assembled from `with…` functions.
- By default state cannot be changed from outside the store.

## Minimal example

```ts
import { computed, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Item = { id: number; name: string; price: number };

@Service()
class CartStore {
  private readonly state = signal<{ items: readonly Item[] }>({ items: [] });

  readonly items = computed(() => this.state().items);
  readonly total = computed(() => this.items().reduce((sum, i) => sum + i.price, 0));

  add(item: Item): void {
    this.state.update((s) => ({ ...s, items: [...s.items, item] }));
  }

  remove(id: number): void {
    this.state.update((s) => ({ ...s, items: s.items.filter((i) => i.id !== id) }));
  }
}

const cart = TestBed.inject(CartStore);
cart.add({ id: 1, name: 'tea', price: 3 });
cart.add({ id: 2, name: 'jam', price: 4 });
console.log(cart.items().length, cart.total());
cart.remove(1);
console.log(cart.items().map((i) => i.name).join(), cart.total());
```

```text
2 7
jam 4
```

## When to use and when not

| State | Where it lives |
|---|---|
| Is a panel open, the selected tab | the component |
| The cart, the user | a service |
| Filters and page shared by link | the URL |
| Server data | `httpResource` or a store |
| Many similar stores, entities, shared techniques | NgRx SignalStore |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | state in components and services |
| [2. Advanced theory](advanced.en.md) | NgRx SignalStore, entities, testing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 11-state-management level 5` |
| 6. Tests | not created yet — `/learn angular 11-state-management level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [Context and reducers in React](../../../react/modules/08-context-and-reducers/overview.en.md)
- [Angular architecture](../19-architecture/overview.en.md)

---
title: "11 · State management: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · State management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

State without libraries and a first store.

## In a component

```ts
import { Component, computed, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-pager',
  template: `<button (click)="page.set(page() + 1)">next</button> {{ label() }}`,
})
class Pager {
  protected readonly page = signal(1); // nobody else needs this
  protected readonly label = computed(() => `page ${this.page()}`);
}

const fixture = await render(Pager);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<button>next</button> page 2
```

## In a service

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

The writable signal is private: state changes only through methods.

## Do not duplicate data

```ts
import { computed, linkedSignal, signal } from '@angular/core';

const products = signal([{ id: 1, name: 'tea' }, { id: 2, name: 'jam' }]);

// Store the id, derive the object: there is only one copy of the data.
const selectedId = signal(1);
const selected = computed(() => products().find((p) => p.id === selectedId()));

console.log(selected()?.name);
products.update((list) => list.map((p) => (p.id === 1 ? { ...p, name: 'green tea' } : p)));
console.log(selected()?.name);

// A draft that resets when another product is selected.
const draft = linkedSignal(() => selected()?.name ?? '');
draft.set('edited');
console.log(draft(), '|', selected()?.name);
selectedId.set(2);
console.log(draft());
```

```text
tea
green tea
edited | green tea
jam
```

## A first SignalStore

Install the package with `npm install @ngrx/signals`.

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';

type State = { todos: readonly string[]; filter: string };
const initial: State = { todos: [], filter: '' };

const TodoStore = signalStore(
  { providedIn: 'root' },
  withState(initial),
  withComputed(({ todos, filter }) => ({
    visible: computed(() => todos().filter((t) => t.includes(filter()))),
  })),
  withMethods((store) => ({
    add(todo: string): void {
      patchState(store, (state) => ({ todos: [...state.todos, todo] }));
    },
    search(filter: string): void {
      patchState(store, { filter });
    },
  })),
);

const store = TestBed.inject(TodoStore);
store.add('buy tea');
store.add('call Ann');
console.log(store.todos().length, store.visible().join());
store.search('tea');
console.log(store.visible().join());
```

```text
2 buy tea,call Ann
buy tea
```

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [Context and reducers in React](../../../react/modules/08-context-and-reducers/overview.en.md)

## Sources

- [SignalStore](https://ngrx.io/guide/signals/signal-store)
- [NgRx source](https://github.com/ngrx/platform/tree/main/modules/signals)
- [Signals](https://angular.dev/guide/signals)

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
updated: 2026-12-24
---

# 11 · State management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 05](../05-dependency-injection/basics.en.md) a service was shared between components and in [module 03](../03-signals/basics.en.md) state lived in signals. Now the question is wider: where to keep state so that the application does not get tangled. By the end of the module the reader can:

- choose a place for state: a component, a service or a store;
- build a store on signals with closed writes and not duplicate data;
- describe a simple store with `signalStore` from `@ngrx/signals`.

## The model: whose pantry is it

**State** is the data on which the look of the application depends: the cart, the current user, filters. The rule is one: state lives as close as possible to those who use it and each value has one owner. The page number in pagination is needed by one component, so let it lie in it. The cart is read by the header and the catalog, so a service is needed. Complex logic with several fields and computed values is arranged as a **store**: state, derived values and mutating methods lie in one place and writing is closed from outside.

```mermaid
flowchart TD
  L["local: signal in a component"] --> S["shared: signal in a service"]
  S --> T["store: SignalStore with state, computed, methods"]
  T -.-> C1["CartBadge reads"]
  T -.-> C2["Catalog calls add / remove"]
```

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

## A scenario: the shop's shared cart

Two distant components read and change the cart: the catalog adds products and the badge in the header shows the quantity and the total. The state lives in one `SignalStore` from `@ngrx/signals`: state fields, computed values and mutating methods are declared together.

```ts
import { Component, computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { render, html } from './harness';

type Item = { id: number; title: string; price: number; qty: number };

// One store for the whole cart: state, derived values and the only ways to change it
const CartStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as readonly Item[] }),
  withComputed(({ items }) => ({
    count: computed(() => items().reduce((n, i) => n + i.qty, 0)),
    total: computed(() => items().reduce((sum, i) => sum + i.price * i.qty, 0)),
  })),
  withMethods((store) => ({
    add(item: Omit<Item, 'qty'>): void {
      patchState(store, (s) => {
        const found = s.items.find((i) => i.id === item.id);
        return {
          items: found
            ? s.items.map((i) => (i.id === item.id ? { ...i, qty: i.qty + 1 } : i))
            : [...s.items, { ...item, qty: 1 }],
        };
      });
    },
    remove(id: number): void {
      patchState(store, (s) => ({ items: s.items.filter((i) => i.id !== id) }));
    },
  })),
);

@Component({ selector: 'app-cart-badge', template: `<b>{{ cart.count() }} pcs, {{ cart.total() }} $</b>` })
class CartBadge {
  protected readonly cart = inject(CartStore);
}

@Component({
  selector: 'app-catalog',
  template: `
    <button (click)="cart.add({ id: 1, title: 'Tea', price: 5 })">Tea</button>
    <button (click)="cart.add({ id: 2, title: 'Jam', price: 8 })">Jam</button>
    <button (click)="cart.remove(1)">Drop tea</button>
  `,
})
class Catalog {
  protected readonly cart = inject(CartStore);
}

@Component({ selector: 'app-root', imports: [CartBadge, Catalog], template: `<app-cart-badge /><app-catalog />` })
class App {}

const fixture = await render(App);
const [tea, jam, drop] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
const badge = () => (fixture.nativeElement as HTMLElement).querySelector('b')!.textContent;

console.log('0.', badge());
for (const [label, button] of [['tea', tea], ['tea', tea], ['jam', jam], ['drop tea', drop]] as const) {
  button.click();
  await fixture.whenStable();
  console.log(`${label}:`, badge());
}
const store = fixture.debugElement.injector.get(CartStore);
console.log(JSON.stringify(store.items()));

```

```text
0. 0 pcs, 0 $
tea: 1 pcs, 5 $
tea: 2 pcs, 10 $
jam: 3 pcs, 18 $
drop tea: 1 pcs, 8 $
[{"id":2,"title":"Jam","price":8,"qty":1}]
```

### Walkthrough

- The initial state is empty: `0 pcs, 0 $`.
- Two clicks on “Tea” did not add a second row but increased `qty`: the `add` method finds the item and replaces it with a copy so after two clicks `2 pcs, 10 $`.
- “Jam” added a new row (`3 pcs, 18 $`) and “Drop tea” removed a row entirely (`1 pcs, 8 $`).
- The components exchange data through the store without knowing about each other; `patchState` is the only way to write so all changes pass through the `add` and `remove` methods.
- The last line shows the final state: an array with one `Jam` item.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the state of one component (page number, whether a panel is open) | a `signal` in the component | a service |
| cart, user, settings for several components | a service with signals | local copies and passing by inputs |
| complex state with several fields, derived values, change rules | `signalStore` | a scatter of independent signals |
| the selected element of a list | store the `id` and compute the object (`computed`) | a copy of the object: it goes stale |
| state of the address (filters, tabs) | route parameters ([module 07](../07-routing/basics.en.md)) | a service |

Comparison with analogues: A service with signals is enough for most applications; `SignalStore` adds a uniform look and extensions. The old NgRx Store with actions and reducers is needed for a strict event history and large teams (see the [advanced theory](advanced.en.md)). In [React](../../../react/modules/08-context-and-reducers/basics.en.md) a similar task is solved by context and a reducer and in [Blazor](../../../blazor/overview.en.md) by cascading parameters and services.

## Try it yourself

1. What does the badge show after the scenario if “Jam” is clicked once more instead of “Drop tea”?
2. Why store `selectedId` in state and not a copy of the selected object?
3. What changes if the writable state signal is made open (`public`)?

<details>
<summary>Answers</summary>

1. `4 pcs, 26 $`: after two teas (10 $) and two jams (16 $) the cart has 4 pieces and 26 $.
2. An object in a list is replaced by a copy on update; a copy elsewhere stays old. The identifier is unchanged and the object is computed from it out of the current list (see “Do not duplicate data”).
3. Any component could write to the state bypassing the methods and the change rules (for example merging equal items) would stop being the only path.

</details>

## Summary

- State is kept as close as possible to those who use it: a component, then a service, then a store.
- The writable signal is closed and reading and mutating methods are exposed.
- Data is not duplicated: the `id` is stored and the object computed with `computed`.
- `signalStore` combines `withState`, `withComputed` and `withMethods`; writing goes through `patchState`.
- State is updated with a new object and not a mutation in place.

**Next:** state and templates are connected through change detection. When exactly a template updates and how not to spend time on it is in [module 12](../12-change-detection/basics.en.md).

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

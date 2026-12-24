---
title: "19 · Application architecture: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 19 · Application architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules gave one tool at a time: components, services, routes, requests. When there are hundreds of files, rules are needed for what lies where and who is responsible for what. By the end of the module the reader can:

- lay out an application in feature folders and not by file types;
- divide a feature into roles: data access, state, container, presentation;
- follow the class style rules of the official style guide.

## The model: workshops in a factory

The application is a factory and a **feature** is a workshop: “Orders”, “Cart”, “Profile”. Everything the workshop needs lies in its folder: pages, components, the store, data access, tests. What is common to several workshops (a button, a date format) lies in `shared/`. Inside a workshop each class has one role: **data access** (api) knows the addresses and request formats; the **store** keeps state and rules; a **presentational component** accepts data through inputs and sends events; a **container** connects the store with the presentation. Dependencies go one way: view ← container ← store ← api.

```mermaid
flowchart LR
  P["OrderList (presentational)"] -- "event pay" --> C["OrdersPage (container)"]
  C -- "inputs" --> P
  C --> S["OrdersStore (state, rules)"]
  S --> A["OrdersApi (HTTP)"]
  A --> N["server"]
```

## Feature folders

```text
src/app/
├── app.ts, app.config.ts, app.routes.ts
├── cart/
│   ├── cart-page.ts
│   ├── cart-store.ts
│   └── cart-store.spec.ts
├── orders/
└── shared/
```

A file is named after its main identifier with hyphens (`cart-store.ts`), and its test sits next to it. The style guide advises against `components` and `services` folders and `utils.ts` files.

## Presentation and wiring

```ts
import { Component, computed, inject, input, output, Service, signal } from '@angular/core';
import { render } from './harness';

type Task = { id: number; title: string; done: boolean };

@Service()
class Tasks {
  private readonly list = signal<readonly Task[]>([{ id: 1, title: 'write', done: false }]);
  readonly all = this.list.asReadonly();
  readonly left = computed(() => this.list().filter((t) => !t.done).length);
  complete(id: number): void {
    this.list.update((l) => l.map((t) => (t.id === id ? { ...t, done: true } : t)));
  }
}

// Presentational: inputs in, events out, no services.
@Component({
  selector: 'app-task-list',
  template: `@for (t of tasks(); track t.id) {
    <button (click)="done.emit(t.id)">{{ t.title }}{{ t.done ? ' ✓' : '' }}</button>
  }`,
})
class TaskList {
  readonly tasks = input.required<readonly Task[]>();
  readonly done = output<number>();
}

// Container: connects the view to the state.
@Component({
  selector: 'app-tasks-page',
  imports: [TaskList],
  template: `<p>left: {{ store.left() }}</p><app-task-list [tasks]="store.all()" (done)="store.complete($event)" />`,
})
class TasksPage {
  protected readonly store = inject(Tasks);
}

const fixture = await render(TasksPage);
const el = fixture.nativeElement as HTMLElement;
console.log(el.textContent!.trim());
el.querySelector('button')!.click();
await fixture.whenStable();
console.log(el.textContent!.trim());
```

```text
left: 1write
left: 0write ✓
```

## Rules for classes

| Style guide rule | Why |
|---|---|
| `inject()` over constructor parameters | readability and types |
| inputs, outputs, queries and dependencies at the top | the shape is visible |
| `protected` for template-only members | public means API |
| `readonly` for `input`, `output`, queries | they are not reassigned |
| name handlers by action: `save()`, not `onClick()` | the template reads well |
| `[class.x]` over `NgClass` | simpler and cheaper |

## A scenario: the “Orders” feature in four files

The “Orders” feature is divided into roles: `OrdersApi` knows the request addresses, `OrdersStore` keeps state and rules, `OrderList` only displays data and `OrdersPage` connects the store with the view. The `---` comments mark the files of the `orders/` folder. The server is replaced by `HttpTestingController`.

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, Service, computed, inject, input, output, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// --- orders/order.ts: the data type of the feature
type Order = { id: number; title: string; paid: boolean };

// --- orders/orders-api.ts: the only place that knows the URL
@Service()
class OrdersApi {
  private readonly http = inject(HttpClient);
  load = () => this.http.get<Order[]>('/api/orders');
  pay = (id: number) => this.http.post<Order>(`/api/orders/${id}/pay`, {});
}

// --- orders/orders-store.ts: state and rules of the feature
@Service()
class OrdersStore {
  private readonly api = inject(OrdersApi);
  private readonly list = signal<readonly Order[]>([]);
  readonly orders = this.list.asReadonly();
  readonly unpaid = computed(() => this.list().filter((o) => !o.paid).length);

  refresh(): void {
    this.api.load().subscribe((orders) => this.list.set(orders));
  }
  pay(id: number): void {
    this.api.pay(id).subscribe((paid) => this.list.update((l) => l.map((o) => (o.id === id ? paid : o))));
  }
}

// --- orders/order-list.ts: presentational, knows nothing about the store or HTTP
@Component({
  selector: 'app-order-list',
  template: `@for (o of orders(); track o.id) {
    <button (click)="pay.emit(o.id)">{{ o.title }}{{ o.paid ? ' (paid)' : '' }}</button>
  }`,
})
class OrderList {
  readonly orders = input.required<readonly Order[]>();
  readonly pay = output<number>();
}

// --- orders/orders-page.ts: container, connects the store with the view
@Component({
  selector: 'app-orders-page',
  imports: [OrderList],
  template: `<p>unpaid: {{ store.unpaid() }}</p><app-order-list [orders]="store.orders()" (pay)="store.pay($event)" />`,
})
class OrdersPage {
  protected readonly store = inject(OrdersStore);
  constructor() { this.store.refresh(); }
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);

const fixture = await render(OrdersPage);
backend.expectOne('/api/orders').flush([{ id: 1, title: 'Tea', paid: false }, { id: 2, title: 'Jam', paid: false }]);
await fixture.whenStable();
console.log('1.', html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
backend.expectOne('/api/orders/1/pay').flush({ id: 1, title: 'Tea', paid: true });
await fixture.whenStable();
console.log('2.', html(fixture));

```

```text
1. <p>unpaid: 2</p><app-order-list><button>Tea</button><button>Jam</button></app-order-list>
2. <p>unpaid: 1</p><app-order-list><button>Tea (paid)</button><button>Jam</button></app-order-list>
```

### Walkthrough

- On creation the page called `store.refresh()`; the `GET /api/orders` request went out, the answer put two orders into the store and the view showed `unpaid: 2` and two buttons.
- The click on “Tea” went through the chain “view → `pay` event → page → `store.pay` → `api.pay`”; the answer to `POST /api/orders/1/pay` replaced the order in the list and the counter became `unpaid: 1`.
- `OrderList` knows neither about `OrdersStore` nor about `HttpClient`: it accepts an input and emits an event so it is tested by passing an array, without a server or a store.
- A change of the address format affects only `OrdersApi` and of the calculation rules only `OrdersStore`: each file has one reason to change.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an application of several areas and a team | feature folders and a shared `shared/` | folders `components/`, `services/`: related files are scattered |
| a reusable view (a table, a card) | a presentational component: inputs and outputs | a component that goes to the server itself |
| logic needed by several pages of one feature | a store or a service of the feature | fields in a component and copying |
| code needed by all features (a date format) | `shared/` | in one of the features |
| a small application of two pages | one level of folders | splitting into layers “for growth” |

Comparison with analogues: The split into “smart” containers and “dumb” presentations is familiar from [React](../../../react/modules/08-context-and-reducers/basics.en.md); the principles of dependencies and testability are in the [design modules](../../../software-design/modules/14-designing-for-testability/basics.en.md) and [dependency injection](../../../software-design/modules/07-dependency-injection/basics.en.md). For the largest systems the structure is reinforced with boundaries between features (see the [advanced theory](advanced.en.md)).

## Try it yourself

1. Which files change if the server changes the address `/api/orders` to `/api/v2/orders`?
2. Why is `OrderList` easier to check than `OrdersPage`?
3. Where in this structure does a date formatting function needed by both “Orders” and “Cart” go?

<details>
<summary>Answers</summary>

1. Only `OrdersApi`: only it knows the address and the other roles get data through its methods.
2. `OrderList` has only inputs and outputs: a test passes an array and checks the event; `OrdersPage` needs a store and requests.
3. In `shared/`: what is common to several features; features do not depend on each other.

</details>

## Summary

- Folders by feature: everything about “Orders” is together; common code goes in `shared/`.
- Roles in a feature: api, store, container, presentation; dependencies go one way.
- A presentational component knows only inputs and outputs so it is easy to check and reuse.
- Class style rules: `inject()`, `protected` for template members, `readonly` for inputs and outputs.
- A file is named after its main identifier with hyphens and its test sits next to it.

**Next:** what remains is a look under the hood: how the compiler turns templates into code and how to update a project between versions is in [module 20](../20-internals-and-migration/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [11 · State management](../../modules/11-state-management/overview.en.md)
- [17 · Dynamic components and DI](../../modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)

---
title: "05 · Dependency injection: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 05 · Dependency injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 04](../04-component-interaction/basics.en.md) data flowed from the parent to the child. When components need shared state or logic a chain of inputs and outputs is awkward. By the end of the module the reader can:

- declare a service and get it with `inject`;
- understand where an instance comes from and when it is shared and when its own;
- replace a dependency in a test.

## The model: a tool store

A **dependency** is an object a class needs to work: a cart store, a server client. Instead of creating it itself the class asks the **injector**, the “store”: `inject(Cart)`. The store knows how to create the object and hands the same instance to everyone who asks. A **provider** is an instruction for the store: “on a request for `Cart` create such an object”. Stores are nested: a component asks its own store, then the parent's and so on up to the root.

```mermaid
flowchart BT
  C["Draft: providers [OrderService]"] --> R["root injector: OrderService, TAX_RATE"]
  H["Header"] --> R
  P["Product"] --> R
```

## A service

```ts
import { Component, computed, inject, Service, signal } from '@angular/core';
import { render, html } from './harness';

@Service()
class Cart {
  private readonly items = signal<string[]>([]);
  readonly count = computed(() => this.items().length);

  add(item: string): void {
    this.items.update((items) => [...items, item]);
  }
}

@Component({ selector: 'app-badge', template: `<b>{{ cart.count() }}</b>` })
class Badge {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-product', template: `<button (click)="cart.add('tea')">Buy</button>` })
class Product {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-root', imports: [Badge, Product], template: `<app-badge /><app-product />` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-badge><b>0</b></app-badge><app-product><button>Buy</button></app-product>
<app-badge><b>1</b></app-badge><app-product><button>Buy</button></app-product>
```

Both components received the same object.

## Service and Injectable

```ts
import { Injectable, inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Clock {
  now = () => '10:00';
}

@Injectable({ providedIn: 'root' }) // the older, longer form
class Greeter {
  private readonly clock = inject(Clock);
  greet = () => `Hello at ${this.clock.now()}`;
}

console.log(TestBed.inject(Greeter).greet());
console.log(TestBed.inject(Greeter) === TestBed.inject(Greeter));
```

```text
Hello at 10:00
true
```

`@Service()` is shorthand for `@Injectable({ providedIn: 'root' })`. Dependencies must be taken with `inject`:

```ts
import { Service } from '@angular/core';

@Service()
export class Clock {}

@Service()
export class Greeter {
  constructor(private readonly clock: Clock) {}
}
```

```text
main.ts:7:14 - error NG2028: @Service class cannot use constructor dependency injection. Use the `inject` function instead.

7 export class Greeter {
               ~~~~~~~
```

## A missing provider

```ts
import { Injectable } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Injectable() // no providedIn and not listed anywhere
class Orphan {}

try {
  TestBed.inject(Orphan);
} catch (e) {
  console.log((e as Error).message.split('.')[0]);
}
```

```text
NG0201: No provider found for `Orphan`
```

## Where inject may be called

```ts
import { Component, inject, Service } from '@angular/core';
import { render } from './harness';

@Service()
class Api {
  load = () => 'data';
}

@Component({ selector: 'app-root', template: `<button (click)="onClick()">go</button>` })
class App {
  private readonly api = inject(Api); // right: field initialiser

  protected onClick(): void {
    try {
      inject(Api); // wrong: the context is gone
    } catch (e) {
      console.log((e as Error).message.split(':')[0]);
    }
    console.log(this.api.load());
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
```

```text
NG0203
data
```

A context exists in a constructor, a field initialiser, a provider or token factory, and in router guards and resolvers.

## Replacing in tests

```ts
import { Component, inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Service()
class Weather {
  today(): string {
    throw new Error('real network call');
  }
}

@Component({ selector: 'app-root', template: `{{ today }}` })
class App {
  protected readonly today = inject(Weather).today();
}

TestBed.configureTestingModule({
  providers: [{ provide: Weather, useValue: { today: () => 'sunny' } }],
});
const fixture = TestBed.createComponent(App);
await fixture.whenStable();
console.log(html(fixture));
```

```text
sunny
```

## A scenario: an order service and a tax rate

`OrderService` keeps the order lines and computes the total with tax. The tax is a plain number without a class so it gets an `InjectionToken`. `Header` and `Product` take one shared service while `Draft` declares `providers: [OrderService]` and gets its own instance.

```ts
import { Component, InjectionToken, inject, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// A configuration value has no class, so it gets a token
const TAX_RATE = new InjectionToken<number>('TAX_RATE', { factory: () => 0.2 });

@Service()
class OrderService {
  private readonly tax = inject(TAX_RATE);
  readonly lines = signal<number[]>([]);
  add(price: number): void {
    this.lines.update((l) => [...l, price]);
  }
  total(): number {
    return this.lines().reduce((s, p) => s + p, 0) * (1 + this.tax);
  }
}

@Component({ selector: 'app-header', template: `<b>{{ order.total() }}</b>` })
class Header {
  protected readonly order = inject(OrderService);
}

@Component({ selector: 'app-product', template: `<button (click)="order.add(50)">Buy</button>` })
class Product {
  protected readonly order = inject(OrderService);
}

// providers on the component: this component and its children get their OWN instance
@Component({
  selector: 'app-draft',
  providers: [OrderService],
  template: `<i>{{ order.total() }}</i><button (click)="order.add(10)">Try</button>`,
})
class Draft {
  protected readonly order = inject(OrderService);
}

@Component({
  selector: 'app-root',
  imports: [Header, Product, Draft],
  template: `<app-header /><app-product /><app-draft />`,
})
class App {}

const fixture = await render(App);
const [buy, draft] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
buy.click();
draft.click();
await fixture.whenStable();
console.log(html(fixture));
console.log('root total:', TestBed.inject(OrderService).total());

// The same service in a test, with the tax replaced
TestBed.resetTestingModule();
TestBed.configureTestingModule({ providers: [{ provide: TAX_RATE, useValue: 0 }] });
const service = TestBed.inject(OrderService);
service.add(50);
console.log('without tax:', service.total());

```

```text
<app-header><b>60</b></app-header><app-product><button>Buy</button></app-product><app-draft><i>12</i><button>Try</button></app-draft>
root total: 60
without tax: 50
```

### Walkthrough

- `Header` and `Product` call `inject(OrderService)` and get one object: the “Buy” click added 50 and the header shows `60` (`50 * 1.2`).
- `Draft` declared the service in `providers` so it got a separate instance: the “Try” click added 10 only to it and it shows `12` while the shared total stays `60`.
- The token `TAX_RATE` is set by a factory with the default `0.2`; the last line shows replacing it: in the test `useValue: 0` removes the tax and the total is `50`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| shared state of several components (cart, user) | a root service (`@Service()`) | a field in the root component and a chain of inputs |
| server access logic | a service with `inject(HttpClient)` | requests right in components |
| configuration without a class | `InjectionToken` | a global constant: it cannot be replaced in a test |
| a separate instance per component | `providers` in the component | a root service with state “cleaning” |
| a simple pure function | a plain function | a service |

Comparison with analogues: DI in Angular is built into the framework; in [React](../../../react/modules/08-context-and-reducers/basics.en.md) a similar role is played by context and hooks; the principle is described in the [module on dependency injection](../../../software-design/modules/07-dependency-injection/basics.en.md) and in .NET in [DI and configuration](../../../csharp/modules/13-di-config-logging/basics.en.md). The Angular difference: `inject` works only in an injection context (sections above).

## Try it yourself

1. What does `Header` show if `Product` called `order.add(50)` twice?
2. What changes if `providers: [OrderService]` is removed from `Draft`?
3. Why is the `TAX_RATE` token easier to replace in a test than a constant?

<details>
<summary>Answers</summary>

1. `120` (`100 * 1.2`): both components work with one service and the total grows on every call.
2. `Draft` starts using the shared service: “Try” adds 10 to the shared list and the header shows `72` (`60 * 1.2`) instead of `60`: the value from `Draft` ends up in the shared total.
3. The value is taken through `inject(TAX_RATE)` and in a test the provider is replaced with `useValue: 0`. A constant is imported directly and cannot be replaced.

</details>

## Summary

- A service is a class with logic or state; `@Service()` makes it available in the whole application as one instance.
- Dependencies are taken with `inject`, in a constructor, a field initialiser or a factory, but not in an event handler.
- A provider in a component creates a separate instance for it and its children.
- `InjectionToken` is for values without a class: settings, constants.
- In tests a dependency is replaced with a `useValue` provider.

**Next:** services and components are ready, but how is the behaviour of the markup itself extended? Attribute and structural directives and pipes are in [module 06](../06-directives-and-pipes/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [Dependency injection as a principle](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [DI in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [Dependency injection](https://angular.dev/guide/di)
- [Defining providers](https://angular.dev/guide/di/defining-dependency-providers)
- [Hierarchical injection](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [Injection context](https://angular.dev/guide/di/dependency-injection-context)
- [Service API](https://angular.dev/api/core/Service)

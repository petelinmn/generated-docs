---
title: "04 · Component interaction: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 04 · Component interaction: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 03](../03-signals/basics.en.md) state lived in one component. An application consists of many components so they need to exchange data. By the end of the module the reader can:

- pass data to a child through an `input` and receive events through an `output`;
- build frames whose content comes from the parent with content projection;
- understand when lifecycle hooks are called.

## The model: a socket and a button

A component is a device with an interface: **inputs** are sockets where the parent supplies values; **outputs** are buttons through which the child reports an event. **Content projection** is windows in the housing: the parent inserts its markup into the places the child marked with an `<ng-content>` tag. Data flows down and events flow up so the state always has one owner.

```mermaid
flowchart TD
  P["Order (owns the state)"] -->|"[item] input"| C["OrderItem"]
  C -->|"(qtyChange) output"| P
  P -.->|"projected markup"| F["Panel: ng-content slots"]
```

## Inputs

```ts
import { Component, computed, input, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-price',
  template: `<b>{{ label() }}</b>`,
})
class Price {
  readonly amount = input.required<number>();
  readonly currency = input('EUR'); // optional, with a default
  protected readonly label = computed(() => `${this.amount()} ${this.currency()}`);
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price [amount]="total()" /> <app-price [amount]="5" currency="USD" />`,
})
class App {
  readonly total = signal(10);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.total.set(12);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-price><b>10 EUR</b></app-price><app-price currency="USD"><b>5 USD</b></app-price>
<app-price><b>12 EUR</b></app-price><app-price currency="USD"><b>5 USD</b></app-price>
```

## The compiler checks inputs

A missing required input:

```ts
import { Component, input } from '@angular/core';

@Component({ selector: 'app-price', template: `{{ amount() }}` })
class Price {
  readonly amount = input.required<number>();
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price />`,
})
export class App {}
```

```text
main.ts:11:15 - error NG8008: Required input 'amount' from component Price must be specified.

11   template: `<app-price />`,
                 ~~~~~~~~~
```

A string instead of a number: an attribute without brackets is always a string:

```ts
import { Component, input } from '@angular/core';

@Component({ selector: 'app-price', template: `{{ amount() }}` })
class Price {
  readonly amount = input.required<number>();
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price amount="5" />`,
})
export class App {}
```

```text
main.ts:11:25 - error TS2322: Type 'string' is not assignable to type 'number'.

11   template: `<app-price amount="5" />`,
                           ~~~~~~
```

## Outputs

```ts
import { Component, output, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-stepper',
  template: `<button (click)="step.emit(5)">+5</button>`,
})
class Stepper {
  readonly step = output<number>();
}

@Component({
  selector: 'app-root',
  imports: [Stepper],
  template: `<app-stepper (step)="add($event)" />`,
})
class App {
  readonly total = signal(0);

  protected add(value: number): void {
    this.total.update((t) => t + value);
  }
}

const fixture = await render(App);
const button = (fixture.nativeElement as HTMLElement).querySelector('button')!;
button.click();
button.click();
console.log(fixture.componentInstance.total());
```

```text
10
```

`$event` is whatever was passed to `emit`.

## Content projection

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-card',
  template: `
    <header><ng-content select="[card-title]">Untitled</ng-content></header>
    <div><ng-content /></div>
  `,
})
class Card {}

@Component({
  selector: 'app-root',
  imports: [Card],
  template: `
    <app-card><h2 card-title>Order</h2><p>Two items</p></app-card>
    <app-card><p>No title here</p></app-card>
  `,
})
class App {}

console.log(html(await render(App)).replace(/<\/app-card>/g, '</app-card>\n'));
```

```text
<app-card><header><h2 card-title="">Order</h2></header><div><p>Two items</p></div></app-card>
<app-card><header>Untitled</header><div><p>No title here</p></div></app-card>
```

Content inside `<ng-content>` is a fallback shown when nothing is projected into the slot.

## Lifecycle

```ts
import { afterNextRender, Component, input, OnChanges, signal, SimpleChanges } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-child', template: `{{ value() }}` })
class Child implements OnChanges {
  readonly value = input.required<number>();

  constructor() {
    console.log('constructor');
    afterNextRender(() => console.log('afterNextRender'));
  }
  ngOnChanges(changes: SimpleChanges): void {
    const c = changes['value']!;
    console.log('ngOnChanges', c.previousValue, '->', c.currentValue);
  }
  ngOnInit(): void {
    console.log('ngOnInit', this.value());
  }
  ngAfterContentInit(): void {
    console.log('ngAfterContentInit');
  }
  ngAfterViewInit(): void {
    console.log('ngAfterViewInit');
  }
  ngOnDestroy(): void {
    console.log('ngOnDestroy');
  }
}

@Component({
  selector: 'app-root',
  imports: [Child],
  template: `@if (show()) { <app-child [value]="value()" /> }`,
})
class App {
  readonly show = signal(true);
  readonly value = signal(1);
}

const fixture = await render(App);
console.log('--- update');
fixture.componentInstance.value.set(2);
await fixture.whenStable();
console.log('--- remove');
fixture.componentInstance.show.set(false);
await fixture.whenStable();
```

```text
constructor
ngOnChanges undefined -> 1
ngOnInit 1
ngAfterContentInit
ngAfterViewInit
afterNextRender
--- update
ngOnChanges 1 -> 2
--- remove
ngOnDestroy
```

## A scenario: order items in a frame

The parent `Order` holds the items and the total. The child `OrderItem` receives an item through an `input` and reports a quantity change through an `output`. The `Panel` frame receives its title and body through content projection.

```ts
import { Component, computed, input, output, signal } from '@angular/core';
import { render, html } from './harness';

type Item = { id: number; title: string; price: number; qty: number };

// The child receives data through an input and reports a change through an output
@Component({
  selector: 'app-order-item',
  template: `
    <span>{{ item().title }} x{{ item().qty }}</span>
    <button (click)="qtyChange.emit({ id: item().id, qty: item().qty + 1 })">+</button>
  `,
})
class OrderItem {
  readonly item = input.required<Item>();
  readonly qtyChange = output<{ id: number; qty: number }>();
}

// A reusable frame: the title and the body come from the parent
@Component({
  selector: 'app-panel',
  template: `<section><h2><ng-content select="[panel-title]">Untitled</ng-content></h2><ng-content /></section>`,
})
class Panel {}

@Component({
  selector: 'app-order',
  imports: [OrderItem, Panel],
  template: `
    <app-panel>
      <span panel-title>Order #1042: {{ total() }} $</span>
      @for (item of items(); track item.id) {
        <app-order-item [item]="item" (qtyChange)="setQty($event)" />
      }
    </app-panel>
  `,
})
class Order {
  protected readonly items = signal<Item[]>([
    { id: 1, title: 'Tea', price: 5, qty: 1 },
    { id: 2, title: 'Jam', price: 8, qty: 2 },
  ]);
  protected readonly total = computed(() => this.items().reduce((sum, i) => sum + i.price * i.qty, 0));

  protected setQty(change: { id: number; qty: number }): void {
    this.items.update((items) => items.map((i) => (i.id === change.id ? { ...i, qty: change.qty } : i)));
  }
}

const fixture = await render(Order);
const show = () => console.log(html(fixture));

show();
(fixture.nativeElement as HTMLElement).querySelector('button')!.click(); // "+" on Tea
await fixture.whenStable();
show();

```

```text
<app-panel><section><h2><span panel-title="">Order #1042: 21 $</span></h2><app-order-item><span>Tea x1</span><button>+</button></app-order-item><app-order-item><span>Jam x2</span><button>+</button></app-order-item></section></app-panel>
<app-panel><section><h2><span panel-title="">Order #1042: 26 $</span></h2><app-order-item><span>Tea x2</span><button>+</button></app-order-item><app-order-item><span>Jam x2</span><button>+</button></app-order-item></section></app-panel>
```

### Walkthrough

- Data flows down and events flow up: `[item]="item"` passes the item to the child and `(qtyChange)="setQty($event)"` returns the new quantity to the parent.
- The child does not change the input item, it only reports a wish; the owner changes the state so the total in the heading was recomputed from `21` to `26` (`5 + 8 * 2` and `5 * 2 + 8 * 2`).
- The heading `Order #1042` went into the `h2` slot by the `panel-title` attribute and the rest into the slot without a selector, as the markup shows: `<h2>` inside `<section>` and the items after it.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| pass data to a child | `input` / `input.required` | a shared mutable object |
| tell the parent about an event | `output` | the child calling a parent's method |
| a two-way “value — editor” field | `model` | a hand-written `input` + `output` pair |
| a frame, card or modal with arbitrary content | `<ng-content>` | an input with an HTML string |
| shared state of distant components | a service ([module 05](../05-dependency-injection/basics.en.md)) | a chain of inputs and outputs through the whole hierarchy |

Comparison with analogues: Angular inputs and outputs correspond to props and callbacks in [React](../../../react/modules/02-props-and-composition/basics.en.md); content projection is `children` and slots. The difference: the template compiler checks required inputs and types at build time (sections “The compiler checks inputs” and “Inputs” above).

## Try it yourself

1. What happens if `[item]` is not passed to `<app-order-item>`?
2. Why does the child in the scenario not change `item().qty` itself?
3. What does the `<h2>` show if the parent has no element with the `panel-title` attribute?

<details>
<summary>Answers</summary>

1. The build fails with `NG8008: Required input 'item' ... must be specified`: the input is declared as `input.required`.
2. The parent owns the state; the child receives the item as a value and only reports an event while the parent changes the data. So there is one source of truth and the data flows are predictable.
3. The default text from `<ng-content select="[panel-title]">Untitled</ng-content>`: the content inside `ng-content` is shown if nothing is passed to the slot.

</details>

## Summary

- `input` and `input.required` receive values from the parent; they are read as signals.
- `output` and `emit` report an event; the parent listens to `(name)` and takes data from `$event`.
- `<ng-content>` and `select` sort the parent's markup into slots; content inside the tag is a fallback.
- One owner holds the state: data flows down and events up.
- The compiler checks the presence and types of inputs at build time.

**Next:** so that distant components do not pass values along a chain, services are used. What dependency injection is and how to connect a service is in [module 05](../05-dependency-injection/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [Props and composition in React](../../../react/modules/02-props-and-composition/overview.en.md)

## Sources

- [Inputs](https://angular.dev/guide/components/inputs)
- [Outputs](https://angular.dev/guide/components/outputs)
- [Content projection](https://angular.dev/guide/components/content-projection)
- [Queries](https://angular.dev/guide/components/queries)
- [Lifecycle](https://angular.dev/guide/components/lifecycle)

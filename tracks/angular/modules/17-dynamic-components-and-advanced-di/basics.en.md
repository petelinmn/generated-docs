---
title: "17 · Dynamic components and advanced DI: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 17 · Dynamic components and advanced DI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 05](../05-dependency-injection/basics.en.md) services were connected by class and in [module 04](../04-component-interaction/basics.en.md) components were inserted into a template by tag name. Sometimes the application must decide at run time which component to show and be extended without editing existing code. By the end of the module the reader can:

- show a component chosen by value with `NgComponentOutlet` and create it from code;
- accept a template from the caller through `ng-template`;
- collect extensions with `multi: true` tokens and use optional dependencies.

## The model: sockets and plugs

An ordinary component is inserted “permanently” by a tag `<app-card-form>`. A **dynamic component** is a socket into which different plugs are connected: the component class lies in a variable (`Type<unknown>`) and the application itself chooses what to insert. The same with markup: **`ng-template`** is a piece of markup that can be passed as a value and substituted elsewhere with data (`context`). Pluggable parts are collected by tokens: a provider with `multi: true` does not replace the previous one but adds an entry to a shared array so new modules extend the application without touching someone else's code.

```mermaid
flowchart LR
  P1["provider: card"] --> T["token PAYMENT_METHODS (array)"]
  P2["provider: invoice"] --> T
  T --> C["Checkout reads the list"]
  C -->|"selected().form"| O["NgComponentOutlet"]
  O --> F["CardForm or InvoiceForm"]
```

## NgComponentOutlet

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, input, signal, Type } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-text', template: `<p>{{ value() }}</p>` })
class TextWidget {
  readonly value = input.required<string>();
}

@Component({ selector: 'app-bold', template: `<b>{{ value() }}</b>` })
class BoldWidget {
  readonly value = input.required<string>();
}

@Component({
  selector: 'app-host',
  imports: [NgComponentOutlet],
  template: `<ng-container *ngComponentOutlet="widget(); inputs: { value: 'hello' }" />`,
})
class Host {
  readonly widget = signal<Type<unknown>>(TextWidget);
}

const fixture = await render(Host);
console.log(html(fixture));
fixture.componentInstance.widget.set(BoldWidget);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-text><p>hello</p></app-text>
<app-bold><b>hello</b></app-bold>
```

## Creating from code

```ts
import {
  Component, ComponentRef, input, inputBinding, output, outputBinding, signal, viewChild, ViewContainerRef,
} from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-toast', template: `<button (click)="closed.emit()">{{ text() }}</button>` })
class Toast {
  readonly text = input.required<string>();
  readonly closed = output<void>();
}

@Component({ selector: 'app-area', template: `<ng-container #slot />` })
class Area {
  private readonly slot = viewChild.required('slot', { read: ViewContainerRef });
  readonly message = signal('saved');

  show(): void {
    const ref: ComponentRef<Toast> = this.slot().createComponent(Toast, {
      bindings: [
        inputBinding('text', this.message), // stays reactive
        outputBinding('closed', () => ref.destroy()),
      ],
    });
  }
}

const fixture = await render(Area);
fixture.componentInstance.show();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.message.set('saved twice');
await fixture.whenStable();
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(JSON.stringify(html(fixture)));
```

```text
<app-toast><button>saved</button></app-toast>
<app-toast><button>saved twice</button></app-toast>
""
```

The component is inserted next to the anchor element and destroyed with `destroy`.

## A template from the caller

```ts
import { NgTemplateOutlet } from '@angular/common';
import { Component, contentChild, input, TemplateRef } from '@angular/core';
import { render, html } from './harness';

type Row = { $implicit: string; index: number };

@Component({
  selector: 'app-list',
  imports: [NgTemplateOutlet],
  template: `@for (item of items(); track item) {
    <ng-container *ngTemplateOutlet="row(); context: { $implicit: item, index: $index }" />
  }`,
})
class List {
  readonly items = input.required<string[]>();
  protected readonly row = contentChild.required<TemplateRef<Row>>(TemplateRef);
}

@Component({
  selector: 'app-page',
  imports: [List],
  template: `<app-list [items]="['tea', 'jam']">
    <ng-template let-name let-i="index"><p>{{ i + 1 }}. {{ name }}</p></ng-template>
  </app-list>`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<app-list><p>1. tea</p><p>2. jam</p></app-list>
```

## A scenario: payment methods as pluggable parts

The checkout page does not know concrete methods: each method adds an entry to the `PAYMENT_METHODS` token with `multi: true` and the form of the chosen method is shown by `NgComponentOutlet`. A new payment method is connected with a provider without changing `Checkout`. The `SURCHARGE` token is optional: if there is no provider `inject` with `optional: true` returns `null`.

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, InjectionToken, Type, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// Two payment forms: the checkout does not know them by name
@Component({ selector: 'app-card-form', template: `<p>Card number: <input /></p>` })
class CardForm {}

@Component({ selector: 'app-invoice-form', template: `<p>Company name: <input /></p>` })
class InvoiceForm {}

type PaymentMethod = { id: string; label: string; form: Type<unknown> };

// A multi token: every provider adds one item to the same array
const PAYMENT_METHODS = new InjectionToken<PaymentMethod[]>('PAYMENT_METHODS');
const SURCHARGE = new InjectionToken<number>('SURCHARGE');   // an optional extra setting

@Component({
  selector: 'app-checkout',
  imports: [NgComponentOutlet],
  template: `
    @for (m of methods; track m.id) { <button (click)="selected.set(m)">{{ m.label }}</button> }
    <ng-container *ngComponentOutlet="selected().form" />
    <small>surcharge: {{ surcharge }}</small>
  `,
})
class Checkout {
  protected readonly methods = inject(PAYMENT_METHODS);
  protected readonly surcharge = inject(SURCHARGE, { optional: true }) ?? 0;   // no provider: use a default
  protected readonly selected = signal(this.methods[0]);
}

TestBed.configureTestingModule({
  providers: [
    { provide: PAYMENT_METHODS, multi: true, useValue: { id: 'card', label: 'Card', form: CardForm } },
    { provide: PAYMENT_METHODS, multi: true, useValue: { id: 'invoice', label: 'Invoice', form: InvoiceForm } },
  ],
});

const fixture = await render(Checkout);
const root = fixture.nativeElement as HTMLElement;
const show = () => console.log(html(fixture));

show();
root.querySelectorAll('button')[1].click();       // choose "Invoice"
await fixture.whenStable();
show();

```

```text
<button>Card</button><button>Invoice</button><app-card-form><p>Card number: <input></p></app-card-form><small>surcharge: 0</small>
<button>Card</button><button>Invoice</button><app-invoice-form><p>Company name: <input></p></app-invoice-form><small>surcharge: 0</small>
```

### Walkthrough

- Two providers with `multi: true` were gathered into one array of two methods; `Checkout` received them with one `inject(PAYMENT_METHODS)` and printed two buttons.
- At first the first method is chosen and `NgComponentOutlet` showed `CardForm`. After clicking “Invoice” the `selected` signal changed and `InvoiceForm` took its place: the component is chosen by value and not by markup.
- `surcharge: 0`: there is no `SURCHARGE` provider, `inject` returned `null` and the default after `??` worked. Without `optional: true` `inject` would have thrown `NG0201`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a set of interchangeable widgets (payment forms, dashboard blocks) | `NgComponentOutlet` and a registry | a chain of `@if`/`@switch` for each kind |
| pop-ups, notifications, insertion from code | `ViewContainerRef.createComponent` | a component always present in the template and hidden |
| a component whose rows are styled by the caller | `ng-template` and `ngTemplateOutlet` | a dozen inputs to configure the look |
| extensions added by application modules | a token with `multi: true` | a shared mutable array |
| a dependency that may be absent | `inject(TOKEN, { optional: true })` | a check inside the code |
| a known set of two or three variants | `@switch` | dynamic components |

Comparison with analogues: In [React](../../../react/modules/02-props-and-composition/basics.en.md) a component can be stored in a variable and inserted as `<Widget />` and a part of markup can be passed as a function (render props) or `children`; in Angular the same is achieved with `NgComponentOutlet`, `ng-template` and content projection. Kinds of connecting dependencies are in [design: dependency injection](../../../software-design/modules/07-dependency-injection/basics.en.md).

## Try it yourself

1. What does `<small>` print if the provider `{ provide: SURCHARGE, useValue: 5 }` is added?
2. How does `createComponent` differ from `NgComponentOutlet`?
3. How can the list be given its own row markup?

<details>
<summary>Answers</summary>

1. `surcharge: 5`: the provider is found and `inject` returns its value instead of `null`; the default after `??` is not used.
2. `NgComponentOutlet` is a declarative way: the component is chosen by a value right in the template. `createComponent` is called from code (a notification, a dialog) and returns a `ComponentRef` that can be destroyed or given inputs through `bindings`.
3. Put `<ng-template let-name>...</ng-template>` inside `<app-list>`; the list receives it via `contentChild(TemplateRef)` and prints it with `ngTemplateOutlet` and a `context` (section “A template from the caller”).

</details>

## Summary

- `NgComponentOutlet` shows a component chosen by value and `createComponent` creates it from code.
- `ng-template` and `ngTemplateOutlet` pass and substitute markup together with data (`context`).
- A token with `multi: true` collects the entries of several providers into one array.
- `inject(TOKEN, { optional: true })` returns `null` if there is no provider.
- Dynamics is for extensible places; for a fixed set `@switch` is simpler.

**Next:** flexibility requires care with external data. How Angular protects templates from code injection is in [module 18](../18-security/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Composition in React](../../../react/modules/02-props-and-composition/overview.en.md)
- [Dependency injection in design](../../../software-design/modules/07-dependency-injection/overview.en.md)

## Sources

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)

---
title: "06 · Directives and pipes: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 06 · Directives and pipes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 04](../04-component-interaction/basics.en.md) behaviour was moved into components and in [module 05](../05-dependency-injection/basics.en.md) into services. Here two ways to extend the templates themselves are covered: directives and pipes. By the end of the module the reader can:

- write an attribute directive and change the classes, attributes and events of an element through `host`;
- use the built-in formatting pipes;
- create a custom pipe and explain why it is “pure”.

## The model: a sticker and a filter

A **directive** is a sticker on an element: it adds behaviour or looks but creates no markup of its own (unlike a component, which has a template). A **pipe** is a filter in a template: it takes the value to the left of `|`, transforms it and returns the result, for example `price | currency`. A **pure** pipe is one that is called only when its input changes: the same input always gives the same result so a repeated call is not needed.

```mermaid
flowchart LR
  V["order.total"] -->|"| currency"| F["$1,234.50"]
  E["&lt;p [appStatus]&gt;"] -->|"directive host"| R["class status-new + title"]
```

## An attribute directive

```ts
import { Component, Directive, input } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: '[appHighlight]',
  host: {
    class: 'highlight',
    '[style.background-color]': 'appHighlight()',
  },
})
class Highlight {
  readonly appHighlight = input('yellow');
}

@Component({
  selector: 'app-root',
  imports: [Highlight],
  template: `<p [appHighlight]="'pink'">a</p><p appHighlight="orange">b</p>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<p class="highlight" style="background-color: pink;">a</p><p apphighlight="orange" class="highlight" style="background-color: orange;">b</p>
```

`host` sets the element's classes, styles, attributes and handlers.

## Host events

```ts
import { Component, Directive, signal } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: 'button[appOnce]',
  host: {
    '(click)': 'used.set(true)',
    '[disabled]': 'used()',
    '[attr.aria-pressed]': 'used()',
  },
})
class Once {
  protected readonly used = signal(false);
}

@Component({ selector: 'app-root', imports: [Once], template: `<button appOnce>Pay</button>` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<button apponce="" aria-pressed="false">Pay</button>
<button apponce="" aria-pressed="true" disabled="">Pay</button>
```

## Built-in pipes

```ts
import {
  CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe,
} from '@angular/common';
import { Component } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe],
  template: `
    <p>{{ 'hello world' | uppercase }}</p>
    <p>{{ 'hello world' | titlecase }}</p>
    <p>{{ 1234.5 | currency }} | {{ 1234.5 | currency: 'EUR' : 'symbol' : '1.0-0' }}</p>
    <p>{{ 3.14159 | number: '1.2-2' }} | {{ 0.256 | percent: '1.1-1' }}</p>
    <p>{{ day | date }} | {{ day | date: 'yyyy-MM-dd HH:mm' : 'UTC' }}</p>
    <p>{{ list | slice: 1 : 3 }} | {{ data | json }}</p>
    <p>@for (entry of data | keyvalue; track entry.key) { {{ entry.key }}={{ entry.value }}; }</p>
  `,
})
class App {
  protected readonly day = new Date(Date.UTC(2026, 11, 7, 12, 30));
  protected readonly list = [1, 2, 3, 4];
  protected readonly data = { b: 2, a: 1 };
}

const fixture = await render(App);
for (const p of (fixture.nativeElement as HTMLElement).querySelectorAll('p')) console.log(p.textContent!.trim());
```

```text
HELLO WORLD
Hello World
$1,234.50 | €1,235
3.14 | 25.6%
Dec 7, 2026 | 2026-12-07 12:30
2,3 | {
  "b": 2,
  "a": 1
}
a=1;  b=2;
```

Pipe parameters are separated by colons.

## A custom pipe

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'truncate' })
class TruncatePipe implements PipeTransform {
  transform(value: string, max = 10): string {
    return value.length > max ? `${value.slice(0, max)}…` : value;
  }
}

@Component({
  selector: 'app-root',
  imports: [TruncatePipe],
  template: `<p>{{ title() | truncate }}</p><p>{{ title() | truncate: 3 }}</p>`,
})
class App {
  protected readonly title = signal('Dependency injection');
}

console.log(html(await render(App)));
```

```text
<p>Dependency…</p><p>Dep…</p>
```

## A pipe must be imported

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ 'a' | uppercase }}`,
})
export class App {}
```

```text
main.ts:5:23 - error NG8004: No pipe found with name 'uppercase'.
To fix this, import the "UpperCasePipe" class from "@angular/common" and add it to the "imports" array of the component.

5   template: `{{ 'a' | uppercase }}`,
                        ~~~~~~~~~
```

## A scenario: a list of orders with statuses

The `appStatus` directive adds a class and a hint by the order status to any element. The `orderNo` pipe formats the number while `currency` and `date` are built in. The `calls` counter shows how often a pure pipe runs.

```ts
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, Directive, Pipe, PipeTransform, input, signal } from '@angular/core';
import { render } from './harness';

type Status = 'new' | 'paid' | 'shipped';

// An attribute directive: adds a class and a title to ANY element
@Directive({
  selector: '[appStatus]',
  host: {
    '[class]': '"status-" + appStatus()',
    '[attr.title]': '"Status: " + appStatus()',
  },
})
class StatusDirective {
  readonly appStatus = input.required<Status>();
}

// A pipe: pure, so it runs only when its input changes
let calls = 0;
@Pipe({ name: 'orderNo' })
class OrderNoPipe implements PipeTransform {
  transform(id: number): string {
    calls += 1;
    return `#${String(id).padStart(5, '0')}`;
  }
}

@Component({
  selector: 'app-orders',
  imports: [StatusDirective, OrderNoPipe, CurrencyPipe, DatePipe],
  template: `
    @for (order of orders(); track order.id) {
      <p [appStatus]="order.status">
        {{ order.id | orderNo }} | {{ order.total | currency: 'USD' }} | {{ order.date | date: 'yyyy-MM-dd' : 'UTC' }}
      </p>
    }
  `,
})
class Orders {
  readonly orders = signal([
    { id: 7, status: 'new' as Status, total: 1234.5, date: new Date(Date.UTC(2026, 11, 7)) },
    { id: 42, status: 'shipped' as Status, total: 80, date: new Date(Date.UTC(2026, 11, 9)) },
  ]);
}

const fixture = await render(Orders);
const root = fixture.nativeElement as HTMLElement;
const show = () =>
  root.querySelectorAll('p').forEach((p) => console.log(`${p.className} | ${p.title} | ${p.textContent!.trim()}`));

show();
console.log('transform calls after first render:', calls);

// A change of one field of another order: the id values stay the same
fixture.componentInstance.orders.update((list) => list.map((o) => (o.id === 7 ? { ...o, status: 'paid' as Status } : o)));
await fixture.whenStable();
show();
console.log('transform calls after the status change:', calls);

```

```text
status-new | Status: new | #00007 | $1,234.50 | 2026-12-07
status-shipped | Status: shipped | #00042 | $80.00 | 2026-12-09
transform calls after first render: 2
status-paid | Status: paid | #00007 | $1,234.50 | 2026-12-07
status-shipped | Status: shipped | #00042 | $80.00 | 2026-12-09
transform calls after the status change: 2
```

### Walkthrough

- The directive creates no markup: it changes the existing `<p>` through `host`: the class `status-new` and the `title` attribute came from it.
- The built-in pipes printed `$1,234.50` and the date `2026-12-07`; pipe parameters are separated by colons.
- After the first render `transform` ran twice, once per order. The status change of order 7 created a new order object but `id` stayed the same and the pure pipe was not called again: `calls` did not change.
- The class and the hint of order 7 were updated to `status-paid`: the directive follows its input.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| format a value for display (date, money, case) | a pipe | a component method that is called on every check |
| add behaviour to any element (highlight, focus, hint) | an attribute directive | a copy of the logic in every component |
| an element with its own markup | a component | a directive |
| a business calculation | a service or `computed` ([module 03](../03-signals/basics.en.md)) | a pipe |
| filtering a large list | `computed` in the class | a `filter` pipe |

Comparison with analogues: Angular directives are closest to custom hooks and wrappers in [React](../../../react/modules/09-custom-hooks/basics.en.md) and pipes to formatting functions such as `Intl` and the methods of [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/basics.en.md). Instead of the old structural directives `*ngIf` and `*ngFor` the blocks `@if` and `@for` are used ([module 02](../02-templates/basics.en.md)).

## Try it yourself

1. What changes if `track order.id` is replaced with `track $index` in the scenario?
2. Why can the `orderNo` pipe not be used without `imports`?
3. How can a directive be given a click event without `HostListener`?

<details>
<summary>Answers</summary>

1. For this list the output does not change; the difference shows when rows are reordered or removed: with `$index` Angular binds nodes to positions and not to orders.
2. Pipes are connected in a template through the component's `imports`; otherwise the compiler reports `NG8004: No pipe found` (see the section “A pipe must be imported”).
3. In `host`: `'(click)': 'method()'`, as in the `Once` example (section “Host events”).

</details>

## Summary

- An attribute directive adds a class, an attribute or a handler to an element and has no template of its own.
- `host` replaces `HostBinding` and `HostListener`: bindings are written in the directive's metadata.
- Built-in pipes format dates, money, numbers and objects; parameters follow a colon.
- A custom pipe is a class with a `transform` method; a pure pipe is called only when its input changes.
- Both directives and pipes must be listed in the component's `imports`.

**Next:** templates, services and directives describe one page. How to move between pages, pass parameters and protect routes is in [module 07](../07-routing/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [Strings, numbers and dates in JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [Directives](https://angular.dev/guide/directives)
- [Attribute directives](https://angular.dev/guide/directives/attribute-directives)
- [Structural directives](https://angular.dev/guide/directives/structural-directives)
- [Directive composition](https://angular.dev/guide/directives/directive-composition-api)
- [Pipes](https://angular.dev/guide/templates/pipes)
- [Host elements](https://angular.dev/guide/components/host-elements)

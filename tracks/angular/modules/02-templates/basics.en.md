---
title: "02 · Templates: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 02 · Templates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Module [01](../01-basics-and-cli/basics.en.md) showed a component with a template and `{{ }}`. This module covers the template language: how values get into markup, how to react to events, show and hide blocks and print lists. By the end of the module the reader can:

- bind values to text, properties, attributes, classes and styles;
- handle events, including `$event` and key filters;
- print conditions and lists with the `@if` and `@for` blocks.

## The model: a template is a function of state

A template describes how the page looks for the current state. A **binding** connects an expression from the class to a place in the markup: the value goes into text (`{{ }}`), an element property (`[disabled]`) or an attribute (`[attr.title]`). In the opposite direction an event `(click)` calls a class method. **Control flow blocks** `@if`, `@for`, `@switch` decide which pieces of markup exist. When the state changes Angular recomputes the affected bindings.

```mermaid
flowchart LR
  S["state: signals in the class"] -->|"{{ }}, [prop], [class]"| T["template DOM"]
  T -->|"(click), (input)"| H["handler method"]
  H -->|"signal.set / update"| S
```

## Interpolation

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p>{{ price() * quantity() }} {{ currency }}</p>
    <p>[{{ missing }}] {{ text }}</p>
  `,
})
class App {
  protected readonly price = signal(5);
  protected readonly quantity = signal(3);
  protected readonly currency = 'EUR';
  protected readonly missing: string | null = null;
  protected readonly text = '<b>not bold</b>';
}

console.log(html(await render(App)));
```

```text
<p>15 EUR</p><p>[] &lt;b&gt;not bold&lt;/b&gt;</p>
```

`null` and `undefined` print as an empty string, and markup in a value is escaped.

## Properties and attributes

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <button [disabled]="busy()">Send</button>
    <div [attr.data-id]="id()" [attr.title]="title()">card</div>
    <img alt="Photo of {{ name }}" />
  `,
})
class App {
  protected readonly busy = signal(true);
  protected readonly id = signal(7);
  protected readonly title = signal<string | null>(null); // null removes the attribute
  protected readonly name = 'Ann';
}

console.log(html(await render(App)));
```

```text
<button disabled="">Send</button><div data-id="7">card</div><img alt="Photo of Ann">
```

## Classes and styles

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p class="item" [class.active]="active()" [style.width.px]="width()">a</p>
    <p [class]="classes()" [style]="{ color: 'red', 'font-weight': 'bold' }">b</p>
  `,
})
class App {
  protected readonly active = signal(true);
  protected readonly width = signal(120);
  protected readonly classes = signal(['card', 'wide']);
}

console.log(html(await render(App)));
```

```text
<p class="item active" style="width: 120px;">a</p><p style="color: red; font-weight: bold;" class="card wide">b</p>
```

## Events

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <input (input)="onInput($event)" (keyup.enter)="submit()" (keyup.shift.enter)="submit(true)" />
    <button (click)="clicks = clicks + 1">+</button>
  `,
})
class App {
  protected clicks = 0;
  readonly log = signal<string[]>([]);

  protected onInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.log.update((log) => [...log, `input ${value}`]);
  }

  protected submit(shift = false): void {
    this.log.update((log) => [...log, shift ? 'shift+enter' : 'enter']);
  }
}

const fixture = await render(App);
const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;

input.value = 'tea';
input.dispatchEvent(new Event('input'));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'a' }));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'Enter' }));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'Enter', shiftKey: true }));
console.log(fixture.componentInstance.log().join(' | '));
```

```text
input tea | enter | shift+enter
```

`$event` is the event object. The `keyup.enter` filter does not fire on `shift+enter`, which has its own.

## Conditions

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type User = { name: string; role: 'admin' | 'guest' };

@Component({
  selector: 'app-root',
  template: `
    @if (user(); as u) {
      <p>{{ u.name }}</p>
    } @else {
      <p>Sign in</p>
    }
  `,
})
class App {
  readonly user = signal<User | null>(null);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.user.set({ name: 'Ann', role: 'admin' });
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>Sign in</p>
<p>Ann</p>
```

## Lists

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <ul>
      @for (item of items(); track item.id; let i = $index, last = $last) {
        <li>{{ i + 1 }}/{{ $count }} {{ item.name }}{{ last ? '.' : ';' }}</li>
      } @empty {
        <li>Nothing here</li>
      }
    </ul>
  `,
})
class App {
  readonly items = signal([
    { id: 1, name: 'tea' },
    { id: 2, name: 'jam' },
  ]);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.items.set([]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<ul><li>1/2 tea;</li><li>2/2 jam.</li></ul>
<ul><li>Nothing here</li></ul>
```

## A scenario: order lines

The order lines are printed by an `@for` block, an empty list by `@empty` and the shipping message is chosen by `@if`/`@else`. The “Remove” button deletes a line from the signal.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type Line = { id: number; title: string; qty: number };

@Component({
  selector: 'app-order-lines',
  template: `
    <h2 [class.empty]="lines().length === 0">Order lines ({{ lines().length }})</h2>
    <ul>
      @for (line of lines(); track line.id; let last = $last) {
        <li>
          {{ line.title }} x{{ line.qty }}{{ last ? '.' : ';' }}
          <button (click)="remove(line.id)">Remove</button>
        </li>
      } @empty {
        <li>The cart is empty</li>
      }
    </ul>
    @if (lines().length > 2) {
      <p>Free shipping</p>
    } @else {
      <p>Add {{ 3 - lines().length }} more for free shipping</p>
    }
  `,
})
class OrderLines {
  readonly lines = signal<Line[]>([
    { id: 1, title: 'Tea', qty: 2 },
    { id: 2, title: 'Jam', qty: 1 },
    { id: 3, title: 'Honey', qty: 3 },
  ]);

  protected remove(id: number): void {
    this.lines.update((lines) => lines.filter((line) => line.id !== id));
  }
}

const fixture = await render(OrderLines);
const root = fixture.nativeElement as HTMLElement;
const show = () => console.log(html(fixture).replace(/\s+/g, ' ').trim());

show();
root.querySelector('button')!.click();      // remove "Tea"
await fixture.whenStable();
show();
root.querySelectorAll('button').forEach((button) => button.click()); // remove the rest
await fixture.whenStable();
show();

```

```text
<h2>Order lines (3)</h2><ul><li> Tea x2; <button>Remove</button></li><li> Jam x1; <button>Remove</button></li><li> Honey x3. <button>Remove</button></li></ul><p>Free shipping</p>
<h2>Order lines (2)</h2><ul><li> Jam x1; <button>Remove</button></li><li> Honey x3. <button>Remove</button></li></ul><p>Add 1 more for free shipping</p>
<h2 class="empty">Order lines (0)</h2><ul><li>The cart is empty</li></ul><p>Add 3 more for free shipping</p>
```

### Walkthrough

- First line: three items, the last has a full stop instead of a semicolon (`$last`) and the condition `lines().length > 2` turned on “Free shipping”.
- After “Tea” is removed the list has two items: `@for` re-rendered the list, the heading shows `(2)` and the `@else` branch says `Add 1 more`.
- After all lines are removed `@empty` fired and the class `empty` appeared on the heading: `[class.empty]` follows the expression.
- `track line.id` is required: it tells Angular which row is which so on a removal the other nodes are reused.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| print a value in text | `{{ }}` | — |
| switch `disabled`, `hidden` | `[disabled]="..."` | the string `disabled="{{ x }}"`: the value becomes a string |
| toggle a class | `[class.active]="cond"` | gluing a class string |
| show a block by a condition | `@if` / `@else` | `[hidden]` if the block is heavy: it is still created |
| print a list | `@for` with `track` | `@for` without a stable key |
| complex display logic | a method or a computed value in the class ([module 03](../03-signals/basics.en.md)) | long expressions in the template |

Comparison with analogues: In [React](../../../react/modules/01-components-and-jsx/basics.en.md) markup is JSX: conditions and lists are written with ordinary `if` and `map`; Angular has dedicated blocks for them and the compiler checks types in the template. The old directives `*ngIf` and `*ngFor` are replaced by the `@if` and `@for` blocks; directives are in [module 06](../06-directives-and-pipes/basics.en.md).

## Try it yourself

1. What does `<p>{{ missing }}</p>` show if `missing` is `null`?
2. Why is `track` required in `@for`?
3. How does `[class.active]="cond"` differ from `class="active"`?

<details>
<summary>Answers</summary>

1. An empty string: `null` and `undefined` are printed as empty text (see the section “Interpolation”).
2. `track` tells Angular which list item is which. By the key the framework reuses DOM nodes and does not redraw the whole list on a change.
3. `class="active"` fixes the class always while `[class.active]` adds and removes it by the value of the expression.

</details>

## Summary

- `{{ }}` prints a value, `[prop]` and `[attr.x]` bind properties and attributes, `[class.x]` and `[style.x]` classes and styles.
- `(event)` calls a method; `$event` is the event object, `keyup.enter` a key filter.
- `@if`/`@else` shows a block by a condition, `@switch` chooses among variants.
- `@for` requires `track`, has `@empty` and the variables `$index`, `$last`, `$count`.
- A signal is read in a template as a function: `lines()`.

**Next:** the examples keep state in signals. What `signal`, `computed` and `effect` are and how they connect to template updates is in [module 03](../03-signals/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics and the CLI](../../modules/01-basics-and-cli/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JSX and components in React](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Binding](https://angular.dev/guide/templates/binding)
- [Event listeners](https://angular.dev/guide/templates/event-listeners)
- [Control flow](https://angular.dev/guide/templates/control-flow)
- [Variables](https://angular.dev/guide/templates/variables)
- [Expression syntax](https://angular.dev/guide/templates/expression-syntax)

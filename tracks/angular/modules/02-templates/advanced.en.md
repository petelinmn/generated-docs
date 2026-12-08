---
title: "02 · Templates: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Templates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Tracking, switches and local variables.

## Why track

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  template: `
    @for (item of items(); track item.id) {
      <p>{{ item.name }}</p>
    }
  `,
})
class App {
  readonly items = signal([{ id: 1, name: 'tea' }, { id: 2, name: 'jam' }]);
}

const fixture = await render(App);
const nodes = () => [...(fixture.nativeElement as HTMLElement).querySelectorAll('p')];
const before = nodes();

// New objects, same ids, swapped order.
fixture.componentInstance.items.set([{ id: 2, name: 'jam' }, { id: 1, name: 'green tea' }]);
await fixture.whenStable();
const after = nodes();

console.log(after.map((p) => p.textContent).join(', '));
console.log('DOM nodes reused:', after[0] === before[1] && after[1] === before[0]);
```

```text
jam, green tea
DOM nodes reused: true
```

By the `track` key Angular matches items to DOM nodes: nodes are reused and moved and only the text changes. Without `track` the template does not compile:

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `@for (n of numbers; ) { {{ n }} }`,
})
export class App {
  protected readonly numbers = [1, 2];
}
```

```text
main.ts:5:14 - error NG5002: @for loop must have a "track" expression

5   template: `@for (n of numbers; ) { {{ n }} }`,
               ~~~~~~~~~~~~~~~~~~~~~~~
```

Choose a unique stable key; `$index` suits only lists that are never reordered.

## switch

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type Status = 'new' | 'paid' | 'shipped' | 'lost';

@Component({
  selector: 'app-root',
  template: `
    @switch (status()) {
      @case ('new') { <p>Waiting for payment</p> }
      @case ('paid')
      @case ('shipped') { <p>On its way</p> }
      @default { <p>Contact support</p> }
    }
  `,
})
class App {
  readonly status = signal<Status>('new');
}

const fixture = await render(App);
for (const status of ['new', 'paid', 'shipped', 'lost'] as const) {
  fixture.componentInstance.status.set(status);
  await fixture.whenStable();
  console.log(status, '->', html(fixture));
}
```

```text
new -> <p>Waiting for payment</p>
paid -> <p>On its way</p>
shipped -> <p>On its way</p>
lost -> <p>Contact support</p>
```

The comparison is `===` and there is no fallthrough; consecutive `@case`s share one block.

## Exhaustiveness

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    @let value = status();
    @switch (value) {
      @case ('new') { new }
      @case ('paid') { paid }
      @default never;
    }
  `,
})
export class App {
  readonly status = signal<'new' | 'paid' | 'shipped'>('new');
}
```

```text
main.ts:7:14 - error TS2322: Type '"shipped"' is not assignable to type 'never'.

7     @switch (value) {
               ~~~~~
```

`@default never;` makes the compiler verify that every variant of the type is handled. A signal's value is first put into `@let`.

## let

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    @let total = items().length;
    @let label = total === 1 ? 'item' : 'items';
    <h2>{{ total }} {{ label }}</h2>
    @if (total > 1) {
      <small>{{ label }} are sorted</small>
    }
  `,
})
class App {
  protected readonly items = signal(['b', 'a']);
}

console.log(html(await render(App)));
```

```text
<h2>2 items</h2><small>items are sorted</small>
```

A `@let` variable cannot be reassigned:

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    @let count = 0;
    <button (click)="count = count + 1">{{ count }}</button>
  `,
})
export class App {}
```

```text
main.ts:7:22 - error NG8015: Cannot assign to @let declaration 'count'.

7     <button (click)="count = count + 1">{{ count }}</button>
                       ~~~~~
```

## Template reference variables

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <input #name value="Ann" />
    <button (click)="greet(name.value)">Greet</button>
  `,
})
class App {
  readonly greeting = signal('');

  protected greet(name: string): void {
    this.greeting.set(`Hello, ${name}`);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
console.log(fixture.componentInstance.greeting());
```

```text
Hello, Ann
```

`#name` on an element gives the element, on a component its instance. The variable is visible in its block and nested ones.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Basics and the CLI](../../modules/01-basics-and-cli/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JSX and components in React](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Binding](https://angular.dev/guide/templates/binding)
- [Event listeners](https://angular.dev/guide/templates/event-listeners)
- [Control flow](https://angular.dev/guide/templates/control-flow)
- [Variables](https://angular.dev/guide/templates/variables)
- [Expression syntax](https://angular.dev/guide/templates/expression-syntax)

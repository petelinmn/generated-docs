---
title: "01 · Basics and the CLI: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 01 · Basics and the CLI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

This module opens the track: it answers what an Angular application consists of and how to create one. By the end of the module the reader can:

- create a project with `ng new` and find the entry point, the root component and the settings in it;
- write a component with a template, state on a signal and an event handler;
- nest one component in another and read a template compiler error.

There are no earlier modules; reading the code needs the basics of [TypeScript](../../../typescript/overview.en.md): classes and decorators.

## The model: a kit of parts

An Angular application is assembled from blocks: a **component** is a part with three pieces: a class with state, a markup template and a selector, the tag name by which the part is inserted into others. The root component `App` stands in `index.html` as `<app-root>` and `main.ts` starts it with a call to `bootstrapApplication`. A **signal** is a value that tells the template it has changed; details are in [module 03](../03-signals/basics.en.md). The **template compiler** checks the markup before running: a typo in a property name or a forgotten import is a build error, not a blank page.

```mermaid
flowchart TD
  M["main.ts: bootstrapApplication(App)"] --> A["App (app-root)"]
  A --> C["OrderCard (app-order-card)"]
  C --> B["OrderBadge (app-order-badge)"]
  I["index.html: &lt;app-root&gt;"] -.-> A
```

## Creating a project

```bash
npx @angular/cli@22 new my-app
cd my-app
npm start          # ng serve, http://localhost:4200
```

A global install (`npm install -g @angular/cli`) provides `ng` without `npx`. Below is what CLI 22.3.0 wrote to `package.json` for `ng new my-app --defaults`:

`package.json`:

```json
{
  "name": "my-app",
  "version": "0.0.0",
  "scripts": {
    "ng": "ng",
    "start": "ng serve",
    "build": "ng build",
    "watch": "ng build --watch --configuration development",
    "test": "ng test"
  },
  "private": true,
  "packageManager": "npm@11.12.1",
  "dependencies": {
    "@angular/common": "^22.3.0",
    "@angular/compiler": "^22.3.0",
    "@angular/core": "^22.3.0",
    "@angular/forms": "^22.3.0",
    "@angular/platform-browser": "^22.3.0",
    "@angular/router": "^22.3.0",
    "rxjs": "~7.8.0",
    "tslib": "^2.3.0"
  },
  "devDependencies": {
    "@angular/build": "^22.3.0",
    "@angular/cli": "^22.3.0",
    "@angular/compiler-cli": "^22.3.0",
    "jsdom": "^31.0.0",
    "prettier": "^3.8.1",
    "typescript": "~6.0.2",
    "vitest": "^5.0.0"
  }
}
```

## Project layout

| Path | What it is |
|---|---|
| `src/main.ts` | the entry point |
| `src/index.html` | the single HTML page |
| `src/styles.css` | global styles |
| `src/app/app.ts`, `.html`, `.css` | the root component |
| `src/app/app.config.ts` | application providers |
| `src/app/app.routes.ts` | routes |
| `src/app/app.spec.ts` | tests |
| `public/` | static files, copied as they are |
| `angular.json` | build, serve and test settings |

`src/main.ts`:

```ts
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
```

`src/index.html`:

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>MyApp</title>
  <base href="/">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="icon" type="image/x-icon" href="favicon.ico">
</head>
<body>
  <app-root></app-root>
</body>
</html>
```

`src/app/app.ts`:

```ts
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('my-app');
}
```

## A first component

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-hello',
  template: `
    <h1>Hello, {{ name() }}!</h1>
    <button (click)="rename()">Rename</button>
  `,
})
class Hello {
  protected readonly name = signal('Angular');

  protected rename(): void {
    this.name.set('world');
  }
}

const fixture = await render(Hello);
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<h1>Hello, Angular!</h1><button>Rename</button>
<h1>Hello, world!</h1><button>Rename</button>
```

`selector` is the tag name, `template` the markup, `{{ }}` prints a value and `(click)` handles an event.

## A component inside a component

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-badge',
  template: `<span class="badge">new</span>`,
})
class Badge {}

@Component({
  selector: 'app-card',
  imports: [Badge], // whatever the template uses must be imported
  template: `<article>Release <app-badge /></article>`,
})
class Card {}

console.log(html(await render(Card)));
```

```text
<article>Release <app-badge><span class="badge">new</span></app-badge></article>
```

## The compiler checks templates

A forgotten import:

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-card',
  template: `<app-badge />`,
})
export class Card {}
```

```text
main.ts:5:14 - error NG8001: 'app-badge' is not a known element:
1. If 'app-badge' is an Angular component, then verify that it is included in the '@Component.imports' of this component.
2. If 'app-badge' is a Web Component then add 'CUSTOM_ELEMENTS_SCHEMA' to the '@Component.schemas' of this component to suppress this message. Find more at https://next.angular.dev/errors/NG8001

5   template: `<app-badge />`,
               ~~~~~~~~~~~~~
```

A typo in a property name:

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-user',
  template: `<p>{{ user().nmae }}</p>`,
})
export class User {
  protected readonly user = signal({ name: 'Ann' });
}
```

```text
main.ts:5:27 - error TS2339: Property 'nmae' does not exist on type '{ name: string; }'.

5   template: `<p>{{ user().nmae }}</p>`,
                            ~~~~
```

## Preparation and the running example

The running example of the track is the orders of an online shop. Examples run in Node.js: `ngc` compiles with `strictTemplates` and the DOM comes from `jsdom`. The shared helper is the file `harness.ts`, shown in full below: `render` creates a component and waits until it is stable, `html` returns the markup without Angular's service comments.

`harness.ts`:

```ts
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

export async function render<T>(component: Type<T>): Promise<ComponentFixture<T>> {
  const fixture = TestBed.createComponent(component);
  await fixture.whenStable(); // waits for change detection and pending work
  return fixture;
}

// The rendered DOM without Angular's comments and style-scoping attributes.
export function html(fixture: ComponentFixture<unknown>): string {
  return (fixture.nativeElement as HTMLElement).innerHTML
    .replace(/<!--[\s\S]*?-->/g, '')
    .replace(/ _ng(content|host)-[\w-]+(="")?/g, '');
}
```

To repeat an example in an Angular CLI project, `harness.ts` is put next to it and the code is moved into a `*.spec.ts` file.

## A scenario: an order card

An order card consists of two components: `OrderBadge` shows the “paid” label and `OrderCard` prints the number, the item count, the total and a button. The parent connects the child through `imports`.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-order-badge',
  template: `<span class="badge">paid</span>`,
})
class OrderBadge {}

@Component({
  selector: 'app-order-card',
  imports: [OrderBadge],
  template: `
    <article>
      <h2>Order #{{ id }}</h2>
      <p>{{ items() }} items, {{ total() }} $</p>
      <button (click)="addItem()">Add item</button>
      <app-order-badge />
    </article>
  `,
})
class OrderCard {
  protected readonly id = 1042;
  protected readonly items = signal(2);

  protected total(): number {
    return this.items() * 25;
  }

  protected addItem(): void {
    this.items.update((n) => n + 1);
  }
}

const fixture = await render(OrderCard);
console.log(html(fixture).replace(/\s+/g, ' ').trim());

const button = (fixture.nativeElement as HTMLElement).querySelector('button')!;
button.click();
button.click();
await fixture.whenStable();
console.log(html(fixture).replace(/\s+/g, ' ').trim());

```

```text
<article><h2>Order #1042</h2><p>2 items, 50 $</p><button>Add item</button><app-order-badge><span class="badge">paid</span></app-order-badge></article>
<article><h2>Order #1042</h2><p>4 items, 100 $</p><button>Add item</button><app-order-badge><span class="badge">paid</span></app-order-badge></article>
```

### Walkthrough

- In the first line `{{ id }}` printed `1042` and `{{ items() }}` called the signal and gave `2`: in a template a signal is read as a function.
- `total()` computed `2 * 25 = 50`; `<app-order-badge>` is replaced by the child's markup because `OrderBadge` is listed in `imports`.
- Two clicks called `addItem()` twice; the signal became `4` and the second line shows `4 items, 100 $`: the template updated itself without a manual redraw.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a large application with a dashboard, forms and routes | Angular: built-in router, forms, DI, tests | — |
| a team of dozens of developers, common rules | Angular: one structure and `ng` generators | free assembly from libraries |
| a widget on a site or a static page | web components, plain JavaScript | Angular, too heavy |
| an application on .NET with one language on both sides | [Blazor](../../../blazor/overview.en.md) | Angular |

Comparison with analogues: [React](../../../react/overview.en.md) is a library: routes, forms and state are chosen separately while Angular ships them together; Angular templates are a separate markup language while in React markup is JSX inside code. [Blazor](../../../blazor/overview.en.md) is written in C# and runs on WebAssembly or the server, Angular in TypeScript. A comparison of approaches is in the [track overview](../../overview.en.md).

## Try it yourself

1. What happens if `OrderBadge` is removed from the `imports` of `OrderCard`?
2. What does the second output line show if the button is clicked three times?
3. Where does the project say which component starts first?

<details>
<summary>Answers</summary>

1. The build fails with `NG8001: 'app-order-badge' is not a known element` (similar text is shown above for `app-badge`): the template is checked before running.
2. `5 items, 125 $`: each click adds an item and `total()` is recomputed when the signal is read.
3. In `src/main.ts`: `bootstrapApplication(App, appConfig)`; on the page it corresponds to `<app-root>` in `index.html`.

</details>

## Summary

- A component is a class, a template and a selector; the template prints values with `{{ }}` and listens to events with `(click)`.
- The application is started by `bootstrapApplication` in `main.ts`; the root stands in `index.html` as `<app-root>`.
- A child is connected in the parent's `imports`; otherwise the compiler reports `NG8001`.
- The template compiler finds typos in properties and types at build time.
- `ng new` creates the project; `npm start` runs the dev server.

**Next:** templates print not only values but also conditions and lists. How bindings, `@if` and `@for` work is in [module 02](../02-templates/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [The TypeScript track](../../../typescript/modules/07-classes/overview.en.md)
- [The React track](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Installation](https://angular.dev/installation)
- [ng new](https://angular.dev/cli/new)
- [File structure](https://angular.dev/reference/configs/file-structure)
- [Components](https://angular.dev/guide/components)
- [Selectors](https://angular.dev/guide/components/selectors)
- [Style guide](https://angular.dev/style-guide)

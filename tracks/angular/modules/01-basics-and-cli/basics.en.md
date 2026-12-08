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
updated: 2026-12-08
---

# 01 · Basics and the CLI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Create a project and write the first components.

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

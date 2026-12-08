---
title: "01 · Basics and the CLI: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Basics and the CLI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Bootstrapping, component files and commands.

## Bootstrapping

```ts
import { ApplicationConfig, Component, inject, InjectionToken } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

const TITLE = new InjectionToken<string>('title');

@Component({
  selector: 'app-root',
  template: `<h1>{{ title }}</h1>`,
})
class App {
  protected readonly title = inject(TITLE);
}

const appConfig: ApplicationConfig = {
  providers: [{ provide: TITLE, useValue: 'Shop' }],
};

document.body.innerHTML = '<app-root></app-root>';
const application = await bootstrapApplication(App, appConfig);
await application.whenStable();
console.log(document.querySelector('app-root')!.innerHTML.replace(/ _ng\w+-[\w-]+(="")?/g, ''));
console.log('components:', application.components.length);
application.destroy();
```

```text
Angular is running in development mode.
<h1>Shop</h1>
components: 1
```

`bootstrapApplication` finds the element by the root component's selector. Application-wide dependencies go into `providers`. In a new project it looks like this:

`src/app/app.config.ts`:

```ts
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes)
  ]
};
```

## Several files

`price.ts`:

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-price',
  template: `<b>{{ amount() }} EUR</b>`,
  styles: `b { color: teal; }`,
})
export class Price {
  protected readonly amount = signal(42);
}
```

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';
import { Price } from './price';

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price />`,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-price><b>42 EUR</b></app-price>
```

Instead of `template` and `styles` you may give `templateUrl` and `styleUrl`, as the CLI does. The default `2025` naming style adds no `Component` suffix.

## Generators

| Command | Creates (besides `.spec.ts`) |
|---|---|
| `ng generate component user-card` | `user-card/user-card.ts`, `.html`, `.css` |
| `ng generate service cart` | `cart.ts` |
| `ng generate directive highlight` | `highlight.ts` |
| `ng generate pipe money` | `money-pipe.ts` |
| `ng generate guard auth` | `auth-guard.ts` |
| `ng generate interceptor auth` | `auth-interceptor.ts` |

`--dry-run` lists the files without creating them. In version 22 a service is generated with the `@Service()` decorator:

```ts
import { Service } from '@angular/core';

@Service()
export class Cart {}
```

## Tests and build

`ng test` runs Vitest. The test of a new project:

`src/app/app.spec.ts`:

```ts
import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
    })
      .compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render title', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Hello, my-app');
  });
});
```

`ng build` builds the production configuration into `dist/` by default. Building an empty project:

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
main-RZKFZZBR.js    | main          | 219.15 kB |                60.11 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes

                    | Initial total | 219.15 kB |                60.11 kB
```

## Selectors

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-tag', template: `element` })
class AsElement {}

@Component({ selector: 'button[appPrimary]', template: `<ng-content />` })
class AsAttribute {}

@Component({
  selector: 'app-root',
  imports: [AsElement, AsAttribute],
  template: `<app-tag /><button appPrimary>Save</button>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-tag>element</app-tag><button appprimary="">Save</button>
```

The prefix (`app` by default) tells your tags from standard ones. The `ng` prefix belongs to Angular.

## Related materials

- [Expert theory](expert.en.md)
- [The TypeScript track](../../../typescript/modules/07-classes/overview.en.md)
- [The React track](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Installation](https://angular.dev/installation)
- [ng new](https://angular.dev/cli/new)
- [File structure](https://angular.dev/reference/configs/file-structure)
- [Components](https://angular.dev/guide/components)
- [Selectors](https://angular.dev/guide/components/selectors)
- [Style guide](https://angular.dev/style-guide)

---
title: "16 · SSR and hydration: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-24
---

# 16 · SSR and hydration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 15](../15-performance/basics.en.md) was about loading code faster. But while the browser downloads and runs JavaScript the page is empty. Server-side rendering (SSR) solves this problem. By the end of the module the reader can:

- explain what the server returns and why hydration is needed;
- choose a rendering mode for a route: client, server or prerender;
- separate code that works only in the browser.

## The model: a ready dish or a cooking kit

An ordinary Angular application is a cooking kit: the browser gets an empty page and code that builds it itself; until the code is loaded emptiness is visible. **Server-side rendering** is a ready dish: the server runs the application and returns ready HTML and the user sees the page at once (this matters for search robots too). **Hydration** is “bringing it to life”: when JavaScript has loaded the application does not build the page again but takes the ready markup and attaches handlers to it. **Prerendering** is a dish cooked in advance at build time: for pages that do not change.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Server (SSR)
  B->>S: GET /orders/1042
  S-->>B: ready HTML + ng-state
  Note over B: page is visible
  B->>B: loads JavaScript
  B->>B: hydration: attaches handlers
```

## Setup

A new project: `ng new --ssr`. An existing one: `ng add @angular/ssr`. You get `server.ts`, `main.server.ts`, `app.config.server.ts` and `app.routes.server.ts`.

## What the server returns

```ts
import { Component, signal } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-root', template: `<h1>{{ title() }}</h1><button (click)="go()">go</button>` })
class App {
  readonly title = signal('Hello');
  go() {}
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
console.log(page.replaceAll('><', '>\n<'));
```

```text
Angular is running in development mode.
<html>
<head>
</head>
<body>
<!--nghm-->
<app-root ng-version="22.3.2" ngh="0" ng-server-context="other">
<h1>Hello</h1>
<button jsaction="click:;">go</button>
</app-root>
<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>
</body>
</html>
```

The `ngh` and `jsaction` attributes and the `ng-state` block are what the client needs for hydration.

## Modes per route

```ts
import { RenderMode, ServerRoute } from '@angular/ssr';

export const serverRoutes: ServerRoute[] = [
  { path: 'about', renderMode: RenderMode.Prerender },
  {
    path: 'product/:id',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => [{ id: '1' }, { id: '2' }],
  },
  { path: 'account', renderMode: RenderMode.Client },
  { path: 'live', renderMode: RenderMode.Server },
  { path: '**', renderMode: RenderMode.Server, status: 404 },
];
```

## What comes out

The pages these routes use:

```ts
import { Component, inject, input, REQUEST, RESPONSE_INIT } from '@angular/core';

@Component({ template: `<h1>About</h1>` })
export class About {}

@Component({ template: `<h1>Product {{ id() }}</h1>` })
export class Product {
  readonly id = input.required<string>();
}

@Component({ template: `<h1>Account</h1>` })
export class Account {}

@Component({ template: `<h1>Hello, {{ agent }}</h1>` })
export class Live {
  // Both tokens are null in the browser and during prerendering.
  protected readonly agent = inject(REQUEST)?.headers.get('user-agent') ?? 'browser';
  constructor() {
    const response = inject(RESPONSE_INIT);
    if (response) response.headers = { ...response.headers, 'x-rendered': 'live' };
  }
}

@Component({ template: `<h1>Not found</h1>` })
export class NotFound {}
```

The `ng build` prerender line and the list of HTML files:

```text
Prerendered 3 static routes.

about/index.html
index.csr.html
product/1/index.html
product/2/index.html
```

Requests to the built server (`node dist/ssr-app/server/server.mjs`, with `NG_ALLOWED_HOSTS=localhost`):

```text
/about       200  About
/product/2   200  Product 2
/product/3   200  Product 3
/account     200  (no h1 in HTML)
/live        200  Hello, demo-client  x-rendered: live
/nope        404  Not found
```

`/product/3` was not prerendered but rendered on demand. The client route has no content in its HTML.

## A scenario: an order page on the server

`renderApplication` starts the application on the server and returns a string of HTML: that is how the browser and a search robot see the answer before JavaScript loads. The order component checks the platform and defers the browser work to `afterNextRender`.

```ts
import '@angular/compiler'; // outside the CLI build the libraries need the JIT compiler
import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, afterNextRender, inject } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({
  selector: 'app-root',
  template: `<h1>Order #{{ id }}</h1><p>rendered {{ where }}</p><button (click)="pay()">Pay</button>`,
})
class App {
  protected readonly id = 1042;
  protected readonly where = isPlatformBrowser(inject(PLATFORM_ID)) ? 'in the browser' : 'on the server';

  constructor() {
    // Code that touches the browser (window, localStorage, measuring) belongs here
    afterNextRender(() => console.log('afterNextRender ran'));
  }

  protected pay(): void {}
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

// The server renders the page into a string of HTML
const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/orders/1042' });
console.log(page.replaceAll('><', '>\n<'));

```

```text
Angular is running in development mode.
<html>
<head>
</head>
<body>
<!--nghm-->
<app-root ng-version="22.3.4" ngh="0" ng-server-context="other">
<h1>Order #1042</h1>
<p>rendered on the server</p>
<button jsaction="click:;">Pay</button>
</app-root>
<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>
</body>
</html>
```

### Walkthrough

- The HTML already has `<h1>Order #1042</h1>` and the button: the user sees content at once without waiting for JavaScript.
- The line `rendered on the server` shows that the component ran on the server: `isPlatformBrowser` returned `false`.
- The message `afterNextRender ran` did not appear: this code does not run on the server so everything that touches `window`, `document` and element sizes is placed there.
- The service marks `ngh`, `jsaction` and the `ng-state` block are data for hydration: when the browser loads the application it reuses the ready markup and attaches handlers without re-creating it.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| public pages a search engine must find (catalog, articles) | SSR or prerender | client-only rendering |
| pages that do not change (about, documentation) | `RenderMode.Prerender` | rendering on every request |
| pages with user or request data | `RenderMode.Server` | prerender: the content goes stale |
| a closed part behind sign-in not needed by search engines | `RenderMode.Client` | SSR: load without benefit |
| an internal tool, no SEO needed | client rendering | SSR: complicates deployment |

Comparison with analogues: In [React](../../../react/modules/14-server-rendering/basics.en.md) server rendering follows the same scheme: render on the server and hydrate on the client. In Angular the mode is chosen for each route separately (`app.routes.server.ts`). The price of SSR is a server environment and the need to write code that is safe on the server: no `window` and `document` outside `afterNextRender`.

## Try it yourself

1. What does the scenario show if `window.innerWidth` is used in the constructor without a platform check?
2. Why is prerendering suited to the `about` page but not to `/live`?
3. What does hydration do if the markup from the server and the client does not match?

<details>
<summary>Answers</summary>

1. `window` is not defined on the server and rendering fails with an error. Such code is moved into `afterNextRender` or guarded with `isPlatformBrowser`.
2. `about` does not depend on the request: it is prepared once at build time and served as a file. `/live` depends on request headers and is rendered on every request (the `Server` mode).
3. The markup must match: on a mismatch hydration cannot pair the nodes and Angular reports an error (details in the [documentation](https://angular.dev/guide/hydration)). So the server and the browser print the same and differences are deferred to `afterNextRender`.

</details>

## Summary

- SSR returns ready HTML: the page is visible before JavaScript loads and is available to search engines.
- Hydration attaches handlers to ready markup and does not re-create it.
- The mode is chosen per route: `Client`, `Server` or `Prerender`.
- Code that touches `window`, `document` and sizes runs in `afterNextRender` or behind a platform check.
- The server and the browser must build the page the same way or hydration reports a mismatch.

**Next:** the page is displayed; dynamic parts and advanced dependency injection are in [module 17](../17-dynamic-components-and-advanced-di/basics.en.md) and protection from code injection is in [module 18](../18-security/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Server rendering in React](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Server-side rendering](https://angular.dev/guide/ssr)
- [Hydration](https://angular.dev/guide/hydration)
- [Incremental hydration](https://angular.dev/guide/incremental-hydration)
- [Preventing SSRF](https://angular.dev/best-practices/security#preventing-server-side-request-forgery-ssrf)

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
updated: 2026-12-08
---

# 16 · SSR and hydration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What the server does and how to choose a mode.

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

---
title: "16 · SSR and hydration"
lang: en
track: angular
kind: module
doc: overview
slug: 16-ssr-and-hydration
part: 3
levels: [1, 2, 3, 4]
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR and hydration

🌐 [Русский](overview.ru.md) · **English**

> With server-side rendering (SSR) the user receives ready HTML at once, and hydration attaches the client application to it without redrawing the page. The price: code must also work where there is no browser.

## In short

The server examples ran through `renderApplication` in Node.js, the client ones in jsdom. The build and requests were made against an `ng new --ssr` project (Angular 22.3) with a loopback server.

## Key ideas

- The mode is chosen per route: server, prerender or client.
- Hydration reuses the DOM.
- Browser APIs only after rendering in the browser.
- Server HTTP responses are handed to the client.
- Server and client HTML must match.

## Minimal example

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

## When to use and when not

| Page | Mode |
|---|---|
| same for every user (about, articles) | `Prerender` |
| depends on the request, matters for search | `Server` |
| an account area behind a login | `Client` |
| an internal app without search needs | SSR can be left out |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | why and render modes |
| [2. Advanced theory](advanced.en.md) | hydration, HTTP cache, server pitfalls |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 16-ssr-and-hydration level 5` |
| 6. Tests | not created yet — `/learn angular 16-ssr-and-hydration level 6` |

## Related materials

- [07 · Routing](../../modules/07-routing/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Server rendering in React](../../../react/modules/14-server-rendering/overview.en.md)
- [Angular security](../18-security/overview.en.md)

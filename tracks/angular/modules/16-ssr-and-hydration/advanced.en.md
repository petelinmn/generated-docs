---
title: "16 · SSR and hydration: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR and hydration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Hydration and code that runs on both sides.

## Hydration keeps the DOM

```ts
import { Component, signal } from '@angular/core';
import { bootstrapApplication, provideClientHydration } from '@angular/platform-browser';

// The body the server produced for this component.
document.body.innerHTML =
  '<!--nghm--><app-root ng-version="22.3.2" ngh="0" ng-server-context="other">' +
  '<h1>Hello</h1><button jsaction="click:;">go</button></app-root>' +
  '<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>';

@Component({ selector: 'app-root', template: `<h1>{{ title() }}</h1><button (click)="title.set('Clicked')">go</button>` })
class App {
  readonly title = signal('Hello');
}

const fromServer = document.querySelector('h1')!;
const app = await bootstrapApplication(App, { providers: [provideClientHydration()] });
await app.whenStable();
console.log('same <h1> node:', fromServer === document.querySelector('h1'));
document.querySelector('button')!.click();
await app.whenStable();
console.log(document.querySelector('h1')!.textContent);
app.destroy();
```

```text
Angular is running in development mode.
Angular hydrated 1 component(s) and 5 node(s), 0 component(s) were skipped. 0 defer block(s) were configured to use incremental hydration. Learn more at https://v22.angular.dev/guide/hydration.
same <h1> node: true
Clicked
```

## Without hydration

```ts
import { Component, signal } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

// The body the server produced for this component.
document.body.innerHTML =
  '<!--nghm--><app-root ng-version="22.3.2" ngh="0" ng-server-context="other">' +
  '<h1>Hello</h1><button jsaction="click:;">go</button></app-root>' +
  '<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>';

@Component({ selector: 'app-root', template: `<h1>{{ title() }}</h1><button (click)="title.set('Clicked')">go</button>` })
class App {
  readonly title = signal('Hello');
}

const fromServer = document.querySelector('h1')!;
const app = await bootstrapApplication(App);
await app.whenStable();
console.log('same <h1> node:', fromServer === document.querySelector('h1'));
document.querySelector('button')!.click();
await app.whenStable();
console.log(document.querySelector('h1')!.textContent);
app.destroy();
```

```text
Angular is running in development mode.
same <h1> node: false
Clicked
```

Angular threw away the server nodes and built new ones.

## A mismatch

```ts
import { Component } from '@angular/core';
import { bootstrapApplication, provideClientHydration } from '@angular/platform-browser';

// The server sent <h1>, the client template expects <h2>.
document.body.innerHTML =
  '<!--nghm--><app-root ngh="0"><h1>Hello</h1></app-root>' +
  '<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>';

@Component({ selector: 'app-root', template: `<h2>Hello</h2>` })
class App {}

console.error = () => {};
try {
  await bootstrapApplication(App, { providers: [provideClientHydration()] });
} catch (e) {
  console.log((e as Error).message.split('\n')[0]);
}
```

```text
NG0500: During hydration Angular expected <h2> but found <h1>.
```

## Browser APIs

```ts
import { afterNextRender, Component, signal, Type } from '@angular/core';
import { bootstrapApplication, BootstrapContext } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-bad', template: `width: {{ width }}` })
class Bad {
  protected readonly width = window.innerWidth; // no window on the server
}

@Component({ selector: 'app-good', template: `width: {{ width() }}` })
class Good {
  protected readonly width = signal<number | string>('unknown');
  constructor() {
    afterNextRender(() => this.width.set(window.innerWidth)); // browser only
  }
}

console.error = () => {}; // Angular logs the error as well as throwing it

for (const [type, tag] of [[Bad, 'app-bad'], [Good, 'app-good']] as const) {
  const bootstrap = (context: BootstrapContext) =>
    bootstrapApplication(type as Type<unknown>, { providers: [provideServerRendering()] }, context);
  try {
    const page = await renderApplication(bootstrap, { document: `<${tag}></${tag}>`, url: '/' });
    console.log(tag, '->', page.match(new RegExp(`<${tag}[^>]*>(.*?)</${tag}>`))?.[1]);
  } catch (e) {
    console.log(tag, '->', (e as Error).message);
  }
}
```

```text
app-bad -> window is not defined
Angular is running in development mode.
app-good -> width: unknown
```

Inject the `DOCUMENT` token instead of using the global `document`.

## The HTTP transfer cache

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

globalThis.fetch = async () => Response.json(['tea']); // stands in for the API

@Component({ selector: 'app-root', template: `{{ open() }} {{ secret() }}` })
class App {
  private readonly http = inject(HttpClient);
  readonly open = signal<string[]>([]);
  readonly secret = signal<string[]>([]);
  constructor() {
    this.http.get<string[]>('http://api.test/public').subscribe((v) => this.open.set(v));
    this.http
      .get<string[]>('http://api.test/private', { headers: { Authorization: 'Bearer x' } })
      .subscribe((v) => this.secret.set(v));
  }
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration(), provideHttpClient()] }, context);

const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
const state = JSON.parse(page.match(/<script id="ng-state"[^>]*>(.*?)<\/script>/)![1]);
for (const [key, entry] of Object.entries<any>(state)) {
  if (key !== '__nghData__') console.log('cached:', entry.u, JSON.stringify(entry.b));
}
```

```text
Angular is running in development mode.
cached: http://api.test/public ["tea"]
```

The request with `Authorization` did not get into the HTML. By default `GET` and `HEAD` without signs of private data are cached; `withHttpTransferCacheOptions` configures this.

## Related materials

- [Expert theory](expert.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Server rendering in React](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Server-side rendering](https://angular.dev/guide/ssr)
- [Hydration](https://angular.dev/guide/hydration)
- [Incremental hydration](https://angular.dev/guide/incremental-hydration)
- [Preventing SSRF](https://angular.dev/best-practices/security#preventing-server-side-request-forgery-ssrf)

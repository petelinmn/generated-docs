---
title: "15 · Performance: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-24
---

# 15 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 07](../07-routing/basics.en.md) split the application into pages and [module 12](../12-change-detection/basics.en.md) explained when a template updates. Now the question is speed: how to make a page open fast. By the end of the module the reader can:

- load the code of pages and heavy blocks on demand (`loadComponent`, `@defer`);
- set a bundle size budget and read the `ng build` report;
- choose the right `track` in `@for`.

## The model: a suitcase and hand luggage

The user opens a site and the browser downloads the application's JavaScript. The more code in the first load (the **initial bundle**), the longer the wait. **Lazy loading** splits the code into parts (chunks): what everybody needs travels in “hand luggage” and the rest is loaded later, on navigation to a page or when a block appears on the screen. The second source of slowness is extra work in the browser: redrawing and re-creating nodes that could have been kept.

```mermaid
flowchart LR
  B["ng build"] --> M["main chunk: the first load"]
  B --> L["lazy chunk: report page"]
  B --> D["deferred chunk: @defer block"]
  U["user"] -->|"opens /"| M
  U -->|"opens /report"| L
  U -->|"scrolls / clicks"| D
```

## Everything in one bundle

```ts
import { Routes } from '@angular/router';
import { Home } from './home';
import { Report } from './report';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'report', component: Report },
];
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
main-FUK6CBJS.js    | main          | 241.57 kB |                60.79 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 241.57 kB |                60.79 kB
```

## A lazy route

```ts
import { Routes } from '@angular/router';
import { Home } from './home';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'report', loadComponent: () => import('./report').then((m) => m.Report) },
];
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-2X4FM6DO.js   | -             | 110.40 kB |                33.22 kB
main-MRNZSVQO.js    | main          |  90.08 kB |                22.80 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 200.47 kB |                56.03 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-2QK3E2BY.js   | report        |  42.37 kB |                 6.39 kB
```

The report page went into a separate `report` chunk that loads on navigation to it.

## A defer block

```ts
import { Component } from '@angular/core';
import { Report } from './report';

@Component({
  selector: 'app-root',
  imports: [Report],
  template: `@defer (on interaction) { <app-report /> } @placeholder { <button>show</button> }`,
})
export class App {}
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-74I2A3AG.js   | -             | 120.52 kB |                36.10 kB
main-FYTWAL27.js    | main          |  90.00 kB |                22.85 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 210.52 kB |                58.96 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-DR6A4WMU.js   | report        |  42.37 kB |                 6.38 kB
```

Here the same report is split off without a route: the code loads after a click on the placeholder.

## Budgets

A CLI project sets an `initial` budget in `angular.json`: a warning from 500 kB, an error from 1 MB. With deliberately low values of 150 and 220 kB the build fails:

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
main-FUK6CBJS.js    | main          | 241.57 kB |                60.79 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 241.57 kB |                60.79 kB
▲ [WARNING] bundle initial exceeded maximum budget. Budget 150.00 kB was not met by 91.57 kB with a total of 241.57 kB.
X [ERROR] bundle initial exceeded maximum budget. Budget 220.00 kB was not met by 21.57 kB with a total of 241.57 kB.
```

## A scenario: a report on the dashboard and a list of orders

A heavy report on the dashboard is deferred with an `@defer` block: until the time comes the `@placeholder` is shown. In the second example the first row is removed from a list and two `track` ways are compared: by `id` and by index; for each it is checked whether the DOM node of the “Jam” row was reused.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A heavy part of the page: with @defer its code can be loaded later
@Component({ selector: 'app-sales-report', template: `<section>Sales report: 1 204 orders</section>` })
class SalesReport {}

@Component({
  selector: 'app-dashboard',
  imports: [SalesReport],
  template: `
    @defer (on timer(30ms)) {
      <app-sales-report />
    } @placeholder {
      <p>report is not loaded</p>
    }
  `,
})
class Dashboard {}

// Rendering a list: what happens to DOM nodes when the first row is removed
@Component({
  selector: 'app-rows',
  template: `
    <ul id="by-id">@for (r of rows(); track r.id) { <li>{{ r.title }}</li> }</ul>
    <ul id="by-index">@for (r of rows(); track $index) { <li>{{ r.title }}</li> }</ul>
  `,
})
class Rows {
  readonly rows = signal([{ id: 1, title: 'Tea' }, { id: 2, title: 'Jam' }, { id: 3, title: 'Honey' }]);
}

const d = await render(Dashboard);
console.log('at start:   ', html(d));
await sleep(80);
await d.whenStable();
console.log('after 80 ms:', html(d));

const fixture = await render(Rows);
const root = fixture.nativeElement as HTMLElement;
const nodes = (id: string) => Array.from(root.querySelectorAll(`#${id} li`));
const before = { byId: nodes('by-id'), byIndex: nodes('by-index') };

fixture.componentInstance.rows.update((rows) => rows.slice(1));       // remove "Tea"
await fixture.whenStable();
const after = { byId: nodes('by-id'), byIndex: nodes('by-index') };

console.log('track id:    "Jam" node reused =', after.byId[0] === before.byId[1], '| nodes left =', after.byId.length);
console.log('track $index: "Jam" node reused =', after.byIndex[0] === before.byIndex[1], '| first node now says', after.byIndex[0].textContent);

```

```text
at start:    <p>report is not loaded</p>
after 80 ms: <app-sales-report><section>Sales report: 1 204 orders</section></app-sales-report>
track id:    "Jam" node reused = true | nodes left = 2
track $index: "Jam" node reused = false | first node now says Jam
```

### Walkthrough

- At the start the placeholder `report is not loaded` is shown and after 80 ms (the `on timer(30ms)` condition is met) the report itself. The report code is loaded only when the condition fires; the size of the first load in a real project is checked by a build (see the sections “A lazy route” and “A defer block”).
- `track r.id`: after “Tea” is removed the “Jam” node remained the same object and the extra node was removed. This is a cheap update: Angular removed one node.
- `track $index`: the “Jam” node was not reused; the first node now shows “Jam”, that is Angular rewrote the text in the existing nodes and removed the last one. The result on the screen is the same but with rows with state or heavy nested components such a list loses the state of the rows.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a page not everyone needs (report, admin) | a lazy route `loadComponent` | loading in the initial bundle |
| a heavy block on a page (chart, editor) | `@defer` with a condition | a lazy route: it splits by pages |
| a list whose rows are added, removed, reordered | `@for` with `track` by identifier | `track $index` |
| controlling bundle growth | budgets in `angular.json` | an estimate by eye |
| slow work on a page | the browser profiler | blind optimisation |

Comparison with analogues: Angular lazy routes correspond to `React.lazy` and `Suspense` in [React](../../../react/modules/11-performance/basics.en.md); `@defer` adds loading conditions (`on viewport`, `on timer`, `when`). General measuring techniques are in [JavaScript performance](../../../javascript/modules/19-performance-and-memory/basics.en.md). For sites where first-paint speed and indexing matter server rendering is added ([module 16](../16-ssr-and-hydration/basics.en.md)).

## Try it yourself

1. What does the scenario print if `on timer(30ms)` is replaced with `on timer(500ms)` and checked after 80 ms?
2. When is `track $index` acceptable?
3. Which build report shows that a page became lazy?

<details>
<summary>Answers</summary>

1. Still `report is not loaded`: the condition has not been met and the block stays a placeholder.
2. When rows have no state and are not reordered, for example a list that is only appended to; for insertions, removals and sorting `track` by a stable identifier is needed.
3. In the “Lazy chunk files” section a separate file (`report`) appears and “Initial total” shrinks (section “A lazy route”).

</details>

## Summary

- The initial bundle is what is loaded on the first open; it is reduced with lazy loading.
- `loadComponent` splits code by routes and `@defer` by blocks inside a page.
- Size is controlled with budgets in `angular.json`: exceeding gives a warning or a build error.
- `track` by identifier keeps nodes when a list changes; `track $index` is only for simple lists.
- Optimisation starts with measuring.

**Next:** so that a page is visible before JavaScript loads the server can return ready markup. Server rendering and hydration are in [module 16](../16-ssr-and-hydration/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)
- [JavaScript performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [Deferred loading](https://angular.dev/guide/templates/defer)
- [Image optimization](https://angular.dev/guide/image-optimization)
- [Chrome DevTools profiling](https://angular.dev/best-practices/profiling-with-chrome-devtools)
- [Preloading strategies](https://angular.dev/api/router/PreloadAllModules)
- [Build budgets](https://angular.dev/reference/configs/workspace-config)

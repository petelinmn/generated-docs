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
updated: 2026-12-08
---

# 15 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Less code on the first load.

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

---
title: "15 · Performance: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Preloading, images and profiling.

## Preloading routes

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  PreloadAllModules, provideRouter, Router, RouterFeatures, RouterPreloader, withPreloading,
} from '@angular/router';

@Component({ template: `` })
class Page {}

async function run(label: string, ...features: RouterFeatures[]) {
  let loads = 0;
  TestBed.resetTestingModule().configureTestingModule({
    providers: [
      provideRouter(
        [
          { path: '', component: Page },
          { path: 'report', loadComponent: async () => (loads++, Page) },
        ],
        ...features,
      ),
    ],
  });
  const router = TestBed.inject(Router);
  // bootstrapApplication does this itself; a test has to.
  if (features.length) TestBed.inject(RouterPreloader).setUpPreloading();
  router.initialNavigation();
  await new Promise((resolve) => setTimeout(resolve, 50));
  console.log(label, 'loaded before visiting:', loads);
  await router.navigateByUrl('/report');
  console.log(label, 'loaded after visiting: ', loads);
}

await run('default');
await run('preload', withPreloading(PreloadAllModules));
```

```text
default loaded before visiting: 0
default loaded after visiting:  1
preload loaded before visiting: 1
preload loaded after visiting:  1
```

## NgOptimizedImage

```ts
import { NgOptimizedImage } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-images',
  imports: [NgOptimizedImage],
  template: `
    <img ngSrc="/hero.jpg" width="800" height="400" priority alt="hero" />
    <img ngSrc="/photo.jpg" width="200" height="100" alt="photo" />
  `,
})
class Images {}

console.log(html(await render(Images)).replaceAll('><', '>\n<').trim());
```

```text
<img ngsrc="/hero.jpg" width="800" height="400" priority="" alt="hero" loading="eager" fetchpriority="high" decoding="sync" ng-img="true" src="/hero.jpg">
<img ngsrc="/photo.jpg" width="200" height="100" alt="photo" loading="lazy" fetchpriority="auto" decoding="auto" ng-img="true" src="/photo.jpg">
```

An image with `priority` (usually the largest on screen) loads eagerly with high priority, the rest lazily. `width` and `height` are required (or `fill`): space is reserved in advance.

## Profiling

| Tool | What it shows |
|---|---|
| `ng build` | chunk sizes |
| `ng.enableProfiling()` in the console or `enableProfiling()` from `@angular/core` | an Angular track in the Performance panel, development mode only |
| Angular DevTools | the component tree and change detection profiles |
| Lighthouse | loading metrics |

> ⚠️ Check: Chrome profiling, Angular DevTools and Lighthouse are described from the documentation; no browser was run here.

## Pitfalls

- A single import of a component outside `@defer` brings it back into the initial bundle.
- Importing through a barrel (`index.ts`) can keep code in the main chunk.
- Nested `@defer` with the same trigger causes a request cascade.
- `@defer` for an immediately visible block causes layout shift.
- `track $index` on a reordered list moves state to the wrong rows.
- Preloading every route spends the user's traffic.
- On the server `@defer` renders the placeholder, not the content.

> ⚠️ Check: The points on barrels, cascades, layout shift, `$index` and the server come from the documentation; they were not run separately here.

## Interview questions

<details><summary>1. What makes a route lazy?</summary>

`loadComponent` or `loadChildren`.

→ [basics](basics.en.md#a-lazy-route)

</details>

<details><summary>2. When does `@defer (on interaction)` code load?</summary>

After interaction with the placeholder.

→ [basics](basics.en.md#a-defer-block)

</details>

<details><summary>3. What does exceeding `maximumError` do?</summary>

The build fails.

→ [basics](basics.en.md#budgets)

</details>

<details><summary>4. The default trigger?</summary>

`on idle`.

→ [advanced](advanced.en.md#triggers)

</details>

<details><summary>5. What does `track` preserve?</summary>

The DOM nodes of the same items.

→ [advanced](advanced.en.md#track-in-lists)

</details>

<details><summary>6. When does `computed` recompute?</summary>

When dependencies change.

→ [advanced](advanced.en.md#computations-in-a-template)

</details>

<details><summary>7. How to listen to a frequent event more cheaply?</summary>

Manually, changing a signal at a threshold.

→ [advanced](advanced.en.md#frequent-events)

</details>

<details><summary>8. What does `PreloadAllModules` do?</summary>

Loads lazy routes in advance.

→ [expert](expert.en.md#preloading-routes)

</details>

<details><summary>9. What does `priority` give?</summary>

Eager loading with high priority.

→ [expert](expert.en.md#ngoptimizedimage)

</details>

<details><summary>10. In which mode does the Angular track work?</summary>

Development only.

→ [expert](expert.en.md#profiling)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

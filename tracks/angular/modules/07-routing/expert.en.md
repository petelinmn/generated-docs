---
title: "07 · Routing: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Routing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Lazy loading, route providers and reference.

## Lazy loading

`reports.ts`:

```ts
import { Component } from '@angular/core';

console.log('reports chunk loaded');

@Component({ selector: 'app-reports', template: `Reports` })
export class Reports {}
```

`admin.routes.ts`:

```ts
import { Component } from '@angular/core';
import { Routes } from '@angular/router';

console.log('admin chunk loaded');

@Component({ selector: 'app-users', template: `Users` })
class Users {}

const routes: Routes = [{ path: 'users', component: Users }];
export default routes;
```

```ts
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

console.log('app started');

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'reports', loadComponent: () => import('./reports').then((m) => m.Reports) },
      { path: 'admin', loadChildren: () => import('./admin.routes') }, // default export
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

await harness.navigateByUrl('/reports');
console.log(harness.routeNativeElement!.textContent);
await harness.navigateByUrl('/admin/users');
console.log(TestBed.inject(Router).url, harness.routeNativeElement!.textContent);
```

```text
app started
reports chunk loaded
Reports
admin chunk loaded
/admin/users Users
```

The modules loaded only on navigation. In a build they become separate files.

## Route providers

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

const SECTION = new InjectionToken<string>('section', { factory: () => 'public' });

@Component({ template: `{{ section }}` })
class Page {
  protected readonly section = inject(SECTION);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'shop', component: Page },
      { path: 'admin', providers: [{ provide: SECTION, useValue: 'admin' }], children: [{ path: '', component: Page }] },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/shop', '/admin']) {
  await harness.navigateByUrl(url);
  console.log(url, harness.routeNativeElement!.textContent);
}
```

```text
/shop public
/admin admin
```

## Parameters and component reuse

```ts
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { map } from 'rxjs';

@Component({ selector: 'app-user', template: `snapshot {{ first }}, live {{ id() }}` })
class User {
  private readonly route = inject(ActivatedRoute);
  protected readonly first = this.route.snapshot.paramMap.get('id');
  protected readonly id = toSignal(this.route.paramMap.pipe(map((p) => p.get('id'))));
}

TestBed.configureTestingModule({ providers: [provideRouter([{ path: 'users/:id', component: User }])] });
const harness = await RouterTestingHarness.create();

await harness.navigateByUrl('/users/1');
console.log(harness.routeNativeElement!.textContent);
await harness.navigateByUrl('/users/2'); // the component is reused
console.log(harness.routeNativeElement!.textContent);
```

```text
snapshot 1, live 1
snapshot 1, live 2
```

A `snapshot` is a picture taken at creation. Read the `paramMap` stream or inputs.

## The page title

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, ResolveFn } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class Page {}

const orderTitle: ResolveFn<string> = (route) => `Order ${route.paramMap.get('id')}`;

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'cart', title: 'Your cart', component: Page },
      { path: 'orders/:id', title: orderTitle, component: Page },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/cart', '/orders/12']) {
  await harness.navigateByUrl(url);
  console.log(document.title);
}
```

```text
Your cart
Order 12
```

A common title format is defined by extending `TitleStrategy`.

## Reference

| Route property | Purpose |
|---|---|
| `path`, `component`, `children` | the basics |
| `redirectTo`, `pathMatch` | redirecting |
| `loadComponent`, `loadChildren` | lazy loading |
| `canActivate`, `canActivateChild` | may we enter |
| `canDeactivate` | may we leave |
| `canMatch` | does the route apply |
| `resolve` | data before display |
| `data`, `title`, `providers` | static data, title, dependencies |

| Guard return | Result |
|---|---|
| `true` | navigation goes on |
| `false` | cancelled |
| `UrlTree`, `RedirectCommand` | redirect |
| `Promise`, `Observable` | the first value is used |

Guards in one array start concurrently and the first non-`true` in array order decides. An `Observable` completing without a value fails the navigation. Preloading of lazy sections is enabled with `withPreloading(PreloadAllModules)`; central error handling with `withNavigationErrorHandler`.

> ⚠️ Check: `canActivateChild`, the order of concurrent guards, the empty `Observable`, preloading, `TitleStrategy` and the error handler come from the documentation; they were not run here.

## Pitfalls

- `products/:id` before `products/new` captures `new`.
- Parameters are always strings.
- `snapshot` does not update when moving between records of one route.
- A client-side guard protects no data: the API checks permissions itself.
- A static import of a lazily loaded component pulls it back into the main bundle.
- A server hosting a routed application must return `index.html` for any application path.
- A slow resolver looks like "the click does nothing": show an indicator.

> ⚠️ Check: The static import, server configuration and slow resolver cases were not run here.

## Interview questions

<details><summary>1. Which route wins?</summary>

The first match.

→ [basics](basics.en.md#routes)

</details>

<details><summary>2. What is needed for parameters as inputs?</summary>

`withComponentInputBinding()`.

→ [basics](basics.en.md#parameters-as-inputs)

</details>

<details><summary>3. Where does `**` go?</summary>

Last.

→ [basics](basics.en.md#route-order)

</details>

<details><summary>4. How is `navigateByUrl` different?</summary>

It takes a whole URL string.

→ [basics](basics.en.md#programmatic-navigation)

</details>

<details><summary>5. Why `pathMatch: 'full'`?</summary>

So the empty path does not match everything.

→ [advanced](advanced.en.md#redirects)

</details>

<details><summary>6. How to redirect from a guard?</summary>

Return a `UrlTree`.

→ [advanced](advanced.en.md#an-activation-guard)

</details>

<details><summary>7. What happens on `false` from `canMatch`?</summary>

The next route is tried.

→ [advanced](advanced.en.md#canmatch)

</details>

<details><summary>8. Does a resolver block navigation?</summary>

Yes.

→ [advanced](advanced.en.md#resolvers)

</details>

<details><summary>9. When does a lazy component load?</summary>

On first navigation.

→ [expert](expert.en.md#lazy-loading)

</details>

<details><summary>10. Why is the `snapshot` stale?</summary>

The component was reused.

→ [expert](expert.en.md#parameters-and-component-reuse)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)

## Sources

- [Define routes](https://angular.dev/guide/routing/define-routes)
- [Read route state](https://angular.dev/guide/routing/read-route-state)
- [Route guards](https://angular.dev/guide/routing/route-guards)
- [Data resolvers](https://angular.dev/guide/routing/data-resolvers)
- [Loading strategies](https://angular.dev/guide/routing/loading-strategies)
- [Redirecting](https://angular.dev/guide/routing/redirecting-routes)

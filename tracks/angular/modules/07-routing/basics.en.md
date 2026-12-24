---
title: "07 · Routing: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 07 · Routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

So far the examples had one page. A real application consists of several and the user moves between them by links and addresses. By the end of the module the reader can:

- describe routes and show a page in `<router-outlet>`;
- make links with `routerLink` and navigate from code through `Router`;
- receive path and query parameters as component inputs and close a page with a guard.

## The model: a map and signposts

A **route** connects an address path to a page component. The router reads the address, finds the first matching route and shows its component in the place of `<router-outlet>`, a “window” in the root template. The address can change without reloading the page: a `routerLink` does not load the site again but asks the router to swap the contents of the window. A **guard** is a function that decides whether to let the user onto a route.

```mermaid
flowchart LR
  U["URL /orders/42?tab=items"] --> R["Router: first matching route"]
  R --> G{"canActivate guard"}
  G -->|"true"| C["Order component (inputs id, tab)"]
  G -->|"UrlTree"| L["redirect to /login"]
  C --> O["router-outlet"]
```

## Routes

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Routes } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-home', template: `Home` })
class Home {}

@Component({ selector: 'app-about', template: `About` })
class About {}

@Component({ selector: 'app-missing', template: `Page not found` })
class Missing {}

const routes: Routes = [
  { path: '', component: Home },
  { path: 'about', component: About },
  { path: '**', component: Missing }, // always last
];

TestBed.configureTestingModule({ providers: [provideRouter(routes)] });
const harness = await RouterTestingHarness.create();

for (const url of ['/', '/about', '/nope']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', harness.routeNativeElement!.textContent);
}
```

```text
/ -> Home
/about -> About
/nope -> Page not found
```

In an application the routes go to `provideRouter(routes)` in `app.config.ts` and `<router-outlet />` goes into the root template. The `RouterTestingHarness` of the examples does the same in a test.

## Links

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { render, html } from './harness';

@Component({ selector: 'app-page', template: `page` })
class Page {}

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <a routerLink="/orders" routerLinkActive="on">Orders</a>
    <a [routerLink]="['/orders', 7]" routerLinkActive="on">Order 7</a>
    <router-outlet />
  `,
})
class App {}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'orders', component: Page }, { path: 'orders/:id', component: Page }])],
});
const fixture = await render(App);
await TestBed.inject(Router).navigateByUrl('/orders/7');
await fixture.whenStable();
console.log(html(fixture).replace(/<\/a>/g, '</a>\n').replace(/ routerlinkactive="on"| routerlink="[^"]*"/g, ''));
```

```text
<a href="/orders" class="on">Orders</a>
<a href="/orders/7" class="on">Order 7</a>
<router-outlet></router-outlet><app-page>page</app-page>
```

`routerLink` navigates without reloading the page. `routerLinkActive` also highlights ancestor links by default: for an exact match set `[routerLinkActiveOptions]="{ exact: true }"`.

## Parameters as inputs

```ts
import { Component, computed, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-user', template: `{{ label() }}` })
class User {
  readonly id = input.required<string>(); // path parameter
  readonly tab = input<string>(); // query parameter
  protected readonly label = computed(() => `user ${this.id()}, tab ${this.tab() ?? 'main'}`);

  constructor() {
    console.log('User created');
  }
}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'users/:id', component: User }], withComponentInputBinding())],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/users/1', '/users/2?tab=orders']) {
  await harness.navigateByUrl(url);
  console.log(harness.routeNativeElement!.textContent);
}
```

```text
User created
user 1, tab main
user 2, tab orders
```

`withComponentInputBinding()` binds path parameters, query parameters and route data to inputs. The component is not recreated when a parameter changes.

## Route order

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-details', template: `details of a product` })
class Details {}

@Component({ selector: 'app-create', template: `new product form` })
class Create {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'products/:id', component: Details },
      { path: 'products/new', component: Create }, // never reached
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
await harness.navigateByUrl('/products/new');
console.log(harness.routeNativeElement!.textContent);
```

```text
details of a product
```

Put a static path before a parameterised one.

## Programmatic navigation

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class Page {}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: '**', component: Page }])],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

await router.navigate(['/products', 5], { queryParams: { tab: 'specs' } });
console.log(router.url);

await router.navigate([], { queryParams: { page: 2 }, queryParamsHandling: 'merge' });
console.log(router.url);

await router.navigateByUrl('/a/b/c');
await router.navigate(['..', 'd'], { relativeTo: router.routerState.root.firstChild });
console.log(router.url);
```

```text
/products/5?tab=specs
/products/5?tab=specs&page=2
/a/b/d
```

## A scenario: shop pages and a guarded route

The shop has three pages: sign-in, the list of orders and an order page with a parameter. The list and the order page are closed by the guard function `requireLogin`: without signing in it returns a redirect URL. The path parameter and the query parameter reach the component as inputs.

```ts
import { Component, Service, computed, inject, input, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn, Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Service()
class Session {
  readonly signedIn = signal(false);
}

// A functional guard: lets the user in or returns a redirect
const requireLogin: CanActivateFn = () =>
  inject(Session).signedIn() ? true : inject(Router).createUrlTree(['/login']);

@Component({ selector: 'app-login', template: `Please sign in` })
class Login {}

@Component({ selector: 'app-orders', template: `Your orders` })
class Orders {}

@Component({ selector: 'app-order', template: `{{ label() }}` })
class Order {
  readonly id = input.required<string>();     // from the path :id
  readonly tab = input<string>();             // from the query ?tab=
  protected readonly label = computed(() => `order ${this.id()} / ${this.tab() ?? 'summary'}`);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter(
      [
        { path: 'login', component: Login },
        { path: 'orders', component: Orders, canActivate: [requireLogin] },
        { path: 'orders/:id', component: Order, canActivate: [requireLogin] },
        { path: '', redirectTo: 'orders', pathMatch: 'full' },
      ],
      withComponentInputBinding(),
    ),
  ],
});

const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);
const where = () => `${router.url} -> ${harness.routeNativeElement!.textContent}`;

await harness.navigateByUrl('/orders/42');
console.log('1.', where());                        // guard redirects

TestBed.inject(Session).signedIn.set(true);
await harness.navigateByUrl('/');
console.log('2.', where());                        // redirect "" -> orders

await harness.navigateByUrl('/orders/42?tab=items');
console.log('3.', where());

await router.navigate(['/orders', 43], { queryParams: { tab: 'items' } });
harness.detectChanges(); // the harness re-renders after navigation made from code
console.log('4.', where());

```

```text
1. /login -> Please sign in
2. /orders -> Your orders
3. /orders/42?tab=items -> order 42 / items
4. /orders/43?tab=items -> order 43 / items
```

### Walkthrough

- Point 1: the navigation to `/orders/42` without signing in did not finish: the guard returned `createUrlTree(['/login'])` and the router opened `/login`.
- Point 2: after signing in the address `/` worked as the redirect `'' → orders`; `pathMatch: 'full'` makes the empty path match only the whole address.
- Point 3: `:id` and `?tab=` reached the inputs `id` and `tab` thanks to `withComponentInputBinding()`; the component reads them as ordinary inputs ([module 04](../04-component-interaction/basics.en.md)).
- Point 4: `router.navigate(['/orders', 43], { queryParams })` built the address from parts and the parameter changed without gluing a string by hand.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| several pages in one application | routes and `router-outlet` | showing components manually with `@if` |
| a page with an identifier | a path parameter `:id` | an identifier in state that is lost on refresh |
| filters and tabs that must stay in the address | query parameters `?tab=` | local state |
| a closed part of the site | a `canActivate` guard | a check in every component |
| a site with pages indexed by search engines | routes with server rendering ([module 16](../16-ssr-and-hydration/basics.en.md)) | client-only rendering |

Comparison with analogues: The Angular router is built into the framework and checked by the compiler; in [React](../../../react/overview.en.md) the router is a separate library of choice. On a multi-page server-side site (classic server pages) every navigation loads a document again while in a single-page application (SPA) the browser receives one page and the router swaps its content.

## Try it yourself

1. What happens if `products/:id` and `products/new` are swapped?
2. Why is `pathMatch: 'full'` set on the redirect from the empty path?
3. How can the `tab` parameter be read if `withComponentInputBinding()` is not connected?

<details>
<summary>Answers</summary>

1. The address `products/new` matches the first route and `:id` becomes `new` (see “Route order”). Static paths go before parameterised ones.
2. The empty path is a prefix of any address; without `'full'` the redirect would apply to all addresses not matched by other routes.
3. Through `ActivatedRoute`: `inject(ActivatedRoute).snapshot.queryParamMap.get('tab')` or the `queryParamMap` stream.

</details>

## Summary

- A route is a path and a component; the list is passed to `provideRouter` and the page is shown in `<router-outlet>`.
- The first matching route wins: specific paths go above parameterised ones, `**` last.
- `routerLink` and `routerLinkActive` build links without a reload; from code navigation goes through `router.navigate`.
- `withComponentInputBinding()` passes path and query parameters and route data to component inputs.
- A `canActivate` guard returns `true` or a `UrlTree` for a redirect.

**Next:** pages need data from the server. How to request it with `HttpClient`, add headers and test requests is in [module 08](../08-http/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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

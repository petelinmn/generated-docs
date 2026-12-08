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
updated: 2026-12-08
---

# 07 · Routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Routes, links and parameters.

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

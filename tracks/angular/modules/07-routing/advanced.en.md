---
title: "07 · Routing: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Routing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Nesting, redirects, guards and data.

## Child routes

```ts
import { Component, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, RouterOutlet, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-shop', imports: [RouterOutlet], template: `<h1>Shop {{ shop() }}: </h1><router-outlet />` })
class Shop {
  readonly shop = input<string>();
}

@Component({ selector: 'app-item', template: `item {{ item() }} of {{ shop() }}` })
class Item {
  readonly item = input<string>();
  readonly shop = input<string>(); // inherited from the parent route
}

TestBed.configureTestingModule({
  providers: [
    provideRouter(
      [{ path: 'shops/:shop', component: Shop, children: [{ path: 'items/:item', component: Item }] }],
      withComponentInputBinding(),
    ),
  ],
});
const harness = await RouterTestingHarness.create();
await harness.navigateByUrl('/shops/north/items/5');
console.log(harness.routeNativeElement!.textContent);
```

```text
Shop north: item 5 of north
```

In version 22 a child route inherits the parent's parameters by default.

## Redirects

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class Page {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { path: 'home', component: Page },
      { path: 'news', redirectTo: 'blog' }, // prefix match keeps the rest
      { path: 'blog/:post', component: Page },
      { path: 'u/:id', redirectTo: ({ params }) => `/users/${params['id']}` },
      { path: 'users/:id', component: Page },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

for (const url of ['/', '/news/hello', '/u/9']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', router.url);
}
```

```text
/ -> /home
/news/hello -> /blog/hello
/u/9 -> /users/9
```

An empty-path redirect needs `pathMatch: 'full'`, otherwise the prefix matches everything.

## An activation guard

```ts
import { Component, inject, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Service()
class Session {
  readonly signedIn = signal(false);
}

const authGuard: CanActivateFn = (_route, state) => {
  const router = inject(Router);
  return inject(Session).signedIn() || router.createUrlTree(['/login'], { queryParams: { back: state.url } });
};

@Component({ template: `` })
class Page {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'login', component: Page },
      { path: 'account', component: Page, canActivate: [authGuard] },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

await harness.navigateByUrl('/account');
console.log(router.url);

TestBed.inject(Session).signedIn.set(true);
await harness.navigateByUrl('/account');
console.log(router.url);
```

```text
/login?back=%2Faccount
/account
```

To redirect, return a `UrlTree` rather than `false` plus a `navigate` call.

## A deactivation guard

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanDeactivateFn, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-editor', template: `editor` })
class Editor {
  dirty = true;
}

@Component({ selector: 'app-list', template: `list` })
class List {}

const unsaved: CanDeactivateFn<Editor> = (editor) => !editor.dirty;

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'edit', component: Editor, canDeactivate: [unsaved] },
      { path: 'list', component: List },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);
const editor = await harness.navigateByUrl('/edit', Editor);

console.log(await router.navigateByUrl('/list'), router.url);
editor.dirty = false;
console.log(await router.navigateByUrl('/list'), router.url);
```

```text
false /edit
true /list
```

## canMatch

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn, CanMatchFn, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

let beta = false;
const isBeta: CanMatchFn = () => beta;

@Component({ selector: 'app-new-dashboard', template: `new dashboard` })
class NewDashboard {}

@Component({ selector: 'app-old-dashboard', template: `old dashboard` })
class OldDashboard {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'dashboard', component: NewDashboard, canMatch: [isBeta] },
      { path: 'dashboard', component: OldDashboard }, // fallback
      { path: 'blocked', component: OldDashboard, canActivate: [(() => false) as CanActivateFn] },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

await harness.navigateByUrl('/dashboard');
console.log(harness.routeNativeElement!.textContent);
console.log('canActivate false:', await router.navigateByUrl('/blocked'), router.url);

beta = true;
await router.navigateByUrl('/blocked');
await harness.navigateByUrl('/dashboard?v=2');
console.log(harness.routeNativeElement!.textContent);
```

```text
old dashboard
canActivate false: false /dashboard
new dashboard
```

A `false` from `canMatch` does not cancel navigation: the router tries the next route. A `false` from `canActivate` does cancel.

## Resolvers

```ts
import { Component, inject, input, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, RedirectCommand, ResolveFn, Router, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { catchError, of, throwError } from 'rxjs';

@Service()
class Users {
  load(id: string) {
    return id === '1' ? of({ name: 'Ann' }) : throwError(() => new Error('404'));
  }
}

const userResolver: ResolveFn<{ name: string } | RedirectCommand> = (route) => {
  const router = inject(Router);
  return inject(Users)
    .load(route.paramMap.get('id')!)
    .pipe(catchError(() => of(new RedirectCommand(router.parseUrl('/missing')))));
};

@Component({ template: `{{ user().name }}` })
class UserPage {
  readonly user = input.required<{ name: string }>();
}

@Component({ template: `no such user` })
class MissingPage {}

TestBed.configureTestingModule({
  providers: [
    provideRouter(
      [
        { path: 'users/:id', component: UserPage, resolve: { user: userResolver } },
        { path: 'missing', component: MissingPage },
      ],
      withComponentInputBinding(),
    ),
  ],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/users/1', '/users/2']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', TestBed.inject(Router).url, harness.routeNativeElement!.textContent);
}
```

```text
/users/1 -> /users/1 Ann
/users/2 -> /missing no such user
```

Navigation waits for the resolver. An unhandled error in it fails the navigation.

## Related materials

- [Expert theory](expert.en.md)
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

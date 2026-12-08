---
title: "07 · Routing"
lang: en
track: angular
kind: module
doc: overview
slug: 07-routing
part: 1
levels: [1, 2, 3, 4]
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Routing

🌐 [Русский](overview.ru.md) · **English**

> The router matches the URL against a list of routes and shows the matching component in `<router-outlet>`. Guards decide whether navigation may happen, resolvers prepare data and lazy routes load code on demand.

## In short

Navigation is exercised through `RouterTestingHarness` on Angular 22.3.2.

## Key ideas

- The first matching route wins.
- Parameters can arrive directly in component inputs.
- A guard returns `true`, `false` or a redirect target.
- `loadComponent` and `loadChildren` defer code loading.
- Guards do not replace server-side authorization.

## Minimal example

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

## When to use and when not

| Task | Tool |
|---|---|
| Application pages | `Routes` and `router-outlet` |
| The address of a record | an `:id` parameter |
| Filters, page, tab | query parameters |
| A restricted area | `canActivate` or `canMatch` |
| An unsaved form | `canDeactivate` |
| A rarely visited section | lazy loading |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | routes, parameters, links |
| [2. Advanced theory](advanced.en.md) | guards, resolvers, lazy loading |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 07-routing level 5` |
| 6. Tests | not created yet — `/learn angular 07-routing level 6` |

## Related materials

- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)
- [Angular HTTP](../08-http/overview.en.md)
- [Angular state management](../11-state-management/overview.en.md)
- [Angular performance](../15-performance/overview.en.md)
- [Angular SSR and hydration](../16-ssr-and-hydration/overview.en.md)

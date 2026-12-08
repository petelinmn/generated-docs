---
title: "17 · Dynamic components and advanced DI: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Dynamic components and advanced DI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Environment injectors, lookup up the tree and pitfalls.

## An environment injector

```ts
import {
  createEnvironmentInjector, DestroyRef, EnvironmentInjector, inject, Injectable, InjectionToken,
  runInInjectionContext,
} from '@angular/core';
import { TestBed } from '@angular/core/testing';

const TENANT = new InjectionToken<string>('tenant');

@Injectable()
class Session {
  readonly tenant = inject(TENANT);
  constructor() {
    inject(DestroyRef).onDestroy(() => console.log('closed', this.tenant));
  }
}

const root = TestBed.inject(EnvironmentInjector);
const child = createEnvironmentInjector([Session, { provide: TENANT, useValue: 'acme' }], root);

runInInjectionContext(child, () => console.log('open', inject(Session).tenant));
child.destroy(); // its services are destroyed with it
```

```text
open acme
closed acme
```

## Route providers

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

const SECTION = new InjectionToken<string>('section', { factory: () => 'root' });

@Component({ template: `section: {{ section }}` })
class Page {
  protected readonly section = inject(SECTION);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'home', component: Page },
      {
        path: 'admin',
        providers: [{ provide: SECTION, useValue: 'admin' }], // for this subtree only
        children: [{ path: 'users', component: Page }],
      },
    ]),
  ],
});

const harness = await RouterTestingHarness.create();
for (const url of ['/home', '/admin/users']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', harness.routeNativeElement!.textContent);
}
```

```text
/home -> section: root
/admin/users -> section: admin
```

## Communication through an ancestor

```ts
import { Component, Directive, inject } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appTabs]' })
class Tabs {
  private next = 0;
  register(): number {
    return ++this.next;
  }
}

@Component({ selector: 'app-tab', template: `tab {{ number }};` })
class Tab {
  // The nearest ancestor with the directive; optional outside a tab group.
  private readonly tabs = inject(Tabs, { optional: true });
  protected readonly number = this.tabs?.register() ?? 'standalone';
}

@Component({
  selector: 'app-page',
  imports: [Tabs, Tab],
  template: `<div appTabs><app-tab /><app-tab /></div> <div appTabs><app-tab /></div> <app-tab />`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<div apptabs=""><app-tab>tab 1;</app-tab><app-tab>tab 2;</app-tab></div><div apptabs=""><app-tab>tab 1;</app-tab></div><app-tab>tab standalone;</app-tab>
```

## Reference

| Tool | Where in the tree | Who destroys it |
|---|---|---|
| `NgComponentOutlet` | in place in the template | Angular |
| `ViewContainerRef.createComponent` | next to the anchor | you or the container |
| `createComponent` + `attachView` | anywhere | you |
| `ViewContainerRef.createEmbeddedView` | a template next to the anchor | you or the container |

| Creation option | Purpose |
|---|---|
| `bindings` | `inputBinding`, `outputBinding`, `twoWayBinding` |
| `directives` | directives on the host |
| `injector`, `environmentInjector` | where dependencies come from |
| `projectableNodes` | content for `ng-content` |
| `index` | position in the container |

| Injector | Created |
|---|---|
| element | for a component or directive with `providers` |
| environment | the application, a route with `providers`, `createEnvironmentInjector` |
| plain `Injector.create` | by hand, to pass individual values |

> ⚠️ Check: `createEmbeddedView`, `twoWayBinding`, `projectableNodes` and `index` are named from the API; they were not run here.

## Pitfalls

- Without `attachView` a hand-created component never updates.
- A forgotten `destroy` keeps the component and its subscriptions alive.
- `ref.instance.value = x` bypasses inputs: use `bindings` or `setInput`.
- A typo in an input name inside `inputs` is not caught by the compiler.
- Without `multi: true` the second provider replaces the first.
- A dynamic component still ships in the bundle if imported statically.
- A template's dependencies come from the injector where `ng-template` is declared, not where it is inserted.

> ⚠️ Check: The points on a typo in `inputs`, the bundle, memory and the template injector were not run separately here.

## Interview questions

<details><summary>1. How to show a component whose class is in a variable?</summary>

`NgComponentOutlet`.

→ [basics](basics.en.md#ngcomponentoutlet)

</details>

<details><summary>2. How to listen to an output of a created component?</summary>

`outputBinding`.

→ [basics](basics.en.md#creating-from-code)

</details>

<details><summary>3. What is `$implicit`?</summary>

The value for a bare `let-x`.

→ [basics](basics.en.md#a-template-from-the-caller)

</details>

<details><summary>4. Why `attachView`?</summary>

So the component is checked.

→ [advanced](advanced.en.md#a-component-outside-the-tree)

</details>

<details><summary>5. How to add a directive at creation?</summary>

With the `directives` option.

→ [advanced](advanced.en.md#directives-on-a-created-component)

</details>

<details><summary>6. How to give each instance its own value?</summary>

With its own `Injector`.

→ [advanced](advanced.en.md#a-custom-injector-per-instance)

</details>

<details><summary>7. What does `multi: true` give?</summary>

An array of all values.

→ [advanced](advanced.en.md#a-registry-via-a-multi-provider)

</details>

<details><summary>8. What happens on injector `destroy`?</summary>

Its services are destroyed.

→ [expert](expert.en.md#an-environment-injector)

</details>

<details><summary>9. Where do route `providers` apply?</summary>

In that route and its children.

→ [expert](expert.en.md#route-providers)

</details>

<details><summary>10. How not to fail without the ancestor?</summary>

`{ optional: true }`.

→ [expert](expert.en.md#communication-through-an-ancestor)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Composition in React](../../../react/modules/02-props-and-composition/overview.en.md)
- [Dependency injection in design](../../../software-design/modules/07-dependency-injection/overview.en.md)

## Sources

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)

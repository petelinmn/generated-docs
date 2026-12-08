---
title: "05 · Dependency injection: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Dependency injection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Lookup options, viewProviders and reference.

## inject options

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { render, html } from './harness';

const NAME = new InjectionToken<string>('name');
const MISSING = new InjectionToken<string>('missing');

@Component({
  selector: 'app-child',
  providers: [{ provide: NAME, useValue: 'child' }],
  template: `{{ own }} / {{ self }} / {{ parent }} / {{ missing }}`,
})
class Child {
  protected readonly own = inject(NAME);
  protected readonly self = inject(NAME, { self: true });
  protected readonly parent = inject(NAME, { skipSelf: true });
  protected readonly missing = String(inject(MISSING, { optional: true }));
}

@Component({
  selector: 'app-root',
  imports: [Child],
  providers: [{ provide: NAME, useValue: 'parent' }],
  template: `<app-child />`,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-child>child / child / parent / null</app-child>
```

## viewProviders

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { render, html } from './harness';

const WHO = new InjectionToken<string>('who', { factory: () => 'root' });

@Component({ selector: 'app-probe', template: `{{ who }}` })
class Probe {
  protected readonly who = inject(WHO);
}

@Component({
  selector: 'app-box',
  imports: [Probe],
  viewProviders: [{ provide: WHO, useValue: 'box' }],
  template: `view: <app-probe /> content: <ng-content />`,
})
class Box {}

@Component({ selector: 'app-root', imports: [Box, Probe], template: `<app-box><app-probe /></app-box>` })
class App {}

console.log(html(await render(App)));
```

```text
<app-box>view: <app-probe>box</app-probe> content: <app-probe>root</app-probe></app-box>
```

`viewProviders` are visible only to the component's own template, not to projected content.

## Your own inject functions

```ts
import { assertInInjectionContext, Component, DestroyRef, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// A reusable function that depends on the context of its caller.
function injectTicker() {
  assertInInjectionContext(injectTicker);
  const ticks = signal(0);
  inject(DestroyRef).onDestroy(() => console.log('ticker stopped'));
  return ticks;
}

@Component({ selector: 'app-clock', template: `` })
class Clock {
  readonly ticks = injectTicker();
}

const fixture = TestBed.createComponent(Clock);
console.log(fixture.componentInstance.ticks());
fixture.destroy();
```

```text
0
ticker stopped
```

## Circular dependencies

```ts
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class A {
  readonly b: unknown = inject(B);
}

@Service()
class B {
  readonly a: unknown = inject(A);
}

try {
  TestBed.inject(A);
} catch (e) {
  console.log((e as Error).message.split('.')[0]);
}
```

```text
NG0200: Circular dependency detected for `A`
```

## Reference

| Form | Meaning |
|---|---|
| `@Service()` | an application singleton, tree-shakable |
| `@Service({ autoProvided: false })` | list it in `providers` yourself |
| `@Service({ factory })` | a factory creates the value |
| a `Class` in `providers` | the same as `{ provide: Class, useClass: Class }` |
| `useClass`, `useValue`, `useFactory`, `useExisting` | how to obtain the value |
| `multi: true` | collect into an array |
| `{ optional, self, skipSelf, host }` | how to search |
| `runInInjectionContext(injector, fn)` | run inside a context |

Lookup order: element injectors from the requester upwards, then environment injectors (route, application, platform); if none has it, an error, or `null` with `optional`. A route may have its own `providers`; see routing in the [roadmap](../../overview.en.md).

> ⚠️ Check: `@Service({ factory })`, `host` and route injectors come from the documentation and the typings; they were not run here.

## Pitfalls

- A service added to a component's `providers` "just in case" stops being shared.
- A TypeScript interface cannot be a token: it does not exist at run time.
- Two `InjectionToken`s with the same description are different keys.
- `inject` after an `await` or inside a handler throws `NG0203`.
- A second provider without `multi` silently replaces the first.
- A root service lives as long as the application: its subscriptions never end by themselves.
- Providers in `app.config` override `providedIn: 'root'`.

> ⚠️ Check: Replacement without `multi`, the `await` case and root service lifetime were not run here.

## Interview questions

<details><summary>1. How many instances does `@Service()` have?</summary>

One per application.

→ [basics](basics.en.md#a-service)

</details>

<details><summary>2. Is constructor injection allowed in `@Service`?</summary>

No.

→ [basics](basics.en.md#service-and-injectable)

</details>

<details><summary>3. Where to call `inject`?</summary>

In an injection context.

→ [basics](basics.en.md#where-inject-may-be-called)

</details>

<details><summary>4. How to replace a service in a test?</summary>

With a provider in `TestBed`.

→ [basics](basics.en.md#replacing-in-tests)

</details>

<details><summary>5. How does `useExisting` differ from `useClass`?</summary>

It gives the same instance.

→ [advanced](advanced.en.md#useclass-versus-useexisting)

</details>

<details><summary>6. What does a `multi` token return?</summary>

An array.

→ [advanced](advanced.en.md#multiple-values)

</details>

<details><summary>7. Which provider wins?</summary>

The nearest one up the tree.

→ [advanced](advanced.en.md#the-injector-hierarchy)

</details>

<details><summary>8. When is a component service destroyed?</summary>

With the component.

→ [advanced](advanced.en.md#an-instance-per-component)

</details>

<details><summary>9. What does `optional` give?</summary>

`null` instead of an error.

→ [expert](expert.en.md#inject-options)

</details>

<details><summary>10. Does projected content see `viewProviders`?</summary>

No.

→ [expert](expert.en.md#viewproviders)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [Dependency injection as a principle](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [DI in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [Dependency injection](https://angular.dev/guide/di)
- [Defining providers](https://angular.dev/guide/di/defining-dependency-providers)
- [Hierarchical injection](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [Injection context](https://angular.dev/guide/di/dependency-injection-context)
- [Service API](https://angular.dev/api/core/Service)

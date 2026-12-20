---
title: "05 · Dependency injection"
lang: en
track: angular
kind: module
doc: overview
slug: 05-dependency-injection
part: 1
levels: [1, 2, 3, 4]
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Dependency injection

🌐 [Русский](overview.ru.md) · **English**

> A component does not create its dependencies, it asks for them: `inject(Cart)`. Where the provider is declared determines how many instances exist and who sees them.

## In short

All provider forms and hierarchy lookups are checked by running on Angular 22.3.2.

## Key ideas

- `@Service()` makes a service application-wide.
- `inject()` works only in an injection context.
- A component provider creates a separate instance per component.
- An `InjectionToken` is the key for values and interfaces.
- Lookup goes upwards: element injectors first, then application ones.

## Minimal example

```ts
import { Component, computed, inject, Service, signal } from '@angular/core';
import { render, html } from './harness';

@Service()
class Cart {
  private readonly items = signal<string[]>([]);
  readonly count = computed(() => this.items().length);

  add(item: string): void {
    this.items.update((items) => [...items, item]);
  }
}

@Component({ selector: 'app-badge', template: `<b>{{ cart.count() }}</b>` })
class Badge {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-product', template: `<button (click)="cart.add('tea')">Buy</button>` })
class Product {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-root', imports: [Badge, Product], template: `<app-badge /><app-product />` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-badge><b>0</b></app-badge><app-product><button>Buy</button></app-product>
<app-badge><b>1</b></app-badge><app-product><button>Buy</button></app-product>
```

## When to use and when not

| Task | Solution |
|---|---|
| Shared state and logic | `@Service()` |
| An instance per component | component `providers` |
| A setting, string or function | `InjectionToken` |
| Swapping an implementation | `useClass`, `useValue` |
| A set of extensions | `multi: true` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | services, inject, providers |
| [2. Advanced theory](advanced.en.md) | tokens, the injector hierarchy, inject options |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 05-dependency-injection level 5` |
| 6. Tests | not created yet — `/learn angular 05-dependency-injection level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [Dependency injection as a principle](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [DI in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Angular directives and pipes](../06-directives-and-pipes/overview.en.md)
- [Angular routing](../07-routing/overview.en.md)
- [Angular state management](../11-state-management/overview.en.md)
- [Angular testing](../13-testing/overview.en.md)
- [Angular dynamic components and DI](../17-dynamic-components-and-advanced-di/overview.en.md)
- [Angular architecture](../19-architecture/overview.en.md)
- C# counterpart: [DI, Options and Configuration catalog](../../../csharp/modules/13a-di-options-configuration-catalog/overview.en.md)

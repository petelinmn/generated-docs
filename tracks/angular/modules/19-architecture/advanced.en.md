---
title: "19 · Application architecture: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 19 · Application architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Boundaries between parts of the application.

## Depending on an abstraction

```ts
import { inject, Injectable, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// What the feature needs, in its own words.
abstract class OrderRepository {
  abstract total(userId: number): Promise<number>;
}

@Service()
class Discounts {
  private readonly orders = inject(OrderRepository);
  async rate(userId: number): Promise<number> {
    return (await this.orders.total(userId)) > 100 ? 0.1 : 0;
  }
}

// An adapter; a real one would use HttpClient.
@Injectable()
class MemoryOrders extends OrderRepository {
  async total(userId: number): Promise<number> {
    return userId === 1 ? 250 : 20;
  }
}

TestBed.configureTestingModule({ providers: [{ provide: OrderRepository, useClass: MemoryOrders }] });
const discounts = TestBed.inject(Discounts);
console.log(await discounts.rate(1), await discounts.rate(2));
```

```text
0.1 0
```

An abstract class serves as both the type and the injection token.

## A provide function

```ts
import {
  EnvironmentProviders, inject, InjectionToken, makeEnvironmentProviders, provideAppInitializer, Service,
} from '@angular/core';
import { TestBed } from '@angular/core/testing';

interface AnalyticsConfig {
  app: string;
}
const CONFIG = new InjectionToken<AnalyticsConfig>('analytics');

@Service()
class Analytics {
  private readonly config = inject(CONFIG);
  event(name: string): void {
    console.log(`[${this.config.app}] ${name}`);
  }
}

// The only thing the application has to know about the feature.
export function provideAnalytics(config: AnalyticsConfig): EnvironmentProviders {
  return makeEnvironmentProviders([
    { provide: CONFIG, useValue: config },
    provideAppInitializer(() => inject(Analytics).event('started')),
  ]);
}

TestBed.configureTestingModule({ providers: [provideAnalytics({ app: 'shop' })] });
TestBed.inject(Analytics).event('checkout');
```

```text
[shop] started
[shop] checkout
```

## Where such providers are allowed

```ts
import { Component, EnvironmentProviders, makeEnvironmentProviders } from '@angular/core';

const provideFeature = (): EnvironmentProviders => makeEnvironmentProviders([]);

@Component({ selector: 'app-x', providers: [provideFeature()], template: `` })
export class X {}
```

```text
main.ts:5:45 - error TS2322: Type 'EnvironmentProviders' is not assignable to type 'Provider'.

5 @Component({ selector: 'app-x', providers: [provideFeature()], template: `` })
                                              ~~~~~~~~~~~~~~~~
```

`EnvironmentProviders` go into the application or a route, not a component.

## Central error handling

```ts
import { Component, ErrorHandler, Injectable } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Injectable()
class Reporter implements ErrorHandler {
  handleError(error: unknown): void {
    console.log('report:', (error as Error).message);
  }
}

@Component({ selector: 'app-pay', template: `<button (click)="pay()">pay</button>` })
class Pay {
  pay(): void {
    throw new Error('gateway is down');
  }
}

TestBed.configureTestingModule({
  providers: [{ provide: ErrorHandler, useClass: Reporter }],
  rethrowApplicationErrors: false, // tests rethrow by default
});
const fixture = TestBed.createComponent(Pay);
await fixture.whenStable();
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
console.log('the application is still running');
```

```text
report: gateway is down
the application is still running
```

## Related materials

- [Expert theory](expert.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [11 · State management](../../modules/11-state-management/overview.en.md)
- [17 · Dynamic components and DI](../../modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)

---
title: "13 · Testing: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-24
---

# 13 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Previous modules created code and this one checks it. By the end of the module the reader can:

- write a component and service test in a `*.spec.ts` file and read a failure report;
- replace a dependency in `TestBed` and avoid calling a real server;
- pass an input to a component and catch its event with `inputBinding` and `outputBinding`.

## The model: a test bench

A **test** is a program that creates a part of the application in an isolated environment, performs an action and compares the result with the expected one. `TestBed` is the bench: it assembles an injector ([module 05](../05-dependency-injection/basics.en.md)) and creates components as the application does but with replacements. A test has three steps: arrange, act, assert. The Vitest test runner finds `*.spec.ts` files, runs each `it` separately and shows the expected and received values on failure.

```mermaid
flowchart LR
  A["TestBed: providers with fakes"] --> B["create service / component"]
  B --> C["act: call a method, click"]
  C --> D["assert: expect(...)"]
  D --> E["new injector for the next test"]
```

## A first component test

The file is named `*.spec.ts`; `describe`, `it`, `expect` and `vi` are available without imports.

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-counter', template: `<button (click)="n.set(n() + 1)">{{ n() }}</button>` })
class Counter {
  readonly n = signal(0);
}

describe('Counter', () => {
  it('counts clicks', async () => {
    const fixture = TestBed.createComponent(Counter);
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;

    button.click();
    await fixture.whenStable();

    expect(button.textContent).toBe('1');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Counter > counts clicks
Test Files  1 passed (1)
Tests  1 passed (1)
```

## What a failure looks like

```ts
describe('totals', () => {
  it('adds', () => {
    expect([1, 2]).toEqual([1, 3]);
  });
});
```

```text
× |my-app| src/demo.spec.ts > totals > adds
Test Files  1 failed (1)
Tests  1 failed (1)
AssertionError: expected [ 1, 2 ] to deeply equal [ 1, 3 ]
- Expected
+ Received
-   3,
+   2,
```

`Expected` is what the test expected, `Received` is what it got.

## A service

```ts
import { Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Cart {
  private readonly list = signal<number[]>([]);
  readonly items = this.list.asReadonly();
  add(price: number): void {
    if (price <= 0) throw new Error('price must be positive');
    this.list.update((l) => [...l, price]);
  }
}

describe('Cart', () => {
  let cart: Cart;
  beforeEach(() => (cart = TestBed.inject(Cart))); // a new injector for every test

  it('keeps added prices', () => {
    cart.add(5);
    expect(cart.items()).toEqual([5]);
  });

  it('starts empty again', () => {
    expect(cart.items()).toEqual([]);
  });

  it('rejects a bad price', () => {
    expect(() => cart.add(0)).toThrowError('price must be positive');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Cart > keeps added prices
✓ |my-app| src/demo.spec.ts > Cart > starts empty again
✓ |my-app| src/demo.spec.ts > Cart > rejects a bad price
Test Files  1 passed (1)
Tests  3 passed (3)
```

Every test gets a new injector, so state does not leak.

## Inputs and outputs

```ts
import { Component, input, inputBinding, output, outputBinding, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-item', template: `<button (click)="removed.emit(name())">{{ name() }}</button>` })
class Item {
  readonly name = input.required<string>();
  readonly removed = output<string>();
}

describe('Item', () => {
  it('renders the input and emits the output', async () => {
    const name = signal('tea');
    const removed = vi.fn();
    const fixture = TestBed.createComponent(Item, {
      bindings: [inputBinding('name', name), outputBinding('removed', removed)],
    });
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    expect(button.textContent).toBe('tea');

    name.set('jam');
    await fixture.whenStable();
    button.click();

    expect(removed).toHaveBeenCalledExactlyOnceWith('jam');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Item > renders the input and emits the output
Test Files  1 passed (1)
Tests  1 passed (1)
```

## A pipe without TestBed

```ts
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'initials' })
class InitialsPipe implements PipeTransform {
  transform(name: string): string {
    return name.split(' ').map((part) => part[0]).join('');
  }
}

describe('InitialsPipe', () => {
  it.each([
    ['Ada Lovelace', 'AL'],
    ['Grace', 'G'],
  ])('%s -> %s', (name, expected) => {
    expect(new InitialsPipe().transform(name)).toBe(expected); // no TestBed needed
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > InitialsPipe > Ada Lovelace -> AL
✓ |my-app| src/demo.spec.ts > InitialsPipe > Grace -> G
Test Files  1 passed (1)
Tests  2 passed (2)
```

## A scenario: tests of the cart and an order line

The tests cover a cart service that depends on a discount server and an order line component. The real discount server throws an exception so the tests replace it with a `useValue` provider. The tests are run by Vitest; `describe`, `it`, `expect` and `vi` are available without imports.

`cart.spec.ts`:

```ts
import { Component, Service, computed, inject, input, inputBinding, output, outputBinding, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// The code under test
@Service()
class Discounts {
  rate(code: string): number {
    throw new Error('real server call');   // must never run in a unit test
  }
}

@Service()
class Cart {
  private readonly discounts = inject(Discounts);
  private readonly list = signal<number[]>([]);
  readonly items = this.list.asReadonly();
  readonly code = signal('');
  readonly total = computed(() => this.list().reduce((s, p) => s + p, 0) * (1 - this.discounts.rate(this.code())));

  add(price: number): void {
    if (price <= 0) throw new Error('price must be positive');
    this.list.update((l) => [...l, price]);
  }
}

@Component({ selector: 'app-line', template: `<button (click)="removed.emit(title())">{{ title() }}</button>` })
class Line {
  readonly title = input.required<string>();
  readonly removed = output<string>();
}

// The tests
describe('Cart', () => {
  let cart: Cart;
  beforeEach(() => {
    // replace the real dependency with a fake one
    TestBed.configureTestingModule({ providers: [{ provide: Discounts, useValue: { rate: (c: string) => (c === 'SALE' ? 0.1 : 0) } }] });
    cart = TestBed.inject(Cart);
  });

  it('sums prices without a code', () => {
    cart.add(40);
    cart.add(60);
    expect(cart.total()).toBe(100);
  });

  it('applies a discount by code', () => {
    cart.add(100);
    cart.code.set('SALE');
    expect(cart.total()).toBe(90);
  });

  it.each([0, -5])('rejects the price %s', (price) => {
    expect(() => cart.add(price)).toThrowError('price must be positive');
  });
});

describe('Line', () => {
  it('shows the title and reports a click', async () => {
    const title = signal('Tea');
    const removed = vi.fn();
    const fixture = TestBed.createComponent(Line, {
      bindings: [inputBinding('title', title), outputBinding('removed', removed)],
    });
    await fixture.whenStable();
    const button = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    expect(button.textContent).toBe('Tea');

    title.set('Jam');
    await fixture.whenStable();
    button.click();
    expect(removed).toHaveBeenCalledExactlyOnceWith('Jam');
  });
});

```

```text
 ✓ src/cart.spec.ts > Cart > sums prices without a code
 ✓ src/cart.spec.ts > Cart > applies a discount by code
 ✓ src/cart.spec.ts > Cart > rejects the price 0
 ✓ src/cart.spec.ts > Cart > rejects the price -5
 ✓ src/cart.spec.ts > Line > shows the title and reports a click
 Test Files  1 passed (1)
      Tests  5 passed (5)
```

### Walkthrough

- Four service tests and one component test passed. `it.each([0, -5])` produced two tests from one entry.
- `beforeEach` creates a new injector for each test: the cart state of one test does not leak into another.
- The `useValue` provider replaced `Discounts`: if the replacement had not worked the real implementation would have thrown `real server call`.
- `inputBinding` and `outputBinding` pass values and a listener without a parent component; `vi.fn()` records calls and `toHaveBeenCalledExactlyOnceWith('Jam')` checks that the event was emitted once with the updated value of the input.

## When to use what

| What to test | Suits | Does not suit, better |
|---|---|---|
| service logic and calculations | a unit test with `TestBed.inject` | a test through a browser |
| the look and behaviour of a component | `TestBed.createComponent` and clicks | checking internal fields |
| a pure pipe, a function | a direct call without `TestBed` | `TestBed`, it is not needed here |
| requests to a server | `HttpTestingController` ([module 08](../08-http/basics.en.md)) | a real server in a test |
| a user path through several pages | an end-to-end browser test (Playwright, Cypress) | unit tests |

Comparison with analogues: Unit tests are fast and find errors in logic but do not see the browser: they do not check layout and animations. [Tests in React](../../../react/modules/10-testing/basics.en.md) are built the same way: render, act, check; general principles are in [designing for testability](../../../software-design/modules/14-designing-for-testability/basics.en.md) and [testing in JavaScript](../../../javascript/modules/15-testing/basics.en.md).

## Try it yourself

1. What happens if the `useValue` provider is removed from `beforeEach`?
2. Why does each test need its own injector?
3. How is `vi.fn()` useful in an event test?

<details>
<summary>Answers</summary>

1. The sum tests fail with the error `real server call`: the service reaches for the real `Discounts` implementation. Replacing a dependency isolates the test from the server.
2. The state of a service from one test must not influence another: otherwise the result depends on the run order (see the section “A service”: “starts empty again”).
3. The function remembers calls and arguments so it is possible to check that the event happened and with what value.

</details>

## Summary

- A test creates a part of the application in `TestBed`, acts and compares the result with `expect`.
- A new injector is created for each test: state does not leak between tests.
- Dependencies are replaced with `useValue` providers; the test does not call a real server.
- `inputBinding` and `outputBinding` test a component without a parent.
- Pure functions and pipes are tested without `TestBed`.

**Next:** the application works and is tested, what is left is to make it look good: styles, their isolation and animations are in [module 14](../14-styling-and-animations/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)
- [Testing in React](../../../react/modules/10-testing/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Testing overview](https://angular.dev/guide/testing)
- [Component testing scenarios](https://angular.dev/guide/testing/components-scenarios)
- [Component harnesses](https://angular.dev/guide/testing/component-harnesses-overview)
- [HTTP testing](https://angular.dev/guide/http/testing)
- [Vitest vi](https://vitest.dev/api/vi)

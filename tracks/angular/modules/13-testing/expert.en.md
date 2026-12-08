---
title: "13 · Testing: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# 13 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Harnesses, deferrable blocks, tooling and pitfalls.

## Component harnesses

Package: `npm install @angular/cdk`.

```ts
import { ComponentHarness } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-stepper',
  template: `<button class="minus" (click)="step(-1)">-</button>
    <output>{{ value() }}</output>
    <button class="plus" (click)="step(1)">+</button>`,
})
class Stepper {
  protected readonly value = signal(0);
  protected step(by: number): void {
    this.value.update((v) => v + by);
  }
}

// The only place that knows the component's markup.
class StepperHarness extends ComponentHarness {
  static hostSelector = 'app-stepper';
  private readonly plus = this.locatorFor('.plus');
  private readonly output = this.locatorFor('output');

  async increment(): Promise<void> {
    await (await this.plus()).click();
  }

  async value(): Promise<number> {
    return Number(await (await this.output()).text());
  }
}

describe('Stepper', () => {
  it('increments', async () => {
    const fixture = TestBed.createComponent(Stepper);
    const stepper = await TestbedHarnessEnvironment.harnessForFixture(fixture, StepperHarness);

    await stepper.increment();
    await stepper.increment();

    expect(await stepper.value()).toBe(2);
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Stepper > increments
Test Files  1 passed (1)
Tests  1 passed (1)
```

Harness methods wait for stability themselves, so the test needs no `whenStable`.

## Deferrable blocks

```ts
import { Component } from '@angular/core';
import { DeferBlockBehavior, DeferBlockState, TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-page',
  template: `@defer (on viewport) { chart } @placeholder { <p>placeholder</p> } @loading { loading }`,
})
class Page {}

describe('Page', () => {
  it('renders each state on demand', async () => {
    TestBed.configureTestingModule({ deferBlockBehavior: DeferBlockBehavior.Manual });
    const fixture = TestBed.createComponent(Page);
    await fixture.whenStable();
    const text = () => (fixture.nativeElement.textContent as string).trim();
    const [block] = await fixture.getDeferBlocks();

    expect(text()).toBe('placeholder');
    await block.render(DeferBlockState.Loading);
    expect(text()).toBe('loading');
    await block.render(DeferBlockState.Complete);
    expect(text()).toBe('chart');
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > Page > renders each state on demand
Test Files  1 passed (1)
Tests  1 passed (1)
```

## fakeAsync without zone.js

```ts
import { fakeAsync } from '@angular/core/testing';

describe('fakeAsync', () => {
  it('needs zone.js', () => {
    expect(() => fakeAsync(() => {})()).toThrowError(/zone/i);
  });
});
```

```text
✓ |my-app| src/demo.spec.ts > fakeAsync > needs zone.js
Test Files  1 passed (1)
Tests  1 passed (1)
```

In a new project without zone.js use Vitest timers.

## Reference

| Tool | Purpose |
|---|---|
| `TestBed.configureTestingModule` | providers and test settings |
| `TestBed.inject` | get a dependency |
| `TestBed.createComponent(type, { bindings })` | create a component |
| `fixture.componentRef.setInput` | set an input by name |
| `fixture.whenStable` | wait for stability |
| `TestBed.tick` | run effects and the check now |
| `TestBed.overrideComponent` | replace parts of a component |
| `provideHttpClientTesting` | fake HTTP |
| `RouterTestingHarness` | navigation in a test |
| `expect.poll` | retry an assertion until it passes |
| `vi.fn`, `vi.spyOn`, `vi.useFakeTimers` | fakes and time |

| Command | What it does |
|---|---|
| `ng test` | run; watches in a terminal |
| `ng test --watch=false` | a single run, for CI |
| `ng test --filter "^Cart"` | tests by name |
| `ng test --include app/cart` | tests from a path |
| `ng test --coverage` | coverage |
| `ng test --browsers ChromiumHeadless` | in a real browser |

> ⚠️ Check: `--filter`, `--coverage` and `--browsers` come from `ng test --help`; they were not run here. Coverage and browser mode need extra packages.

## Pitfalls

- Asserting right after a click without `whenStable` sees the old DOM.
- A module-level replacement does not affect component `providers`.
- Without `backend.verify()` an extra request goes unnoticed.
- jsdom computes no styles or sizes: check layout and visibility in a browser.
- Testing private methods breaks with any refactoring.
- `detectChanges()` can hide a missed notification: the component updates in the test but not in the application.
- A loosely typed fake silently drifts from the real service.

> ⚠️ Check: The points on jsdom, private methods, `detectChanges` and fake types are considerations; there are no separate runs for them.

## Interview questions

<details><summary>1. What does `fixture.whenStable()` wait for?</summary>

Change detection and pending work.

→ [basics](basics.en.md#a-first-component-test)

</details>

<details><summary>2. Do tests share a service?</summary>

No, the injector is new.

→ [basics](basics.en.md#a-service)

</details>

<details><summary>3. How to set an input at creation?</summary>

`inputBinding`.

→ [basics](basics.en.md#inputs-and-outputs)

</details>

<details><summary>4. Does a pure pipe need `TestBed`?</summary>

No.

→ [basics](basics.en.md#a-pipe-without-testbed)

</details>

<details><summary>5. How to replace a service?</summary>

`{ provide, useValue }`.

→ [advanced](advanced.en.md#replacing-a-dependency)

</details>

<details><summary>6. How to replace a component provider?</summary>

`overrideComponent`.

→ [advanced](advanced.en.md#component-providers)

</details>

<details><summary>7. Why `verify()`?</summary>

To find unhandled requests.

→ [advanced](advanced.en.md#http)

</details>

<details><summary>8. How to control time without zone.js?</summary>

With Vitest timers.

→ [advanced](advanced.en.md#timers)

</details>

<details><summary>9. What does a harness give?</summary>

Tests do not depend on markup.

→ [expert](expert.en.md#component-harnesses)

</details>

<details><summary>10. How to check `@loading`?</summary>

`DeferBlockBehavior.Manual` and `render`.

→ [expert](expert.en.md#deferrable-blocks)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

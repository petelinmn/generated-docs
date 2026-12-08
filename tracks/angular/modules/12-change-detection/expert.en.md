---
title: "12 · Change detection: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Change detection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Manual control, stability and debugging.

## The list of notifications

| Notification | Example |
|---|---|
| a change of a signal read by a template | `count.set(1)` |
| a listener in a template or `host` | `(click)="save()"` |
| `ChangeDetectorRef.markForCheck` | `AsyncPipe` calls it too |
| `ComponentRef.setInput` | dynamic components |
| attaching a dirty view | inserting a template |

| Does not notify |
|---|
| assigning a field in `setTimeout`, a promise, a subscription |
| mutating an object or array in place |
| a reactive form `setValue` by itself |
| a listener added by hand with `addEventListener` |

| An OnPush subtree is checked | When |
|---|---|
| a new input | a different reference by `Object.is` |
| an event inside the subtree | in the component or a descendant |
| `markForCheck` | within the subtree |
| a signal | only the views that read it |

## Detaching

```ts
import { ChangeDetectorRef, Component, inject, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-ticker', template: `{{ price() }}` })
class Ticker {
  readonly cdr = inject(ChangeDetectorRef);
  readonly price = signal(1);
}

const fixture = await render(Ticker);
const ticker = fixture.componentInstance;

ticker.cdr.detach(); // the view leaves the automatic tree
ticker.price.set(2);
await fixture.whenStable();
console.log('detached:', html(fixture));

ticker.cdr.detectChanges(); // check it by hand
console.log('by hand:', html(fixture));

ticker.cdr.reattach();
ticker.price.set(3);
await fixture.whenStable();
console.log('reattached:', html(fixture));
```

```text
detached: 1
by hand: 2
reattached: 3
```

## PendingTasks and stability

```ts
import { Component, inject, PendingTasks, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-data', template: `{{ value() }}` })
class Data {
  private readonly tasks = inject(PendingTasks);
  readonly value = signal('loading');

  constructor() {
    // The application is not stable until the task finishes.
    this.tasks.run(async () => {
      await new Promise((resolve) => setTimeout(resolve, 20));
      this.value.set('ready');
    });
  }
}

const fixture = await render(Data);
console.log(html(fixture));
```

```text
ready
```

`whenStable` and server rendering wait for such tasks; `HttpClient` requests and navigation are tracked automatically.

## NG0100

```ts
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';

class Counter {
  private i = 0;
  get next() {
    return ++this.i; // a template read with a side effect
  }
}

@Component({ selector: 'app-eager', changeDetection: ChangeDetectionStrategy.Eager, template: `{{ next }}` })
class Eager extends Counter {}

@Component({ selector: 'app-push', template: `{{ next }}` })
class Push extends Counter {}

for (const type of [Push, Eager]) {
  try {
    TestBed.createComponent(type).detectChanges();
    console.log(type.name, 'no error');
  } catch (e) {
    console.log(type.name, (e as Error).message.slice(0, 6));
  }
}
```

```text
Push no error
Eager NG0100
```

Development mode checks the view a second time and compares the values. In this run only `Eager` raised the error: a clean OnPush view is not re-checked, so the same bug went unnoticed.

## Working without zone.js

| Topic | What to consider |
|---|---|
| `NgZone.onStable`, `onMicrotaskEmpty`, `onUnstable` | never emit; use `afterNextRender` |
| `NgZone.run`, `runOutsideAngular` | need not be removed |
| migrating an old application | remove `zone.js` from `polyfills` and dependencies |
| tests | `await fixture.whenStable()` instead of `detectChanges()` |
| finding missed notifications | `provideCheckNoChangesConfig({ exhaustive: true, interval })`, developer preview |

> ⚠️ Check: The rows of this table come from the zoneless guide; migrating an old application and `provideCheckNoChangesConfig` were not run here.

## Interview questions

<details><summary>1. Does assigning a plain field update the screen?</summary>

Not by itself.

→ [basics](basics.en.md#notification-not-observation)

</details>

<details><summary>2. Why does a field changed in a listener show up?</summary>

The listener marks the view.

→ [basics](basics.en.md#event-listeners)

</details>

<details><summary>3. Does a child see a mutation of an input object?</summary>

No.

→ [basics](basics.en.md#inputs-are-compared-by-reference)

</details>

<details><summary>4. What does `async` do on a new value?</summary>

`markForCheck`.

→ [basics](basics.en.md#asyncpipe)

</details>

<details><summary>5. What is refreshed when a signal changes?</summary>

The views that read it.

→ [advanced](advanced.en.md#only-the-reader-is-refreshed)

</details>

<details><summary>6. What is the former `Default` strategy called?</summary>

`Eager`.

→ [advanced](advanced.en.md#onpush-and-eager)

</details>

<details><summary>7. How many checks after two `set` calls in a row?</summary>

One.

→ [advanced](advanced.en.md#changes-are-batched)

</details>

<details><summary>8. Where to read the updated DOM?</summary>

In `afterNextRender`.

→ [advanced](advanced.en.md#the-dom-after-rendering)

</details>

<details><summary>9. Why `PendingTasks`?</summary>

So stability accounts for async work.

→ [expert](expert.en.md#pendingtasks-and-stability)

</details>

<details><summary>10. What does NG0100 mean?</summary>

A value changed between checks.

→ [expert](expert.en.md#ng0100)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [10 · RxJS in Angular](../../modules/10-rxjs-in-angular/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)

## Sources

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)

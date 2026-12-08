---
title: "12 · Change detection"
lang: en
track: angular
kind: module
doc: overview
slug: 12-change-detection
part: 2
levels: [1, 2, 3, 4]
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Change detection

🌐 [Русский](overview.ru.md) · **English**

> Angular does not redraw a template on every data change, but on a notification: a signal changed, a template listener ran, a new input arrived. Knowing that list explains every screen that "does not update".

## In short

In Angular 22 applications are zoneless by default, and the default component strategy is OnPush. The former "always check" strategy is called `Eager`.

## Key ideas

- A signal in a template is the main way to update.
- A template event listener notifies Angular too.
- Assigning a field from a timer does not; the value appears only with the next check of the view.
- Inputs are compared by reference.
- The DOM updates at the check, not immediately.

## Minimal example

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-demo', template: `{{ plain }} / {{ reactive() }}` })
class Demo {
  plain = 'old';
  readonly reactive = signal('old');
}

const fixture = await render(Demo);
const demo = fixture.componentInstance;

demo.plain = 'new'; // nothing tells Angular about it
await fixture.whenStable();
console.log(html(fixture));

demo.reactive.set('new'); // schedules a check of this view
await fixture.whenStable();
console.log(html(fixture));
```

```text
old / old
new / new
```

## When to use and when not

| Situation | What to do |
|---|---|
| Template state | a signal |
| An Observable | `async` or `toSignal` |
| Old code assigns a plain field | `markForCheck` |
| The updated DOM is needed | `afterNextRender` |
| Very frequent updates of one block | `detach` and manual checks, after measuring |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | when a template updates |
| [2. Advanced theory](advanced.en.md) | OnPush, check order, debugging |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 12-change-detection level 5` |
| 6. Tests | not created yet — `/learn angular 12-change-detection level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [10 · RxJS in Angular](../../modules/10-rxjs-in-angular/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)
- [Angular performance](../15-performance/overview.en.md)
- [Angular internals and migration](../20-internals-and-migration/overview.en.md)

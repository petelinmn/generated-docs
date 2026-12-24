---
title: "03 · Signals: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 03 · Signals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 02](../02-templates/basics.en.md) state lived in signals and the template read it. Here signals are covered themselves: how to create a value, how to get a derived one and how to run a side effect. By the end of the module the reader can:

- create a `signal` and change it with `set` and `update`;
- derive dependent values with `computed` and understand their laziness and cache;
- apply `effect` and `linkedSignal` and know when they fire.

## The model: spreadsheet cells

A signal is like a spreadsheet cell: one cell holds a number, another a formula referring to the first. Change the number and the formula recalculates. A **signal** is a value whose reads are remembered; **computed** is a formula of other signals, evaluated on read and keeping its result; **effect** is an action that runs again when the signals read inside it change. Angular learns which places in the template read which signal and updates only them.

```mermaid
flowchart LR
  P["unitPrice (signal)"] --> S["subtotal (computed)"]
  Q["quantity (signal)"] --> S
  S --> D["discount (computed)"]
  S --> T["total (computed)"]
  D --> T
  T --> E["effect / template"]
```

## signal and computed

```ts
import { computed, signal } from '@angular/core';

const price = signal(10);
const quantity = signal(2);
const total = computed(() => price() * quantity());

console.log(total());
quantity.set(5);
price.update((value) => value + 1);
console.log(total());
```

```text
20
55
```

`set` assigns a value, `update` derives the new one from the old.

## Laziness and caching

```ts
import { computed, signal } from '@angular/core';

const count = signal(1);
const double = computed(() => {
  console.log('computing');
  return count() * 2;
});

console.log('declared');
console.log(double());
console.log(double()); // cached
count.set(2);
count.set(3);
console.log('changed twice');
console.log(double()); // computed once
```

```text
declared
computing
2
2
changed twice
computing
6
```

## Signals in a component

```ts
import { Component, computed, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-cart',
  template: `<p>{{ items().length }} items, {{ total() }} EUR</p>`,
})
class Cart {
  readonly items = signal<number[]>([]);
  protected readonly total = computed(() => this.items().reduce((sum, price) => sum + price, 0));
}

const fixture = await render(Cart);
console.log(html(fixture));

fixture.componentInstance.items.set([3, 4]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>0 items, 0 EUR</p>
<p>2 items, 7 EUR</p>
```

The template read `items` and `total`, so changing the signal scheduled the update by itself.

## Replace, do not mutate

```ts
import { computed, signal } from '@angular/core';

const tags = signal(['a']);
const size = computed(() => {
  console.log('computing');
  return tags().length;
});

console.log(size());
tags().push('b'); // mutation: nobody is notified
console.log(size());
tags.update((list) => [...list, 'c']); // a new array
console.log(size());
```

```text
computing
1
1
computing
3
```

Values are compared by reference (`Object.is`) by default: the same array is the same value.

## effect

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const theme = signal('light');

TestBed.runInInjectionContext(() => {
  effect(() => console.log('effect sees', theme()));
});

console.log('declared');
TestBed.tick(); // runs pending effects, as change detection would

theme.set('blue');
theme.set('dark');
console.log('changed twice');
TestBed.tick();
```

```text
declared
effect sees light
changed twice
effect sees dark
```

An effect does not run at the moment of change but later, as part of change detection, and sees the latest value: it never saw `blue`.

## A scenario: the order total and a discount

The price and the quantity are signals, the subtotal, the discount and the total are computed values (`computed`), an `effect` stands in for analytics and the choice of a carrier is a `linkedSignal`: it follows the list but the user can override the value.

```ts
import { computed, effect, linkedSignal, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// State: the cart of an order
const unitPrice = signal(25);
const quantity = signal(2);

// Derived values: recomputed lazily and cached
const subtotal = computed(() => {
  console.log('  computing subtotal');
  return unitPrice() * quantity();
});
const discount = computed(() => (subtotal() >= 100 ? subtotal() * 0.1 : 0));
const total = computed(() => subtotal() - discount());

// A value that follows another signal but can be overridden
const carriers = signal(['post', 'courier']);
const carrier = linkedSignal(() => carriers()[0]);

// An effect: a side effect that runs later, as part of change detection
TestBed.runInInjectionContext(() => {
  effect(() => console.log(`  effect: total is ${total()}`));
});

console.log('1. nothing read yet'); // no "computing" line: computed is lazy
TestBed.tick();
console.log('2. total =', total(), '| read again =', total()); // cached

quantity.set(3);
quantity.set(5);
console.log('3. changed twice, effect has not run yet');
TestBed.tick();
console.log('4. discount =', discount());

carrier.set('courier');
console.log('5. carrier chosen by the user:', carrier());
carriers.set(['pickup', 'courier']);
console.log('6. the list changed, carrier resets to', carrier());

```

```text
1. nothing read yet
  computing subtotal
  effect: total is 50
2. total = 50 | read again = 50
3. changed twice, effect has not run yet
  computing subtotal
  effect: total is 112.5
4. discount = 12.5
5. carrier chosen by the user: courier
6. the list changed, carrier resets to pickup
```

### Walkthrough

- Line `1.` comes without a `computing subtotal` line: `computed` is lazy and is evaluated on the first read, not on declaration. The subtotal is computed later, at `TestBed.tick()`: the `effect` ran, read `total()` and so triggered the computation.
- In point `2.` the subtotal is not recomputed: both reads of `total()` come from the cache.
- Point `3.`: after two writes to `quantity` the effect has not run yet; it runs at `TestBed.tick()` and sees only the last value, `5`; the intermediate `3` is lost.
- Point `4.`: the subtotal 125 is above 100, the discount is 12.5 and the total 112.5.
- Points `5.` and `6.`: `linkedSignal` keeps the user's choice until the list changes; after the list is replaced the value resets to the first element.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| keep a component's value | `signal` | a class field: the template will not notice a change |
| a value derived from others | `computed` | an `effect` that writes to another signal |
| a value that follows a source but can be overridden | `linkedSignal` | `computed` (read-only) |
| a log, writing to `localStorage`, calling an external library | `effect` | changing state inside an `effect` |
| a stream of events over time (input, timer) | [RxJS](../../../rxjs/overview.en.md) | a signal |

Comparison with analogues: Angular signals are close to `useState` and `useMemo` in [React](../../../react/modules/03-state-and-events/basics.en.md) but without a dependency list: dependencies are collected from reads. They differ from [RxJS](../../../rxjs/modules/07-subjects-and-sharing/basics.en.md) in that a signal always has a current value and has no time between values. The bridge between them is in [module 10](../10-rxjs-in-angular/basics.en.md).

## Try it yourself

1. What does point 3 of the scenario print if `quantity.set(3)` is written and `TestBed.tick()` is called before `set(5)`?
2. Why does `tags().push('b')` not update the `computed` in the section “Replace, do not mutate”?
3. Can a value be written to a `computed`?

<details>
<summary>Answers</summary>

1. The effect fires twice: on `3` with a total of 75 and on `5` with a total of 112.5 because a check ran between the writes.
2. Comparison is by reference (`Object.is`): the same array is the same value and subscribers are not notified. A new array is needed: `update((list) => [...list, 'b'])`.
3. No: a `computed` is read-only. If a value must be both derived and writable, take a `linkedSignal`.

</details>

## Summary

- `signal` holds a value; `set` assigns, `update` derives the new one from the old.
- `computed` is lazy and cached: it is recomputed on the first read after a dependency changes.
- Signals are compared by reference so arrays and objects are replaced, not mutated.
- `effect` runs later, during change detection, and sees only the last value.
- `linkedSignal` follows a source until the user overrides the value.

**Next:** signals live inside a component. How to pass a value to a child and get an event back is in [module 04](../04-component-interaction/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [RxJS: Subjects and sharing](../../../rxjs/modules/07-subjects-and-sharing/overview.en.md)
- [State and events in React](../../../react/modules/03-state-and-events/overview.en.md)

## Sources

- [Signals](https://angular.dev/guide/signals)
- [linkedSignal](https://angular.dev/guide/signals/linked-signal)
- [Effects](https://angular.dev/guide/signals/effect)
- [effect API](https://angular.dev/api/core/effect)

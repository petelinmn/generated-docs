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
updated: 2026-12-08
---

# 03 · Signals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Values, derived values and effects.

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

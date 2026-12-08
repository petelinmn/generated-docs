---
title: "03 · Signals: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Signals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Limits of reactivity, custom equality and reference.

## Reading after await

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const id = signal(1);
const lang = signal('en');
let runs = 0;

TestBed.runInInjectionContext(() => {
  effect(async () => {
    runs += 1;
    const current = id(); // tracked
    await Promise.resolve();
    console.log('load', current, lang()); // lang is read too late
  });
});

const settle = async () => {
  TestBed.tick();
  await new Promise((resolve) => setTimeout(resolve));
};

await settle();
lang.set('ru');
await settle();
console.log('runs:', runs);
```

```text
load 1 en
runs: 1
```

Only the synchronous part is tracked. Read every signal you need before the first `await`; for async loading there is `resource` (module 10).

## Writing from computed

```ts
import { computed, signal } from '@angular/core';

const count = signal(0);
const other = signal(0);
const broken = computed(() => {
  other.set(1); // a computation must not write
  return count();
});

try {
  broken();
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}
```

```text
NG0600
```

## Writing from an effect

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const source = signal(1);
const copy = signal(0);

TestBed.runInInjectionContext(() => {
  effect(() => copy.set(source() * 10)); // allowed, but computed is the right tool
});

console.log(copy());
TestBed.tick();
console.log(copy()); // stale until the effect has run
```

```text
0
10
```

Copying state with an effect adds a step and an intermediate stale value. Use `computed` or `linkedSignal`.

## Custom equality

```ts
import { computed, signal } from '@angular/core';

type Point = { x: number; y: number };
const point = signal<Point>({ x: 1, y: 2 }, { equal: (a, b) => a.x === b.x && a.y === b.y });
const text = computed(() => {
  console.log('computing');
  return `${point().x}:${point().y}`;
});

console.log(text());
point.set({ x: 1, y: 2 }); // equal: ignored
console.log(text());
```

```text
computing
1:2
1:2
```

## Read-only access

```ts
import { signal } from '@angular/core';

class Store {
  readonly #items = signal<string[]>([]);
  readonly items = this.#items.asReadonly();
}

new Store().items.set(['x']);
```

```text
main.ts:8:19 - error TS2339: Property 'set' does not exist on type 'Signal<string[]>'.

8 new Store().items.set(['x']);
                    ~~~
```

```ts
import { computed, signal } from '@angular/core';

class Store {
  readonly #items = signal<readonly string[]>([]);
  readonly items = this.#items.asReadonly();
  readonly count = computed(() => this.#items().length);

  add(item: string): void {
    this.#items.update((items) => [...items, item]);
  }
}

const store = new Store();
store.add('tea');
console.log(store.items(), store.count());
```

```text
[ 'tea' ] 1
```

`asReadonly` removes `set` and `update` but does not protect the object inside from mutation, hence the `readonly` array type.

## Type check

```ts
import { computed, isSignal, signal } from '@angular/core';

const a = signal(1);
console.log(isSignal(a), isSignal(computed(() => a())), isSignal(() => 1));
```

```text
true true false
```

## Reference

| API | Purpose |
|---|---|
| `signal(v, { equal })` | a writable signal |
| `.set`, `.update`, `.asReadonly` | writing and read-only access |
| `computed(fn, { equal })` | a read-only derivation |
| `linkedSignal(fn)` | a writable derivation |
| `linkedSignal({ source, computation })` | the same with access to the previous value |
| `effect(fn, { injector, manualCleanup })` | a side effect |
| `afterRenderEffect` | an effect after DOM updates, client only |
| `untracked(fn)` | reading without a dependency |
| `isSignal(x)` | a check |

Reactive contexts are `computed` and `linkedSignal` evaluation, effects, template rendering and the `params` function of `resource`. `afterRenderEffect` accepts an object with the phases `earlyRead`, `write`, `mixedReadWrite`, `read`.

> ⚠️ Check: `manualCleanup`, `afterRenderEffect` and its phases come from the documentation; they were not run here.

## Pitfalls

- Forgotten parentheses: `if (this.busy)` is always true.
- `push` into an array held by a signal updates neither `computed` nor the template.
- An effect does not run synchronously: right after `set` the side effect has not happened.
- An effect may never see intermediate values.
- An effect writing to its own dependency without a stop condition loops.
- A `computed` with side effects runs neither when nor as often as expected.
- A signal read only in one branch is not tracked until that branch has run.

> ⚠️ Check: The looping effect was not run here; the rest is shown by the examples above.

## Interview questions

<details><summary>1. How to read a signal?</summary>

Call it.

→ [basics](basics.en.md#signal-and-computed)

</details>

<details><summary>2. When is `computed` evaluated?</summary>

On first read, and on a read after dependencies change.

→ [basics](basics.en.md#laziness-and-caching)

</details>

<details><summary>3. Why did `push` not update?</summary>

The reference did not change.

→ [basics](basics.en.md#replace-do-not-mutate)

</details>

<details><summary>4. Does an effect run synchronously with `set`?</summary>

No.

→ [basics](basics.en.md#effect)

</details>

<details><summary>5. Which signals are tracked?</summary>

Those read in the latest run.

→ [advanced](advanced.en.md#dynamic-dependencies)

</details>

<details><summary>6. When is `onCleanup` called?</summary>

Before the next run and on destroy.

→ [advanced](advanced.en.md#cleanup-and-destruction)

</details>

<details><summary>7. What does `untracked` do?</summary>

Reads without subscribing.

→ [advanced](advanced.en.md#untracked)

</details>

<details><summary>8. How does `linkedSignal` differ from `computed`?</summary>

It is writable.

→ [advanced](advanced.en.md#linkedsignal)

</details>

<details><summary>9. Is a read after `await` tracked?</summary>

No.

→ [expert](expert.en.md#reading-after-await)

</details>

<details><summary>10. May `computed` write a signal?</summary>

No, error NG0600.

→ [expert](expert.en.md#writing-from-computed)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [RxJS: Subjects and sharing](../../../rxjs/modules/07-subjects-and-sharing/overview.en.md)
- [State and events in React](../../../react/modules/03-state-and-events/overview.en.md)

## Sources

- [Signals](https://angular.dev/guide/signals)
- [linkedSignal](https://angular.dev/guide/signals/linked-signal)
- [Effects](https://angular.dev/guide/signals/effect)
- [effect API](https://angular.dev/api/core/effect)

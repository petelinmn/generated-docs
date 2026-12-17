---
title: "01 · A filtered product list"
lang: en
track: angular
kind: code-review
doc: task
slug: 01-product-list
part: 1
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# 01 · A filtered product list 🟢

🌐 [Русский](01-product-list.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A component shows product names filtered by the input `query`. Requirements:

- Products whose name contains `query` are shown, case-insensitively; the "N shown" label matches the list.
- `add(name)` and `remove(name)` are called from outside (from a service, not from the template) and must update the screen.
- Every row has a "note" field; a typed note belongs to the product.
- Filtering runs once per change of the data or the query, not on every access from the template.

## Code

`product-list.ts`:

```typescript
import { ChangeDetectionStrategy, Component, input, signal } from '@angular/core';

@Component({
  selector: 'app-product-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <p class="count">{{ filtered().length }} shown</p>
    <ul>
      @for (name of filtered(); track $index) {
        <li>{{ name }} <input class="note" /></li>
      }
    </ul>
  `,
})
export class ProductList {
  readonly query = input('');
  readonly names = signal(['Tea', 'Coffee', 'Teapot']);
  filterRuns = 0;

  filtered() {
    this.filterRuns++;
    return this.names().filter((name) => name.toLowerCase().includes(this.query().toLowerCase()));
  }

  add(name: string) {
    this.names().push(name);
  }

  remove(name: string) {
    this.names.update((names) => names.filter((n) => n !== name));
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 1 blocker, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 9 · important · `track $index` for rows with their own state**

Angular reuses elements by the tracking key. With `$index`, after the first row is removed its DOM nodes go to the second one and the typed note "moves" to another product. Track by the item identity (`track name`).

**PR comment:** "`track name` instead of `$index`"

</details>

<details><summary>Problem 2</summary>

**Line 20 · minor · a method instead of `computed`**

The template calls `filtered()` twice (the counter and the loop) so filtering runs twice for each update. A `computed` is evaluated lazily, once, and recomputed only when `names` or `query` change.

**PR comment:** "`computed` instead of a method in the template"

</details>

<details><summary>Problem 3</summary>

**Line 26 · blocker · mutating the value of a signal**

A signal notifies its consumers only when a **new** value is assigned (`set`/`update`). `push` changes the same array: an `OnPush` template does not learn about it and the screen stays as it was until something else triggers a check. Always create a new array: `names.update(list => [...list, name])`.

**PR comment:** "Blocker: use `update` with a new array"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 29.** Here `names.update(...)` with `filter` returns a new array, the right way: `remove` in the original has no bug, unlike `add`.

</details>

<details><summary>Comments that do not count</summary>

`add` does not guard against duplicates, while the fixed version ignores one: that decision should be agreed with the requirements. For long lists `@for` with an identity `track` is much cheaper.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/app/fixed/product-list.ts](code/src/app/fixed/product-list.ts), [code/src/app/tests/product-list.spec.ts](code/src/app/tests/product-list.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/product-list.spec.ts
```

</details>

<details><summary>Related materials</summary>

- [03 · Signals](../modules/03-signals/overview.en.md)
- [12 · Change detection](../modules/12-change-detection/overview.en.md)
- [02 · Templates](../modules/02-templates/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Signals](https://angular.dev/guide/signals)
- [Control flow: @for and track](https://angular.dev/guide/templates/control-flow#track-for-collection-iteration)
- [Skipping component subtrees (OnPush)](https://angular.dev/best-practices/skipping-subtrees)

</details>

---
title: "Exercises: 20 · Internals and migration"
lang: en
track: angular
kind: module
doc: exercises
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Exercises: 20 · Internals and migration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. Fix the skipped input

**Task:** convert `title` to a signal and keep type narrowing in the template.

**Expected result:** `HELLO`.

<details><summary>Hint</summary>

`@if (title(); as value)`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, inputBinding } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({
  selector: 'app-title',
  template: `@if (title(); as value) { {{ value.toUpperCase() }} } @else { untitled }`,
})
class Title {
  readonly title = input<string>();
}

const fixture = TestBed.createComponent(Title, { bindings: [inputBinding('title', () => 'hello')] });
await fixture.whenStable();
console.log(fixture.nativeElement.textContent.trim());
```

```text
HELLO
```

</details>

## 2. Count recomputations

**Task:** show that a `computed` does not recompute on repeated reads.

**Expected result:** `1`, then `2`.

<details><summary>Hint</summary>

A counter inside the function.

</details>

<details><summary>Solution</summary>

```ts
import { computed, signal } from '@angular/core';

const items = signal([1, 2]);
let runs = 0;
const sum = computed(() => (runs++, items().reduce((a, b) => a + b, 0)));

sum();
sum();
console.log(runs);
items.update((l) => [...l, 3]);
sum();
console.log(runs);
```

```text
1
2
```

</details>

## 3. Mutation and the graph

**Task:** show that `push` into a signal's array does not update a `computed`, a new array does.

**Expected result:** `1`, then `3`.

<details><summary>Hint</summary>

The reference is the same.

</details>

<details><summary>Solution</summary>

```ts
import { computed, signal } from '@angular/core';

const list = signal([1]);
const length = computed(() => list().length);
length();

list().push(2);
console.log(length());
list.set([...list(), 3]);
console.log(length());
```

```text
1
3
```

</details>

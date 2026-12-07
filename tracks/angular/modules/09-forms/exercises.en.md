---
title: "Exercises: 09 · Forms"
lang: en
track: angular
kind: module
doc: exercises
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 09 · Forms

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A sign-up form

**Task:** Signal Forms: a required name and age of at least 18.

**Expected result:** `required,min`, then `true`.

<details><summary>Hint</summary>

`required` and `min`.

</details>

<details><summary>Solution</summary>

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, min, required } from '@angular/forms/signals';

const model = signal({ name: '', age: 15 });
const f = TestBed.runInInjectionContext(() =>
  form(model, (p) => {
    required(p.name);
    min(p.age, 18);
  }),
);

console.log([...f.name().errors(), ...f.age().errors()].map((e) => e.kind).join());
model.set({ name: 'Ann', age: 30 });
console.log(f().valid());
```

```text
required,min
true
```

</details>

## 2. A date range

**Task:** a reactive group: `from` is not after `to`.

**Expected result:** `INVALID`, then `VALID`.

<details><summary>Hint</summary>

A group validator.

</details>

<details><summary>Solution</summary>

```ts
import { AbstractControl, FormControl, FormGroup, ValidationErrors } from '@angular/forms';

const ordered = (group: AbstractControl): ValidationErrors | null => {
  const { from, to } = group.value as { from: string; to: string };
  return from <= to ? null : { order: true };
};

const range = new FormGroup(
  { from: new FormControl('2026-12-10'), to: new FormControl('2026-12-01') },
  { validators: ordered },
);

console.log(range.status);
range.controls.to.setValue('2026-12-20');
console.log(range.status);
```

```text
INVALID
VALID
```

</details>

## 3. Order lines

**Task:** add lines to the model and validate each quantity.

**Expected result:** `true`, then `false`.

<details><summary>Hint</summary>

`applyEach` and a model `update`.

</details>

<details><summary>Solution</summary>

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { applyEach, form, min } from '@angular/forms/signals';

const model = signal({ lines: [{ qty: 1 }] });
const f = TestBed.runInInjectionContext(() => form(model, (p) => applyEach(p.lines, (line) => min(line.qty, 1))));

console.log(f().valid());
model.update((m) => ({ lines: [...m.lines, { qty: 0 }] }));
console.log(f().valid());
```

```text
true
false
```

</details>

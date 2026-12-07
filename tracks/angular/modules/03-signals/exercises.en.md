---
title: "Exercises: 03 · Signals"
lang: en
track: angular
kind: module
doc: exercises
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 03 · Signals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in Node.js.

## 1. A temperature converter

**Task:** a Celsius signal and a derived Fahrenheit one.

**Expected result:** `32`, then `212`.

<details><summary>Hint</summary>

`computed`.

</details>

<details><summary>Solution</summary>

```ts
import { computed, signal } from '@angular/core';

const celsius = signal(0);
const fahrenheit = computed(() => (celsius() * 9) / 5 + 32);

console.log(fahrenheit());
celsius.set(100);
console.log(fahrenheit());
```

```text
32
212
```

</details>

## 2. Persisting settings

**Task:** an effect writes the theme to storage on every change.

**Expected result:** `light`, then `dark`.

<details><summary>Hint</summary>

`effect` and `TestBed.tick`.

</details>

<details><summary>Solution</summary>

```ts
import { effect, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const storage = new Map<string, string>();
const theme = signal('light');

TestBed.runInInjectionContext(() => {
  effect(() => storage.set('theme', theme()));
});

TestBed.tick();
console.log(storage.get('theme'));
theme.set('dark');
TestBed.tick();
console.log(storage.get('theme'));
```

```text
light
dark
```

</details>

## 3. Paging

**Task:** the page number resets to 1 when the filter changes but can be changed by hand.

**Expected result:** `1 3 1`.

<details><summary>Hint</summary>

`linkedSignal` with a `source`.

</details>

<details><summary>Solution</summary>

```ts
import { linkedSignal, signal } from '@angular/core';

const filter = signal('all');
const page = linkedSignal({ source: filter, computation: () => 1 });

const seen = [page()];
page.set(3);
seen.push(page());
filter.set('new');
seen.push(page());
console.log(seen.join(' '));
```

```text
1 3 1
```

</details>

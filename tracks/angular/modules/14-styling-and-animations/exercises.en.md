---
title: "Exercises: 14 · Styling and animations"
lang: en
track: angular
kind: module
doc: exercises
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 14 · Styling and animations

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A progress bar

**Task:** width in percent and a class `done` at 100.

**Expected result:** `width: 100%` and class `done`.

<details><summary>Hint</summary>

`[style.width.%]`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, inputBinding } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({
  selector: 'app-progress',
  template: `<div [style.width.%]="value()" [class.done]="value() === 100"></div>`,
})
class Progress {
  readonly value = input(0);
}

const fixture = TestBed.createComponent(Progress, { bindings: [inputBinding('value', () => 100)] });
await fixture.whenStable();
console.log(html(fixture));
```

```text
<div style="width: 100%;" class="done"></div>
```

</details>

## 2. A button variant

**Task:** an input `variant` sets a class on the component element.

**Expected result:** `class="btn-primary"`.

<details><summary>Hint</summary>

`host` with `[class]`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-button',
  host: { '[class]': '"btn-" + variant()' },
  template: `<ng-content />`,
})
class Button {
  readonly variant = input<'primary' | 'ghost'>('primary');
}

@Component({ selector: 'app-page', imports: [Button], template: `<app-button>OK</app-button>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-button class="btn-primary">OK</app-button>
```

</details>

## 3. A configurable color

**Task:** a component reads its color from a CSS variable with a fallback, the parent sets it.

**Expected result:** `--chip-color: purple` on the element.

<details><summary>Hint</summary>

`var(--chip-color, gray)`.

</details>

<details><summary>Solution</summary>

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-chip',
  styles: `:host { color: var(--chip-color, gray) }`,
  template: `<ng-content />`,
})
class Chip {}

@Component({ selector: 'app-page', imports: [Chip], template: `<app-chip style="--chip-color: purple">new</app-chip>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-chip style="--chip-color: purple;">new</app-chip>
```

</details>

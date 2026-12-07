---
title: "Exercises: 04 · Component interaction"
lang: en
track: angular
kind: module
doc: exercises
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 04 · Component interaction

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A delete button

**Task:** a child shows a name and emits `removed` with an id.

**Expected result:** `jam` remains.

<details><summary>Hint</summary>

`input.required` and `output`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, output, signal } from '@angular/core';
import { render, html } from './harness';

type Item = { id: number; name: string };

@Component({
  selector: 'app-row',
  template: `{{ item().name }} <button (click)="removed.emit(item().id)">x</button>`,
})
class Row {
  readonly item = input.required<Item>();
  readonly removed = output<number>();
}

@Component({
  selector: 'app-root',
  imports: [Row],
  template: `@for (item of items(); track item.id) { <app-row [item]="item" (removed)="remove($event)" /> }`,
})
class App {
  readonly items = signal<Item[]>([{ id: 1, name: 'tea' }, { id: 2, name: 'jam' }]);

  protected remove(id: number): void {
    this.items.update((items) => items.filter((i) => i.id !== id));
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-row>jam <button>x</button></app-row>
```

</details>

## 2. A toggle

**Task:** a component with a `model` and a parent showing the state.

**Expected result:** `off`, then `on`.

<details><summary>Hint</summary>

`model(false)`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, model, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-toggle', template: `<button (click)="on.set(!on())">toggle</button>` })
class Toggle {
  readonly on = model(false);
}

@Component({
  selector: 'app-root',
  imports: [Toggle],
  template: `<app-toggle [(on)]="enabled" /><p>{{ enabled() ? 'on' : 'off' }}</p>`,
})
class App {
  readonly enabled = signal(false);
}

const fixture = await render(App);
const root = fixture.nativeElement as HTMLElement;
console.log(root.querySelector('p')!.textContent);
root.querySelector('button')!.click();
await fixture.whenStable();
console.log(root.querySelector('p')!.textContent);
```

```text
off
on
```

</details>

## 3. Autofocus

**Task:** focus an input after the first render.

**Expected result:** `INPUT`.

<details><summary>Hint</summary>

`viewChild.required` and `afterNextRender`.

</details>

<details><summary>Solution</summary>

```ts
import { afterNextRender, Component, ElementRef, viewChild } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-login', template: `<input #name />` })
class Login {
  private readonly nameInput = viewChild.required<ElementRef<HTMLInputElement>>('name');

  constructor() {
    afterNextRender(() => this.nameInput().nativeElement.focus());
  }
}

const fixture = TestBed.createComponent(Login);
document.body.append(fixture.nativeElement); // focus needs an attached element
await fixture.whenStable();
console.log(document.activeElement?.tagName);
```

```text
INPUT
```

</details>

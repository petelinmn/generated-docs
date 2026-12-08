---
title: "Exercises: 17 · Dynamic components and advanced DI"
lang: en
track: angular
kind: module
doc: exercises
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 17 · Dynamic components and advanced DI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. Selection by data

**Task:** a "type → component" map and `NgComponentOutlet`.

**Expected result:** `text image`.

<details><summary>Hint</summary>

`Record<string, Type<unknown>>`.

</details>

<details><summary>Solution</summary>

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, Type } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-text', template: `text ` })
class Text {}
@Component({ selector: 'app-image', template: `image` })
class Image {}

const BLOCKS: Record<'text' | 'image', Type<unknown>> = { text: Text, image: Image };

@Component({
  selector: 'app-article',
  imports: [NgComponentOutlet],
  template: `@for (kind of kinds; track $index) { <ng-container *ngComponentOutlet="blocks[kind]" /> }`,
})
class Article {
  protected readonly blocks = BLOCKS;
  protected readonly kinds = ['text', 'image'] as const;
}

console.log((await render(Article)).nativeElement.textContent);
```

```text
text image
```

</details>

## 2. A stack of notifications

**Task:** add components to a container and remove the first one.

**Expected result:** `a b`, then `b`.

<details><summary>Hint</summary>

`ViewContainerRef.remove(0)`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, inputBinding, viewChild, ViewContainerRef } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-note', template: `{{ text() }} ` })
class Note {
  readonly text = input.required<string>();
}

@Component({ selector: 'app-stack', template: `<ng-container #slot />` })
class Stack {
  private readonly slot = viewChild.required('slot', { read: ViewContainerRef });
  push(text: string): void {
    this.slot().createComponent(Note, { bindings: [inputBinding('text', () => text)] });
  }
  shift(): void {
    this.slot().remove(0);
  }
}

const fixture = await render(Stack);
const text = () => (fixture.nativeElement as HTMLElement).textContent!.trim();
fixture.componentInstance.push('a');
fixture.componentInstance.push('b');
await fixture.whenStable();
console.log(text());
fixture.componentInstance.shift();
await fixture.whenStable();
console.log(text());
```

```text
a b
b
```

</details>

## 3. A pluggable formatter

**Task:** all registered functions apply in turn.

**Expected result:** `HELLO!`.

<details><summary>Hint</summary>

A multi token of functions.

</details>

<details><summary>Solution</summary>

```ts
import { inject, InjectionToken, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Step = (value: string) => string;
const STEPS = new InjectionToken<Step[]>('steps');

@Service()
class Formatter {
  private readonly steps = inject(STEPS, { optional: true }) ?? [];
  format(value: string): string {
    return this.steps.reduce((result, step) => step(result), value);
  }
}

TestBed.configureTestingModule({
  providers: [
    { provide: STEPS, useValue: (v: string) => v.toUpperCase(), multi: true },
    { provide: STEPS, useValue: (v: string) => `${v}!`, multi: true },
  ],
});
console.log(TestBed.inject(Formatter).format('hello'));
```

```text
HELLO!
```

</details>

---
title: "Exercises: 12 · Change detection"
lang: en
track: angular
kind: module
doc: exercises
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 12 · Change detection

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A clock

**Task:** fix a component so a value from a timer appears on screen.

**Expected result:** `tick`.

<details><summary>Hint</summary>

A signal instead of a field.

</details>

<details><summary>Solution</summary>

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-clock', template: `{{ text() }}` })
class Clock {
  protected readonly text = signal('');
  constructor() {
    setTimeout(() => this.text.set('tick'), 5);
  }
}

const fixture = await render(Clock);
await new Promise((resolve) => setTimeout(resolve, 20));
console.log(html(fixture));
```

```text
tick
```

</details>

## 2. A task list

**Task:** adding an item must update the child component.

**Expected result:** `a,b`.

<details><summary>Hint</summary>

A new array.

</details>

<details><summary>Solution</summary>

```ts
import { Component, input, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-list', template: `{{ items().join() }}` })
class List {
  readonly items = input.required<readonly string[]>();
}

@Component({ selector: 'app-page', imports: [List], template: `<app-list [items]="items()" />` })
class Page {
  readonly items = signal<readonly string[]>(['a']);
  add(item: string): void {
    this.items.update((list) => [...list, item]);
  }
}

const fixture = await render(Page);
fixture.componentInstance.add('b');
await fixture.whenStable();
console.log((fixture.nativeElement as HTMLElement).textContent);
```

```text
a,b
```

</details>

## 3. Scroll to the newest

**Task:** after adding a message, print the text of the last list item from the DOM.

**Expected result:** `second`.

<details><summary>Hint</summary>

`afterNextRender` with an `injector`.

</details>

<details><summary>Solution</summary>

```ts
import { afterNextRender, Component, ElementRef, inject, Injector, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-chat', template: `@for (m of messages(); track $index) { <p>{{ m }}</p> }` })
class Chat {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  readonly messages = signal(['first']);

  send(message: string): void {
    this.messages.update((m) => [...m, message]);
    afterNextRender(
      () => console.log(this.host.nativeElement.querySelector('p:last-of-type')?.textContent),
      { injector: this.injector },
    );
  }
}

const fixture = await render(Chat);
fixture.componentInstance.send('second');
await fixture.whenStable();
```

```text
second
```

</details>

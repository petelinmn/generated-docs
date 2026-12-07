---
title: "Exercises: 06 · Directives and pipes"
lang: en
track: angular
kind: module
doc: exercises
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 06 · Directives and pipes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A reading time pipe

**Task:** turn a word count into `N min`, at least 1.

**Expected result:** `1 min | 3 min`.

<details><summary>Hint</summary>

`Math.max` and `Math.ceil`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, Pipe, PipeTransform } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'readingTime' })
class ReadingTimePipe implements PipeTransform {
  transform(words: number, perMinute = 200): string {
    return `${Math.max(1, Math.ceil(words / perMinute))} min`;
  }
}

@Component({
  selector: 'app-root',
  imports: [ReadingTimePipe],
  template: `{{ 50 | readingTime }} | {{ 450 | readingTime }}`,
})
class App {}

console.log(html(await render(App)));
```

```text
1 min | 3 min
```

</details>

## 2. An external link directive

**Task:** add `target="_blank"` and `rel="noopener noreferrer"` to links.

**Expected result:** A link with three attributes.

<details><summary>Hint</summary>

Static values in `host`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, Directive } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: 'a[appExternal]',
  host: { target: '_blank', rel: 'noopener noreferrer' },
})
class External {}

@Component({
  selector: 'app-root',
  imports: [External],
  template: `<a appExternal href="https://angular.dev">Docs</a>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<a target="_blank" rel="noopener noreferrer" appexternal="" href="https://angular.dev">Docs</a>
```

</details>

## 3. A custom unless

**Task:** a structural directive shows content when the condition is false.

**Expected result:** `offline` is shown, then nothing.

<details><summary>Hint</summary>

`effect` with `ViewContainerRef`.

</details>

<details><summary>Solution</summary>

```ts
import { Component, Directive, effect, inject, input, signal, TemplateRef, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appUnless]' })
class Unless {
  readonly appUnless = input.required<boolean>();

  constructor() {
    const template = inject(TemplateRef);
    const container = inject(ViewContainerRef);
    effect(() => {
      container.clear();
      if (!this.appUnless()) container.createEmbeddedView(template);
    });
  }
}

@Component({
  selector: 'app-root',
  imports: [Unless],
  template: `<p *appUnless="online()">offline</p>`,
})
class App {
  readonly online = signal(false);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.online.set(true);
await fixture.whenStable();
console.log(`[${html(fixture)}]`);
```

```text
<p>offline</p>
[]
```

</details>

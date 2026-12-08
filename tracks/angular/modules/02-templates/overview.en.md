---
title: "02 · Templates"
lang: en
track: angular
kind: module
doc: overview
slug: 02-templates
part: 1
levels: [1, 2, 3, 4]
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Templates

🌐 [Русский](overview.ru.md) · **English**

> An Angular template is HTML with bindings: properties in square brackets, events in parentheses, and branching and loops written as `@if`, `@for`, `@switch` blocks. The compiler type-checks inside the template.

## In short

All examples and error messages come from compiling with `ngc` 22.3.2 and running in jsdom.

## Key ideas

- `{{ }}` prints text; HTML is not executed.
- `[x]` is a property, `[attr.x]` an attribute, `(x)` an event.
- `@for` requires `track`.
- `@let` declares a local template variable.
- Template expressions are a subset of JavaScript without globals.

## Minimal example

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <ul>
      @for (item of items(); track item.id; let i = $index, last = $last) {
        <li>{{ i + 1 }}/{{ $count }} {{ item.name }}{{ last ? '.' : ';' }}</li>
      } @empty {
        <li>Nothing here</li>
      }
    </ul>
  `,
})
class App {
  readonly items = signal([
    { id: 1, name: 'tea' },
    { id: 2, name: 'jam' },
  ]);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.items.set([]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<ul><li>1/2 tea;</li><li>2/2 jam.</li></ul>
<ul><li>Nothing here</li></ul>
```

## When to use and when not

| Task | Syntax |
|---|---|
| Print a value | `{{ value() }}` |
| Set an element property | `[disabled]="busy()"` |
| An attribute with no property (ARIA, SVG) | `[attr.aria-label]` |
| Toggle a class | `[class.active]` |
| A list | `@for … track` |
| Several variants of one value | `@switch` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | bindings, events, @if and @for |
| [2. Advanced theory](advanced.en.md) | @switch, @let, template variables |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 02-templates level 5` |
| 6. Tests | not created yet — `/learn angular 02-templates level 6` |

## Related materials

- [01 · Basics and the CLI](../../modules/01-basics-and-cli/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JSX and components in React](../../../react/modules/01-components-and-jsx/overview.en.md)
- [Angular signals](../03-signals/overview.en.md)
- [Angular component interaction](../04-component-interaction/overview.en.md)
- [Angular styling and animations](../14-styling-and-animations/overview.en.md)
- [Angular security](../18-security/overview.en.md)

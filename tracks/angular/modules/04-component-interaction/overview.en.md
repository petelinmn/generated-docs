---
title: "04 · Component interaction"
lang: en
track: angular
kind: module
doc: overview
slug: 04-component-interaction
part: 1
levels: [1, 2, 3, 4]
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Component interaction

🌐 [Русский](overview.ru.md) · **English**

> Data flows down through inputs, events flow up through outputs. A component accepts the parent's markup with `ng-content` and reaches elements of its own template with queries.

## In short

Hook order, projection and queries are checked by running on Angular 22.3.2.

## Key ideas

- `input` and `input.required` are read-only signals.
- An `output` is a component event and does not bubble through the DOM.
- A `model` is an input with feedback, `[(x)]`.
- `ng-content` projects the parent's markup.
- `viewChild` and `contentChildren` queries are signals too.

## Minimal example

```ts
import { Component, model, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-rating',
  template: `<button (click)="stars.set(stars() + 1)">{{ stars() }} stars</button>`,
})
class Rating {
  readonly stars = model(0);
}

@Component({
  selector: 'app-root',
  imports: [Rating],
  template: `<app-rating [(stars)]="value" (starsChange)="log($event)" /> parent: {{ value() }}`,
})
class App {
  readonly value = signal(3);
  protected log(v: number): void {
    console.log('starsChange', v);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.value.set(10); // parent to child
await fixture.whenStable();
console.log(html(fixture));
```

```text
starsChange 4
<app-rating><button>4 stars</button></app-rating> parent: 4
<app-rating><button>10 stars</button></app-rating> parent: 10
```

## When to use and when not

| Task | Tool |
|---|---|
| Pass data down | `input` |
| Tell the parent | `output` |
| An editable value | `model` |
| A wrapper with arbitrary content | `ng-content` |
| Focus or measure an element | `viewChild` and `afterNextRender` |
| Distant components | a service |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | input, output, content projection |
| [2. Advanced theory](advanced.en.md) | model, queries, lifecycle |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 04-component-interaction level 5` |
| 6. Tests | not created yet — `/learn angular 04-component-interaction level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [Props and composition in React](../../../react/modules/02-props-and-composition/overview.en.md)
- [Angular dependency injection](../05-dependency-injection/overview.en.md)
- [Angular directives and pipes](../06-directives-and-pipes/overview.en.md)
- [Angular routing](../07-routing/overview.en.md)
- [Angular change detection](../12-change-detection/overview.en.md)
- [Angular styling and animations](../14-styling-and-animations/overview.en.md)

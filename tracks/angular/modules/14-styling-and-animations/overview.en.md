---
title: "14 · Styling and animations"
lang: en
track: angular
kind: module
doc: overview
slug: 14-styling-and-animations
part: 2
levels: [1, 2, 3, 4]
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Styling and animations

🌐 [Русский](overview.ru.md) · **English**

> A component's styles apply only to its own template by default. Classes and styles are changed with bindings, and elements are animated in and out with plain CSS via `animate.enter` and `animate.leave`.

## In short

The examples ran on Angular 22.3.2 in jsdom. jsdom does not paint the page, so markup, classes and generated CSS were checked, not the visual result.

## Key ideas

- Component styles are scoped (`Emulated`).
- `:host` is the component's own element.
- `[class.x]` and `[style.y]` are the main bindings.
- `animate.enter` and `animate.leave` apply CSS classes.
- Avoid `::ng-deep`.

## Minimal example

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-bar',
  template: `<div class="bar"
    [class.active]="active()"
    [class]="extra()"
    [style.width.%]="percent()"
    [style.--accent]="color()"></div>`,
})
class Bar {
  readonly active = signal(true);
  readonly extra = signal(['round', 'wide']);
  readonly percent = signal(40);
  readonly color = signal('teal');
}

const fixture = await render(Bar);
console.log(html(fixture));
fixture.componentInstance.active.set(false);
fixture.componentInstance.percent.set(90);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<div class="bar round wide active" style="width: 40%; --accent: teal;"></div>
<div class="bar round wide" style="width: 90%; --accent: teal;"></div>
```

## When to use and when not

| Task | Tool |
|---|---|
| toggle a state | `[class.x]` |
| a numeric value from code | `[style.width.px]` |
| a theme adjustable from outside | CSS variables |
| style the component element itself | `:host` |
| shared typography and reset | a global stylesheet |
| enter and leave animation | `animate.enter`, `animate.leave` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | component styles, classes |
| [2. Advanced theory](advanced.en.md) | encapsulation, precedence, animations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 14-styling-and-animations level 5` |
| 6. Tests | not created yet — `/learn angular 14-styling-and-animations level 6` |

## Related materials

- [02 · Templates](../../modules/02-templates/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

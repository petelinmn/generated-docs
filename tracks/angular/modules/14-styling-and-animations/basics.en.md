---
title: "14 · Styling and animations: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Styling and animations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Component styles, classes and values.

## Where styles go

| Place | Effect |
|---|---|
| `styles` in `@Component` | a CSS string, for this component only |
| `styleUrl` | a file next to the component |
| the project's `styles.css` | global |

A CLI-generated project already has `styles.css` and a stylesheet for the root component.

## Class and style bindings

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

## The component element

```ts
import { Component, computed, input } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-badge',
  styles: `:host { display: inline-block } :host(.danger) { color: red }`,
  host: {
    class: 'badge',
    '[class.danger]': 'danger()',
    '[style.--size.px]': 'size()',
  },
  template: `<ng-content />`,
})
class Badge {
  readonly level = input(0);
  protected readonly danger = computed(() => this.level() > 2);
  protected readonly size = computed(() => 12 + this.level());
}

@Component({ selector: 'app-page', imports: [Badge], template: `<app-badge [level]="3" class="top">3</app-badge>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-badge class="badge top danger" style="--size: 15px;">3</app-badge>
```

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)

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
updated: 2026-12-24
---

# 14 · Styling and animations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 13](../13-testing/basics.en.md) the application was tested and here it gets its look. By the end of the module the reader can:

- choose where to keep styles: in the component, in a file next to it or globally;
- switch classes and styles with bindings and pass values into CSS through variables;
- style the component's own tag with `:host` and `host`.

## The model: styles with their own room

**Style encapsulation** is a property of a component: its CSS does not leave its markup. Angular marks the component's elements with an attribute and rewrites selectors so that they require this mark. So the class `.chip` in one component does not colour `.chip` in another and there is no need to invent unique class names. The general look of the page (fonts, colours) is set by global styles in `styles.css` and details by component styles. CSS variables (`--accent`) pass through the component boundary and serve as a channel for customisation.

```mermaid
flowchart TD
  G["styles.css: global, fonts and variables"] --> P["page"]
  P --> C["StatusChip: styles scoped by _ngcontent mark"]
  P --> N["Banner: encapsulation None, global effect"]
  G -.->|"--css-variables"| C
```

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

## A scenario: an order status chip

The `StatusChip` component shows the order status: the class `paid` is switched by a binding, the dot size is set by a CSS variable through `[style.--dot-size.px]` and the class `compact` on the component's own tag through `host`. The `Banner` component turns encapsulation off to show the difference.

```ts
import { Component, ViewEncapsulation, input } from '@angular/core';
import { render } from './harness';

// Default encapsulation: the styles belong to this component only
@Component({
  selector: 'app-status-chip',
  styles: `
    :host { display: inline-block }
    .chip { color: #555 }
    .chip.paid { color: green }
  `,
  host: { '[class.compact]': 'compact()' },
  template: `<span class="chip" [class.paid]="status() === 'paid'" [style.--dot-size.px]="compact() ? 6 : 10">{{ status() }}</span>`,
})
class StatusChip {
  readonly status = input('new');
  readonly compact = input(false);
}

// No encapsulation: the style leaks to the whole page
@Component({
  selector: 'app-banner',
  encapsulation: ViewEncapsulation.None,
  styles: `.note { color: blue }`,
  template: `<i class="note">sale</i>`,
})
class Banner {}

@Component({
  selector: 'app-page',
  imports: [StatusChip, Banner],
  template: `
    <app-status-chip status="paid" [compact]="true" />
    <span class="chip">outside</span>
    <app-banner />
  `,
})
class Page {}

const fixture = await render(Page);
const clean = (text: string) => text.replace(/a-c\d+/g, 'a-c1').replace(/<!--[\s\S]*?-->/g, '').replace(/\s+/g, ' ');

console.log(clean((fixture.nativeElement as HTMLElement).innerHTML).trim());
for (const style of Array.from(document.head.querySelectorAll('style'))) console.log(clean(style.textContent ?? '').trim());

```

```text
<app-status-chip status="paid" _nghost-a-c1="" class="compact"><span _ngcontent-a-c1="" class="chip paid" style="--dot-size: 6px;">paid</span></app-status-chip><span class="chip">outside</span><app-banner><i class="note">sale</i></app-banner>
[_nghost-a-c1] { display: inline-block } .chip[_ngcontent-a-c1] { color: #555 } .chip.paid[_ngcontent-a-c1] { color: green }
.note { color: blue }
```

### Walkthrough

- The element inside `StatusChip` got the attribute `_ngcontent-a-c1` and the tag itself `_nghost-a-c1`: these are component marks by which the style is applied.
- The rule `.chip` in the component's styles became `.chip[_ngcontent-a-c1]` and `:host` became `[_nghost-a-c1]`: the style works only inside the component. The element `<span class="chip">outside</span>` on the page without a mark is not coloured.
- The class `compact` and the variable `--dot-size: 6px` are computed from the inputs; `host` binds them to the `<app-status-chip>` tag.
- `Banner` has encapsulation turned off: the rule `.note { color: blue }` stays without marks and affects any `.note` element of the page. This is done only for shared styles.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the look of one component | `styles` / `styleUrl` with encapsulation | global styles with long names |
| theme, fonts, style reset | global `styles.css` and CSS variables | duplication in every component |
| the look depends on state | `[class.x]`, `[style.x]` | gluing a `class` string by hand |
| the style of the component's own tag | `:host`, `host: { '[class.x]': ... }` | a class on a wrapper inside the template |
| styles that must act deep inside another component | CSS variables | `ViewEncapsulation.None` and overriding foreign classes |

Comparison with analogues: In [React](../../../react/overview.en.md) style isolation comes from CSS modules or CSS-in-JS; in Angular it is built into the component. The principles of working with the DOM and events are in [JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.en.md). Enter and leave animations are described in the [documentation](https://angular.dev/guide/animations); a check by running in Node.js (jsdom) is impossible here because computed styles and transitions live in the browser.

## Try it yourself

1. Why did `<span class="chip">outside</span>` on the page stay uncoloured?
2. What changes if `encapsulation: ViewEncapsulation.None` is set on `StatusChip`?
3. How can an accent colour be passed to a component without changing its code?

<details>
<summary>Answers</summary>

1. The selector `.chip` was rewritten to `.chip[_ngcontent-a-c1]` and the page element has no such mark.
2. The marks disappear and `.chip { color: #555 }` starts to act on any `.chip` on the page, including `outside`.
3. A CSS variable on the tag: `<app-status-chip style="--accent: teal">` and inside the component the style reads `var(--accent)`. Variables pass through the encapsulation boundary.

</details>

## Summary

- Component styles: `styles` (a string) or `styleUrl` (a file); global ones in `styles.css`.
- Component styles are isolated by the `_ngcontent` and `_nghost` marks.
- `[class.x]`, `[class]`, `[style.x]` switch the look by state; CSS variables are set with `[style.--name]`.
- `:host` and `host` style the component's own tag.
- Animations and checks in a real browser are beyond Node.js: they are written and checked in the application.

**Next:** the application looks decent and next it matters that it is fast: lazy loading, `@defer` and bundle size are in [module 15](../15-performance/basics.en.md).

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

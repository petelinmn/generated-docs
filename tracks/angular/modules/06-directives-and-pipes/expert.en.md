---
title: "06 · Directives and pipes: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Directives and pipes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Template context, composition and binding conflicts.

## A typed context

```ts
import { Component, Directive, inject, input, OnInit, TemplateRef, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

type RepeatContext = { $implicit: number; total: number };

@Directive({ selector: '[appRepeat]' })
class Repeat implements OnInit {
  readonly appRepeat = input.required<number>();
  private readonly template = inject<TemplateRef<RepeatContext>>(TemplateRef);
  private readonly container = inject(ViewContainerRef);

  // Types the let- variables in templates.
  static ngTemplateContextGuard(_directive: Repeat, context: unknown): context is RepeatContext {
    return true;
  }

  ngOnInit(): void {
    const total = this.appRepeat();
    for (let i = 1; i <= total; i++) {
      this.container.createEmbeddedView(this.template, { $implicit: i, total });
    }
  }
}

@Component({
  selector: 'app-root',
  imports: [Repeat],
  template: `<i *appRepeat="3; let n; let t = total">{{ n }}/{{ t }} </i>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<i>1/3 </i><i>2/3 </i><i>3/3 </i>
```

## hostDirectives

```ts
import { Component, Directive, input, output } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: '[appTooltip]',
  host: { '[attr.title]': 'text()', '(click)': 'opened.emit()' },
})
class Tooltip {
  readonly text = input('');
  readonly opened = output<void>();

  constructor() {
    console.log('tooltip directive');
  }
}

@Component({
  selector: 'app-help',
  hostDirectives: [{ directive: Tooltip, inputs: ['text: hint'], outputs: ['opened'] }],
  template: `?`,
})
class Help {
  constructor() {
    console.log('help component');
  }
}

@Component({
  selector: 'app-root',
  imports: [Help],
  template: `<app-help hint="Shortcuts" (opened)="log()" />`,
})
class App {
  protected log(): void {
    console.log('opened');
  }
}

const fixture = await render(App);
console.log(html(fixture).replace(' hint="Shortcuts"', ''));
(fixture.nativeElement as HTMLElement).querySelector('app-help')!.dispatchEvent(new MouseEvent('click'));
```

```text
tooltip directive
help component
<app-help title="Shortcuts">?</app-help>
opened
```

A host directive's inputs and outputs are not exposed unless listed. Its constructor runs before the component's.

## exportAs

```ts
import { Component, Directive, signal } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appToggle]', exportAs: 'toggle' })
class Toggle {
  readonly open = signal(false);
  flip(): void {
    this.open.update((v) => !v);
  }
}

@Component({
  selector: 'app-root',
  imports: [Toggle],
  template: `
    <section appToggle #panel="toggle">
      <button (click)="panel.flip()">Details</button>
      @if (panel.open()) { <p>More text</p> }
    </section>
  `,
})
class App {}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture).replace(' apptoggle=""', ''));
```

```text
<section><button>Details</button><p>More text</p></section>
```

## Binding conflicts

```ts
import { Component, Directive } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appCard]', host: { class: 'from-directive', '[style.color]': "'red'" } })
class Card {}

@Component({
  selector: 'app-root',
  imports: [Card],
  template: `<div appCard class="static" [style.color]="'blue'">x</div>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<div appcard="" class="from-directive static" style="color: blue;">x</div>
```

Classes are merged, and in a style conflict the template binding wins.

## Reference

| Pipe | Purpose |
|---|---|
| `uppercase`, `lowercase`, `titlecase` | case |
| `number`, `percent`, `currency` | numbers |
| `date` | dates |
| `json` | debugging |
| `slice`, `keyvalue` | arrays and objects |
| `async` | a promise or `Observable` |
| `i18nPlural`, `i18nSelect` | choosing a text form |

Outside templates use the `formatDate`, `formatNumber`, `formatCurrency`, `formatPercent` functions instead of pipes.

`NgIf`, `NgForOf` and `NgSwitch` are marked deprecated since 20.0 in the Angular typings: use `@if`, `@for`, `@switch`. `NgClass` and `NgStyle` carry no such mark, though `[class]` and `[style]` bindings usually suffice. `@HostBinding` and `@HostListener` remain for compatibility; `host` is recommended.

> ⚠️ Check: `lowercase`, `i18nPlural`, `i18nSelect` and the formatting functions were not run here.

## Pitfalls

- A pure pipe does not notice array or object mutation.
- A heavy impure pipe slows down every check.
- `a ? b : c | pipe` applies the pipe to `c` only.
- `keyvalue` sorts keys rather than keeping insertion order.
- Date and number formats depend on the application locale.
- Only one `*` structural directive is allowed per element.
- Direct DOM changes through `ElementRef` hinder server rendering and can open XSS.

> ⚠️ Check: Locales, two directives on one element and `ElementRef` risks were not run here; the rest is shown by the examples.

## Interview questions

<details><summary>1. What does `host` define?</summary>

The element's bindings and handlers.

→ [basics](basics.en.md#an-attribute-directive)

</details>

<details><summary>2. What separates pipe parameters?</summary>

Colons.

→ [basics](basics.en.md#built-in-pipes)

</details>

<details><summary>3. Must `uppercase` be imported?</summary>

Yes.

→ [basics](basics.en.md#a-pipe-must-be-imported)

</details>

<details><summary>4. When is a pure pipe called?</summary>

On a new value or reference.

→ [advanced](advanced.en.md#a-pure-pipe)

</details>

<details><summary>5. Which binds tighter, a pipe or `?:`?</summary>

The pipe.

→ [advanced](advanced.en.md#pipe-precedence)

</details>

<details><summary>6. Who unsubscribes with `async`?</summary>

The pipe itself.

→ [advanced](advanced.en.md#async)

</details>

<details><summary>7. What does a structural directive inject?</summary>

`TemplateRef` and `ViewContainerRef`.

→ [advanced](advanced.en.md#a-structural-directive)

</details>

<details><summary>8. Why `ngTemplateContextGuard`?</summary>

To type `let` variables.

→ [expert](expert.en.md#a-typed-context)

</details>

<details><summary>9. Are host directive inputs exposed by default?</summary>

No.

→ [expert](expert.en.md#hostdirectives)

</details>

<details><summary>10. Which wins a style conflict?</summary>

The template binding.

→ [expert](expert.en.md#binding-conflicts)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [Strings, numbers and dates in JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [Directives](https://angular.dev/guide/directives)
- [Attribute directives](https://angular.dev/guide/directives/attribute-directives)
- [Structural directives](https://angular.dev/guide/directives/structural-directives)
- [Directive composition](https://angular.dev/guide/directives/directive-composition-api)
- [Pipes](https://angular.dev/guide/templates/pipes)
- [Host elements](https://angular.dev/guide/components/host-elements)

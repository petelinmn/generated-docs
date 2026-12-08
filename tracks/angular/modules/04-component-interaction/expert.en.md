---
title: "04 · Component interaction: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Component interaction: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Projection and event pitfalls, RxJS interop, reference.

## Projected content is always created

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-heavy', template: `heavy` })
class Heavy {
  constructor() {
    console.log('Heavy created');
  }
}

@Component({
  selector: 'app-panel',
  template: `@if (open()) { <ng-content /> }`,
})
class Panel {
  readonly open = signal(false);
}

@Component({
  selector: 'app-root',
  imports: [Panel, Heavy],
  template: `<app-panel><app-heavy /></app-panel>`,
})
class App {}

console.log(html(await render(App)));
```

```text
Heavy created
<app-panel></app-panel>
```

The component was created although the panel is closed: projected content belongs to the parent. For lazy content use `ng-template` or `@defer`.

## Component events do not bubble

```ts
import { Component, output, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-child', template: `<button (click)="saved.emit()">Save</button>` })
class Child {
  readonly saved = output<void>();
}

@Component({
  selector: 'app-root',
  imports: [Child],
  template: `
    <section (saved)="seen('section')" (click)="seen('click on section')">
      <app-child (saved)="seen('app-child')" />
    </section>
  `,
})
class App {
  readonly log = signal<string[]>([]);
  protected seen(where: string): void {
    this.log.update((l) => [...l, where]);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
console.log(fixture.componentInstance.log().join(' | '));
```

```text
app-child | click on section
```

The native `click` reached `section`, but `saved` was heard only by the listener on `app-child` itself.

## Outputs and RxJS

```ts
import { Component, output } from '@angular/core';
import { outputFromObservable, outputToObservable } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { map, Subject } from 'rxjs';

@Component({ selector: 'app-search', template: `` })
class Search {
  readonly input$ = new Subject<string>();
  readonly query = outputFromObservable(this.input$.pipe(map((v) => v.trim())));
  readonly cleared = output<void>();
}

const fixture = TestBed.createComponent(Search);
const search = fixture.componentInstance;

search.query.subscribe((v) => console.log('query', v));
outputToObservable(search.cleared).subscribe(() => console.log('cleared'));

search.input$.next('  tea ');
search.cleared.emit();
```

```text
query tea
cleared
```

## Inputs in tests

```ts
import { Component, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({ selector: 'app-hello', template: `Hello, {{ name() }}` })
class Hello {
  readonly name = input.required<string>();
}

const fixture = TestBed.createComponent(Hello);
fixture.componentRef.setInput('name', 'Ann');
await fixture.whenStable();
console.log(html(fixture));
```

```text
Hello, Ann
```

## Reference

| API | Notes |
|---|---|
| `input(d, { alias, transform })` | only in a field initialiser |
| `input.required<T>()` | a missing binding is a build error |
| `model(d)`, `model.required()` | has `alias`, no `transform` |
| `output<T>({ alias })` | `emit`, `subscribe` |
| `viewChild`, `viewChildren` | the own template |
| `contentChild`, `contentChildren` | projected content |
| `viewChild.required` | no `undefined` in the type |
| the `read` option | what to return: `ElementRef`, `TemplateRef`, a service |
| `ngProjectAs` | target a slot under another selector |

| Order on creation |
|---|
| `constructor`, `ngOnChanges`, `ngOnInit`, `ngDoCheck`, `ngAfterContentInit`, `ngAfterContentChecked`, `ngAfterViewInit`, `ngAfterViewChecked`, then `afterNextRender` and `afterEveryRender` |

The `afterNextRender` and `afterEveryRender` callbacks do not run during server rendering. Queries never cross component boundaries. The `@Input`, `@Output` and `@ViewChild` decorators still work and appear in older code.

> ⚠️ Check: `read`, `ngProjectAs`, `model.required`, the decorators and the server rendering behaviour come from the documentation; they were not run here.

## Pitfalls

- `amount="5"` passes a string; a number needs brackets or `numberAttribute`.
- `disabled="false"` without `booleanAttribute` is a non-empty, hence truthy, string.
- A required input read in the constructor through a method throws `NG0950`.
- Mutating an object received as input changes the parent's data and triggers no update.
- An `@if` around `ng-content` does not stop the content from being created.
- An output named like a native event confuses readers.
- Hooks of a component and directives on one element have no guaranteed order.

> ⚠️ Check: Input object mutation, name clashes and directive hook order were not run here.

## Interview questions

<details><summary>1. Can an `input` be written?</summary>

No.

→ [basics](basics.en.md#inputs)

</details>

<details><summary>2. When is a missing required input found?</summary>

At compile time.

→ [basics](basics.en.md#the-compiler-checks-inputs)

</details>

<details><summary>3. What is `$event` for an output?</summary>

The `emit` argument.

→ [basics](basics.en.md#outputs)

</details>

<details><summary>4. When is `ng-content` fallback shown?</summary>

When the slot is empty.

→ [basics](basics.en.md#content-projection)

</details>

<details><summary>5. Which comes first, `ngOnChanges` or `ngOnInit`?</summary>

`ngOnChanges`.

→ [basics](basics.en.md#lifecycle)

</details>

<details><summary>6. Which output does a `model` named `x` create?</summary>

`xChange`.

→ [advanced](advanced.en.md#model)

</details>

<details><summary>7. Does `contentChildren` see nested ones by default?</summary>

No.

→ [advanced](advanced.en.md#content-queries)

</details>

<details><summary>8. Where are inputs first available?</summary>

In `ngOnInit`.

→ [advanced](advanced.en.md#inputs-are-not-ready-in-the-constructor)

</details>

<details><summary>9. Is a hidden projected component created?</summary>

Yes.

→ [expert](expert.en.md#projected-content-is-always-created)

</details>

<details><summary>10. Does an `output` bubble?</summary>

No.

→ [expert](expert.en.md#component-events-do-not-bubble)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [Props and composition in React](../../../react/modules/02-props-and-composition/overview.en.md)

## Sources

- [Inputs](https://angular.dev/guide/components/inputs)
- [Outputs](https://angular.dev/guide/components/outputs)
- [Content projection](https://angular.dev/guide/components/content-projection)
- [Queries](https://angular.dev/guide/components/queries)
- [Lifecycle](https://angular.dev/guide/components/lifecycle)

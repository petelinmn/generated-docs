---
title: "20 · Internals and migration"
lang: en
track: angular
kind: module
doc: overview
slug: 20-internals-and-migration
part: 3
levels: [1, 2, 3, 4]
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 20 · Internals and migration

🌐 [Русский](overview.ru.md) · **English**

> The compiler turns a template into plain JavaScript functions, and signals form a dependency graph. Knowing this makes errors and profiles easier to read. Ready-made migrations help move to new APIs.

## In short

The compiler output comes from `ngc`; the migrations were run with Angular CLI 22.3 on a sample legacy component.

## Key ideas

- A template compiles to a function with create and update modes.
- `computed` is lazy and recomputes when read.
- Dependencies are rediscovered on every computation.
- Update one major version at a time with `ng update`.
- Migrations do most of the work, not all of it.

## Minimal example

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-hello',
  template: `<h1>Hello, {{ name() }}</h1>
    @if (open()) { <p>details</p> }
    <button (click)="open.set(!open())">toggle</button>`,
})
export class Hello {
  readonly name = signal('Ann');
  readonly open = signal(false);
}
```

```js
function Hello_Conditional_2_Template(rf, ctx) { if (rf & 1) {
    i0.ɵɵdomElementStart(0, "p");
    i0.ɵɵtext(1, "details");
    i0.ɵɵdomElementEnd();
} }

// inside Hello.ɵcmp = ɵɵdefineComponent({ ... })
template: function Hello_Template(rf, ctx) { if (rf & 1) {
            i0.ɵɵdomElementStart(0, "h1");
            i0.ɵɵtext(1);
            i0.ɵɵdomElementEnd();
            i0.ɵɵconditionalCreate(2, Hello_Conditional_2_Template, 2, 0, "p");
            i0.ɵɵdomElementStart(3, "button", 0);
            i0.ɵɵdomListener("click", function Hello_Template_button_click_3_listener() { return ctx.open.set(!ctx.open()); });
            i0.ɵɵtext(4, "toggle");
            i0.ɵɵdomElementEnd();
        } if (rf & 2) {
            i0.ɵɵadvance();
            i0.ɵɵtextInterpolate1("Hello, ", ctx.name());
            i0.ɵɵadvance();
            i0.ɵɵconditional(ctx.open() ? 2 : -1);
        } }
```

## When to use and when not

| Task | Where to look |
|---|---|
| upgrade the version | `ng update`, the update guide |
| move to signals and new syntax | `ng generate @angular/core:…` schematics |
| understand an odd template error | the generated code and the NG number |
| find extra recomputations | the signal graph, a profile |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | version updates and migrations |
| [2. Advanced theory](advanced.en.md) | what the compiler emits, the signal graph |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 20-internals-and-migration level 5` |
| 6. Tests | not created yet — `/learn angular 20-internals-and-migration level 6` |

## Related materials

- [01 · Basics and CLI](../../modules/01-basics-and-cli/overview.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)

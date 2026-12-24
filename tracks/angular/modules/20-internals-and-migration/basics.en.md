---
title: "20 · Internals and migration: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-24
---

# 20 · Internals and migration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The last module of the basic course concerns two questions. The first: how what the reader worked with is built, the compiler turns templates into code. The second: how to update a project when new Angular versions come out and old techniques are replaced by new ones. By the end of the module the reader can:

- explain what the compiler does with a template (AOT) and why errors are found at build time;
- update a project with `ng update` and apply migrations;
- convert a component to `@if`, `@for`, `input()` and `output()` and know what a migration will not do on its own.

## The model: a blueprint and a move

A template in `@Component` is a blueprint and the browser needs commands “create an element”, “set text”. The **compiler** (Ivy/AOT, ahead-of-time) turns the blueprint into a function of such instructions in advance, at build time: it creates the DOM once and then on each change updates only the changed bindings. So template errors are found before running (`NG8001`, `TS2339` in [module 01](../01-basics-and-cli/basics.en.md)) and the code in the browser is small. A **migration** is a move to new techniques: `ng update` updates packages and schematics (`ng generate @angular/core:<name>`) rewrite code automatically but what cannot be rewritten safely is left to you.

```mermaid
flowchart LR
  T["template (blueprint)"] --> C["compiler at build time"]
  C --> F["function of Ivy instructions"]
  F --> D["DOM created once, bindings updated"]
  U["ng update + schematics"] --> N["new APIs: @if, @for, input(), output()"]
```

## Updating the version

```bash
ng update                        # what can be updated
ng update @angular/core @angular/cli
```

`ng update` changes versions in `package.json` and runs the migrations shipped with the packages. Move one major version at a time from a clean working tree, and run the build and tests after each.

> ⚠️ Check: `ng update` was not run here: it needs a project on an old version and registry access.

## Before

```ts
import { NgClass, NgForOf, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Cart } from '../cart';

@Component({
  selector: 'app-legacy',
  imports: [NgIf, NgForOf, NgClass],
  template: `
    <p *ngIf="title; else none" [ngClass]="{ big: large }">{{ title }}</p>
    <ng-template #none><p>untitled</p></ng-template>
    <button *ngFor="let item of items" (click)="picked.emit(item)">{{ item }}</button>
  `,
})
export class Legacy {
  @Input() title = '';
  @Input() large = false;
  @Input() items: string[] = [];
  @Output() picked = new EventEmitter<string>();

  constructor(private readonly cart: Cart) {}
}
```

## After

Run in order: `control-flow`, `ngclass-to-class`, `signal-input-migration`, `output-migration`, `inject-migration` and `cleanup-unused-imports`, each as `ng generate @angular/core:<name>`:

```ts
import { Component, Input, input, output, inject } from '@angular/core';
import { Cart } from '../cart';

@Component({
  selector: 'app-legacy',
  template: `
    @if (title) {
      <p [class.big]="large()">{{ title }}</p>
    } @else {
      <p>untitled</p>
    }
    @for (item of items(); track item) {
      <button (click)="picked.emit(item)">{{ item }}</button>
    }
  `,
})
export class Legacy {
  private readonly cart = inject(Cart);

  @Input() title = '';
  readonly large = input(false);
  readonly items = input<string[]>([]);
  readonly picked = output<string>();
}
```

## What is left to do by hand

The `title` input was not converted, and the `Input` import stayed. With `--insert-todos` the migration explains why:

```ts
  // TODO: Skipped for migration because:
  //  This input is used in a control flow expression (e.g. `@if` or `*ngIf`)
  //  and migrating would break narrowing currently.
  @Input() title = '';
```

A signal input is read by calling it, and TypeScript does not narrow a type across two calls. The fix is `@if (title(); as value)`.

## A scenario: an old and a new component side by side

The same component is written in the old style (`*ngIf`, `*ngFor`, `@Input`, `@Output`) and in the new one (`@if`, `@for`, `input()`, `output()`). The parent prints both with the same data and the outputs are compared. At the end it is shown what the compiler turns a template into.

```ts
import { NgClass, NgForOf, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output, input, output, signal } from '@angular/core';
import { render, html } from './harness';

// Before: the old style (directives, decorators)
@Component({
  selector: 'app-legacy',
  imports: [NgIf, NgForOf, NgClass],
  template: `
    <p *ngIf="title; else none" [ngClass]="{ big: large }">{{ title }}</p>
    <ng-template #none><p>untitled</p></ng-template>
    <button *ngFor="let item of items" (click)="picked.emit(item)">{{ item }}</button>
  `,
})
class Legacy {
  @Input() title = '';
  @Input() large = false;
  @Input() items: string[] = [];
  @Output() picked = new EventEmitter<string>();
}

// After: control flow, signal inputs, output()
@Component({
  selector: 'app-modern',
  template: `
    @if (title(); as value) {
      <p [class.big]="large()">{{ value }}</p>
    } @else {
      <p>untitled</p>
    }
    @for (item of items(); track item) {
      <button (click)="picked.emit(item)">{{ item }}</button>
    }
  `,
})
class Modern {
  readonly title = input('');
  readonly large = input(false);
  readonly items = input<string[]>([]);
  readonly picked = output<string>();
}

@Component({
  selector: 'app-compare',
  imports: [Legacy, Modern],
  template: `
    <app-legacy [title]="title()" [large]="true" [items]="['tea', 'jam']" (picked)="log.push('legacy ' + $event)" />
    <app-modern [title]="title()" [large]="true" [items]="['tea', 'jam']" (picked)="log.push('modern ' + $event)" />
  `,
})
class Compare {
  readonly title = signal('Order');
  readonly log: string[] = [];
}

const fixture = await render(Compare);
const root = fixture.nativeElement as HTMLElement;
const strip = (s: string) => s.replace(/<!--[\s\S]*?-->/g, '').replace(/<\/?app-(legacy|modern)>/g, '').replace(/\s+/g, ' ').trim();
const [legacy, modern] = Array.from(root.children);
console.log('legacy:', strip(legacy.outerHTML));
console.log('modern:', strip(modern.outerHTML));

legacy.querySelector('button')!.click();
modern.querySelector('button')!.click();
fixture.componentInstance.title.set('');
await fixture.whenStable();
console.log('events:', fixture.componentInstance.log.join(', '));
console.log('empty title, legacy:', strip(legacy.outerHTML).split('<button')[0]);
console.log('empty title, modern:', strip(modern.outerHTML).split('<button')[0]);

// The compiler turned the template into a function of instructions
const compiled = String((Modern as any).ɵcmp.template).replace(/\s+/g, ' ');
console.log('compiled template starts with:', compiled.slice(0, 130));

```

```text
legacy: <p class="big">Order</p><button>tea</button><button>jam</button>
modern: <p class="big">Order</p><button>tea</button><button>jam</button>
events: legacy tea, modern tea
empty title, legacy: <p>untitled</p>
empty title, modern: <p>untitled</p>
compiled template starts with: function Modern_Template(rf, ctx) { if (rf & 1) { i0.ɵɵconditionalCreate(0, Modern_Conditional_0_Template, 2, 3, "p", 0)(1, Modern
```

### Walkthrough

- Both variants gave the same markup and the same events: a migration changes the form of the code but not the behaviour.
- With an empty title both showed `untitled`: the condition `*ngIf="title"` and `@if (title(); as value)` treat an empty string as false in the same way.
- The entry `@if (title(); as value)` is the technique for a signal input: the value is saved in `value` and TypeScript infers the type after the check (the section “What is left to do by hand” explains why the migration did not replace this input itself).
- The template is not interpreted in the browser: the compiler turned it into a function of instruction calls (for example `ɵɵconditionalCreate`) that creates the DOM and updates only the changed bindings.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| pull up the Angular version | `ng update` one major version at a time | a jump over several versions |
| convert templates to `@if`/`@for` | the `control-flow` migration | hand-editing hundreds of files |
| convert inputs and outputs to the new API | the `signal-input-migration`, `output-migration` migrations | leaving as is if there is no reason: the old API works |
| understand an error in generated code | reading the template and instructions, debugging in the browser | trying to work around an error without understanding the cause |
| check that a migration broke nothing | a build and tests after each step ([module 13](../13-testing/basics.en.md)) | migrating all packages at once without checks |

Comparison with analogues: In [React](../../../react/overview.en.md) JSX is turned into function calls at build time and changes are found by comparing a virtual tree at run time; Angular generates code in advance that knows exactly which places to update. Blazor and Angular share the component principle but [Blazor](../../../blazor/overview.en.md) runs on .NET.

## Try it yourself

1. What changes in the scenario output if `@if (title())` is written instead of `@if (title(); as value)` and `{{ title() }}` is used?
2. Why can one not “jump” from version 19 straight to 22?
3. What does the `cleanup-unused-imports` schematic do and why is it run last?

<details>
<summary>Answers</summary>

1. The output stays the same: the value is read from the signal again. The `as value` technique is for narrowing the type and for reading the signal once.
2. A package's migrations are designed for a move from the previous major version: they know what changed in exactly this pair of versions. A jump over versions skips the intermediate migrations.
3. It removes from the components' `imports` the directives and pipes that stopped being used after the other migrations (for example `NgIf`) so it runs at the end.

</details>

## Summary

- The compiler turns a template into a function of instructions at build time: errors are found before running.
- `ng update` updates packages and runs migrations; versions are changed one major at a time.
- The `@angular/core` schematics move code to `@if`/`@for`, signal inputs, `output()`, `inject()`.
- A migration leaves some code, for example an input that type narrowing depends on; such places are fixed by hand.
- A build and tests are run after each step.

**Next:** this ends the basic Angular course: the next level is the [advanced theory](advanced.en.md) of this module and others; the [project and code review tasks of the track](../../overview.en.md) consolidate the material.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics and CLI](../../modules/01-basics-and-cli/overview.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)

## Sources

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)

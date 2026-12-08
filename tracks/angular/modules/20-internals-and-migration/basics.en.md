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
updated: 2026-12-08
---

# 20 · Internals and migration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Updates and migrations.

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

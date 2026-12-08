---
title: "20 · Internals and migration: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 20 · Internals and migration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). How it works: the compiler and signals.

## What the compiler does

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

`rf & 1` creates the nodes (once), `rf & 2` updates bindings (on each check). The update walks to the right node (`ɵɵadvance`) and changes only it: there is no virtual DOM.

## A lazy graph

```ts
import { computed, signal } from '@angular/core';

const useNick = signal(false);
const name = signal('Ann');
const nick = signal('annie');
let runs = 0;

const label = computed(() => (runs++, useNick() ? nick() : name()));
console.log('nothing read yet:', runs);

console.log(label(), runs);
nick.set('nn'); // not a dependency right now
console.log(label(), runs);
useNick.set(true);
console.log(label(), runs);
name.set('Bob'); // no longer a dependency
console.log(label(), runs);
```

```text
nothing read yet: 0
Ann 1
Ann 1
nn 2
nn 2
```

## An equal value stops the wave

```ts
import { computed, signal } from '@angular/core';

const n = signal(1);
let parity = 0;
let message = 0;
const even = computed(() => (parity++, n() % 2 === 0));
const text = computed(() => (message++, even() ? 'even' : 'odd'));

text();
n.set(3); // parity stays the same
console.log(text(), 'even ran', parity, 'times, text ran', message);
```

```text
odd even ran 2 times, text ran 1
```

## No intermediate states

```ts
import { effect, signal, computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';

const n = signal(1);
const double = computed(() => n() * 2);
const triple = computed(() => n() * 3);

TestBed.runInInjectionContext(() => effect(() => console.log(n(), double(), triple())));
TestBed.tick();
n.set(2);
n.set(10);
TestBed.tick();
```

```text
1 2 3
10 20 30
```

The effect never saw an inconsistent triple, nor the value `2`: it runs after the changes, not on each one.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Basics and CLI](../../modules/01-basics-and-cli/overview.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)

## Sources

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)

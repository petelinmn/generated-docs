---
title: "20 · Внутреннее устройство и миграции: продвинутая теория"
lang: ru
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

# 20 · Внутреннее устройство и миграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Что делает компилятор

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

`rf & 1` — создание узлов (один раз), `rf & 2` — обновление привязок (при проверке). Обновление переходит к нужному узлу (`ɵɵadvance`) и меняет только его: виртуального DOM нет.

## Ленивый граф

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

## Равное значение останавливает волну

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

## Без промежуточных состояний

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

Эффект не увидел несогласованной тройки и значения `2`: он выполняется после изменений, а не на каждое.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)

## Источники

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)

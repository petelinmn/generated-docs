---
title: "04 · Взаимодействие компонентов: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Взаимодействие компонентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Входы, выходы и проекция содержимого.

## Входы

```ts
import { Component, computed, input, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-price',
  template: `<b>{{ label() }}</b>`,
})
class Price {
  readonly amount = input.required<number>();
  readonly currency = input('EUR'); // optional, with a default
  protected readonly label = computed(() => `${this.amount()} ${this.currency()}`);
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price [amount]="total()" /> <app-price [amount]="5" currency="USD" />`,
})
class App {
  readonly total = signal(10);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.total.set(12);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-price><b>10 EUR</b></app-price><app-price currency="USD"><b>5 USD</b></app-price>
<app-price><b>12 EUR</b></app-price><app-price currency="USD"><b>5 USD</b></app-price>
```

## Компилятор проверяет входы

Забыли обязательный вход:

```ts
import { Component, input } from '@angular/core';

@Component({ selector: 'app-price', template: `{{ amount() }}` })
class Price {
  readonly amount = input.required<number>();
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price />`,
})
export class App {}
```

```text
main.ts:11:15 - error NG8008: Required input 'amount' from component Price must be specified.

11   template: `<app-price />`,
                 ~~~~~~~~~
```

Строка вместо числа — атрибут без скобок всегда строка:

```ts
import { Component, input } from '@angular/core';

@Component({ selector: 'app-price', template: `{{ amount() }}` })
class Price {
  readonly amount = input.required<number>();
}

@Component({
  selector: 'app-root',
  imports: [Price],
  template: `<app-price amount="5" />`,
})
export class App {}
```

```text
main.ts:11:25 - error TS2322: Type 'string' is not assignable to type 'number'.

11   template: `<app-price amount="5" />`,
                           ~~~~~~
```

## Выходы

```ts
import { Component, output, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-stepper',
  template: `<button (click)="step.emit(5)">+5</button>`,
})
class Stepper {
  readonly step = output<number>();
}

@Component({
  selector: 'app-root',
  imports: [Stepper],
  template: `<app-stepper (step)="add($event)" />`,
})
class App {
  readonly total = signal(0);

  protected add(value: number): void {
    this.total.update((t) => t + value);
  }
}

const fixture = await render(App);
const button = (fixture.nativeElement as HTMLElement).querySelector('button')!;
button.click();
button.click();
console.log(fixture.componentInstance.total());
```

```text
10
```

`$event` — то, что передано в `emit`.

## Проекция контента

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-card',
  template: `
    <header><ng-content select="[card-title]">Untitled</ng-content></header>
    <div><ng-content /></div>
  `,
})
class Card {}

@Component({
  selector: 'app-root',
  imports: [Card],
  template: `
    <app-card><h2 card-title>Order</h2><p>Two items</p></app-card>
    <app-card><p>No title here</p></app-card>
  `,
})
class App {}

console.log(html(await render(App)).replace(/<\/app-card>/g, '</app-card>\n'));
```

```text
<app-card><header><h2 card-title="">Order</h2></header><div><p>Two items</p></div></app-card>
<app-card><header>Untitled</header><div><p>No title here</p></div></app-card>
```

Содержимое внутри `<ng-content>` — запасное: показывается, когда в слот ничего не передано.

## Жизненный цикл

```ts
import { afterNextRender, Component, input, OnChanges, signal, SimpleChanges } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-child', template: `{{ value() }}` })
class Child implements OnChanges {
  readonly value = input.required<number>();

  constructor() {
    console.log('constructor');
    afterNextRender(() => console.log('afterNextRender'));
  }
  ngOnChanges(changes: SimpleChanges): void {
    const c = changes['value']!;
    console.log('ngOnChanges', c.previousValue, '->', c.currentValue);
  }
  ngOnInit(): void {
    console.log('ngOnInit', this.value());
  }
  ngAfterContentInit(): void {
    console.log('ngAfterContentInit');
  }
  ngAfterViewInit(): void {
    console.log('ngAfterViewInit');
  }
  ngOnDestroy(): void {
    console.log('ngOnDestroy');
  }
}

@Component({
  selector: 'app-root',
  imports: [Child],
  template: `@if (show()) { <app-child [value]="value()" /> }`,
})
class App {
  readonly show = signal(true);
  readonly value = signal(1);
}

const fixture = await render(App);
console.log('--- update');
fixture.componentInstance.value.set(2);
await fixture.whenStable();
console.log('--- remove');
fixture.componentInstance.show.set(false);
await fixture.whenStable();
```

```text
constructor
ngOnChanges undefined -> 1
ngOnInit 1
ngAfterContentInit
ngAfterViewInit
afterNextRender
--- update
ngOnChanges 1 -> 2
--- remove
ngOnDestroy
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [Пропсы и композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)

## Источники

- [Inputs](https://angular.dev/guide/components/inputs)
- [Outputs](https://angular.dev/guide/components/outputs)
- [Content projection](https://angular.dev/guide/components/content-projection)
- [Queries](https://angular.dev/guide/components/queries)
- [Lifecycle](https://angular.dev/guide/components/lifecycle)

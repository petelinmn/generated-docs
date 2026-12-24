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
updated: 2026-12-24
---

# 04 · Взаимодействие компонентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 03](../03-signals/basics.ru.md) состояние жило в одном компоненте. Приложение состоит из многих компонентов, поэтому им нужно обмениваться данными. К концу модуля читатель умеет:

- передавать данные потомку через `input` и принимать события через `output`;
- делать рамки, наполнение которых приходит от родителя, через проекцию содержимого;
- понимать, когда вызываются хуки жизненного цикла.

## Модель: розетка и кнопка

Компонент — устройство с интерфейсом: **входы** (input) — розетки, куда родитель подаёт значения; **выходы** (output) — кнопки, через которые потомок сообщает о событии. **Проекция содержимого** (content projection) — окна в корпусе: родитель вставляет свою разметку в места, которые отметил потомок тегом `<ng-content>`. Данные идут вниз, события — вверх, поэтому состояние всегда есть у одного владельца.

```mermaid
flowchart TD
  P["Order (owns the state)"] -->|"[item] input"| C["OrderItem"]
  C -->|"(qtyChange) output"| P
  P -.->|"projected markup"| F["Panel: ng-content slots"]
```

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

## Сценарий: позиции заказа в рамке

Родитель `Order` хранит позиции и итог. Потомок `OrderItem` получает позицию через `input` и сообщает об изменении количества через `output`. Рамка `Panel` получает заголовок и тело через проекцию содержимого.

```ts
import { Component, computed, input, output, signal } from '@angular/core';
import { render, html } from './harness';

type Item = { id: number; title: string; price: number; qty: number };

// The child receives data through an input and reports a change through an output
@Component({
  selector: 'app-order-item',
  template: `
    <span>{{ item().title }} x{{ item().qty }}</span>
    <button (click)="qtyChange.emit({ id: item().id, qty: item().qty + 1 })">+</button>
  `,
})
class OrderItem {
  readonly item = input.required<Item>();
  readonly qtyChange = output<{ id: number; qty: number }>();
}

// A reusable frame: the title and the body come from the parent
@Component({
  selector: 'app-panel',
  template: `<section><h2><ng-content select="[panel-title]">Untitled</ng-content></h2><ng-content /></section>`,
})
class Panel {}

@Component({
  selector: 'app-order',
  imports: [OrderItem, Panel],
  template: `
    <app-panel>
      <span panel-title>Order #1042: {{ total() }} $</span>
      @for (item of items(); track item.id) {
        <app-order-item [item]="item" (qtyChange)="setQty($event)" />
      }
    </app-panel>
  `,
})
class Order {
  protected readonly items = signal<Item[]>([
    { id: 1, title: 'Tea', price: 5, qty: 1 },
    { id: 2, title: 'Jam', price: 8, qty: 2 },
  ]);
  protected readonly total = computed(() => this.items().reduce((sum, i) => sum + i.price * i.qty, 0));

  protected setQty(change: { id: number; qty: number }): void {
    this.items.update((items) => items.map((i) => (i.id === change.id ? { ...i, qty: change.qty } : i)));
  }
}

const fixture = await render(Order);
const show = () => console.log(html(fixture));

show();
(fixture.nativeElement as HTMLElement).querySelector('button')!.click(); // "+" on Tea
await fixture.whenStable();
show();

```

```text
<app-panel><section><h2><span panel-title="">Order #1042: 21 $</span></h2><app-order-item><span>Tea x1</span><button>+</button></app-order-item><app-order-item><span>Jam x2</span><button>+</button></app-order-item></section></app-panel>
<app-panel><section><h2><span panel-title="">Order #1042: 26 $</span></h2><app-order-item><span>Tea x2</span><button>+</button></app-order-item><app-order-item><span>Jam x2</span><button>+</button></app-order-item></section></app-panel>
```

### Разбор

- Данные идут вниз, события — вверх: `[item]="item"` передаёт позицию потомку, а `(qtyChange)="setQty($event)"` возвращает новое количество родителю.
- Потомок не меняет входную позицию, а только сообщает о желании; изменяет состояние владелец, поэтому итог в заголовке пересчитался с `21` до `26` (`5 + 8 * 2` и `5 * 2 + 8 * 2`).
- Заголовок `Order #1042` попал в слот `h2` по атрибуту `panel-title`, остальное — в слот без селектора, как показано в разметке: `<h2>` внутри `<section>` и позиции после него.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| передать данные потомку | `input` / `input.required` | общий изменяемый объект |
| сообщить родителю о событии | `output` | вызов метода родителя из потомка |
| двустороннее поле «значение — редактор» | `model` | пара `input` + `output` вручную |
| рамка, карточка, модальное окно с произвольным содержимым | `<ng-content>` | вход со строкой HTML |
| общее состояние далёких компонентов | сервис ([модуль 05](../05-dependency-injection/basics.ru.md)) | цепочка входов и выходов через всю иерархию |

Сравнение с аналогами: Входы и выходы Angular соответствуют пропсам и коллбэкам в [React](../../../react/modules/02-props-and-composition/basics.ru.md); проекция содержимого — это `children` и слоты. Отличие: компилятор шаблонов проверяет обязательные входы и типы при сборке (разделы «Компилятор проверяет входы» и «Входы» выше).

## Попробуйте сами

1. Что произойдёт, если в `<app-order-item>` не передать `[item]`?
2. Почему потомок в сценарии не меняет `item().qty` сам?
3. Что выведет `<h2>`, если у родителя нет элемента с атрибутом `panel-title`?

<details>
<summary>Ответы</summary>

1. Сборка завершится ошибкой `NG8008: Required input 'item' ... must be specified`: вход объявлен как `input.required`.
2. Владелец состояния — родитель; потомок получает позицию как значение и лишь сообщает о событии, а родитель меняет данные. Так источник правды один, и потоки данных предсказуемы.
3. Текст по умолчанию из `<ng-content select="[panel-title]">Untitled</ng-content>`: содержимое внутри `ng-content` показывается, если в слот ничего не передано.

</details>

## Итоги

- `input` и `input.required` получают значения от родителя; читают их как сигналы.
- `output` и `emit` сообщают о событии; родитель слушает `(имя)` и берёт данные из `$event`.
- `<ng-content>` и `select` разбирают разметку родителя по слотам; содержимое внутри тега — запасное.
- Состояние держит один владелец: данные идут вниз, события вверх.
- Компилятор проверяет наличие и типы входов при сборке.

**Дальше:** чтобы далёкие компоненты не передавали значения по цепочке, используют сервисы. Что такое внедрение зависимостей и как подключить сервис — в [модуле 05](../05-dependency-injection/basics.ru.md).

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

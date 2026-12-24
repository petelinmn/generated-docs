---
title: "17 · Динамические компоненты и продвинутое DI: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 17 · Динамические компоненты и продвинутое DI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 05](../05-dependency-injection/basics.ru.md) сервисы подключались по классу, а в [модуле 04](../04-component-interaction/basics.ru.md) компоненты вставлялись в шаблон по имени тега. Иногда нужно решить, какой компонент показать, уже во время работы, и расширять приложение без правки существующего кода. К концу модуля читатель умеет:

- показывать компонент, выбранный значением, через `NgComponentOutlet` и создавать его из кода;
- принимать шаблон от вызывающего через `ng-template`;
- собирать расширения через токены с `multi: true` и необязательные зависимости.

## Модель: розетки и вилки

Обычный компонент вставляется «намертво» тегом `<app-card-form>`. **Динамический компонент** — розетка, в которую подключают разные вилки: класс компонента лежит в переменной (`Type<unknown>`), и приложение само выбирает, что вставить. Так же с разметкой: **`ng-template`** — кусок разметки, который можно передать как значение и подставить в другом месте с данными (`context`). Подключаемые части собирают токены: провайдер с `multi: true` не заменяет предыдущий, а добавляет запись в общий массив, поэтому новые модули расширяют приложение, не трогая чужой код.

```mermaid
flowchart LR
  P1["provider: card"] --> T["token PAYMENT_METHODS (array)"]
  P2["provider: invoice"] --> T
  T --> C["Checkout reads the list"]
  C -->|"selected().form"| O["NgComponentOutlet"]
  O --> F["CardForm or InvoiceForm"]
```

## NgComponentOutlet

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, input, signal, Type } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-text', template: `<p>{{ value() }}</p>` })
class TextWidget {
  readonly value = input.required<string>();
}

@Component({ selector: 'app-bold', template: `<b>{{ value() }}</b>` })
class BoldWidget {
  readonly value = input.required<string>();
}

@Component({
  selector: 'app-host',
  imports: [NgComponentOutlet],
  template: `<ng-container *ngComponentOutlet="widget(); inputs: { value: 'hello' }" />`,
})
class Host {
  readonly widget = signal<Type<unknown>>(TextWidget);
}

const fixture = await render(Host);
console.log(html(fixture));
fixture.componentInstance.widget.set(BoldWidget);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-text><p>hello</p></app-text>
<app-bold><b>hello</b></app-bold>
```

## Создание из кода

```ts
import {
  Component, ComponentRef, input, inputBinding, output, outputBinding, signal, viewChild, ViewContainerRef,
} from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-toast', template: `<button (click)="closed.emit()">{{ text() }}</button>` })
class Toast {
  readonly text = input.required<string>();
  readonly closed = output<void>();
}

@Component({ selector: 'app-area', template: `<ng-container #slot />` })
class Area {
  private readonly slot = viewChild.required('slot', { read: ViewContainerRef });
  readonly message = signal('saved');

  show(): void {
    const ref: ComponentRef<Toast> = this.slot().createComponent(Toast, {
      bindings: [
        inputBinding('text', this.message), // stays reactive
        outputBinding('closed', () => ref.destroy()),
      ],
    });
  }
}

const fixture = await render(Area);
fixture.componentInstance.show();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.message.set('saved twice');
await fixture.whenStable();
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(JSON.stringify(html(fixture)));
```

```text
<app-toast><button>saved</button></app-toast>
<app-toast><button>saved twice</button></app-toast>
""
```

Компонент вставляется рядом с элементом-якорем и уничтожается вызовом `destroy`.

## Шаблон от вызывающего

```ts
import { NgTemplateOutlet } from '@angular/common';
import { Component, contentChild, input, TemplateRef } from '@angular/core';
import { render, html } from './harness';

type Row = { $implicit: string; index: number };

@Component({
  selector: 'app-list',
  imports: [NgTemplateOutlet],
  template: `@for (item of items(); track item) {
    <ng-container *ngTemplateOutlet="row(); context: { $implicit: item, index: $index }" />
  }`,
})
class List {
  readonly items = input.required<string[]>();
  protected readonly row = contentChild.required<TemplateRef<Row>>(TemplateRef);
}

@Component({
  selector: 'app-page',
  imports: [List],
  template: `<app-list [items]="['tea', 'jam']">
    <ng-template let-name let-i="index"><p>{{ i + 1 }}. {{ name }}</p></ng-template>
  </app-list>`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<app-list><p>1. tea</p><p>2. jam</p></app-list>
```

## Сценарий: способы оплаты как подключаемые части

Страница оплаты не знает конкретных способов: каждый способ добавляет запись в токен `PAYMENT_METHODS` с `multi: true`, а форму выбранного способа показывает `NgComponentOutlet`. Новый способ оплаты подключается провайдером, без изменения `Checkout`. Токен `SURCHARGE` необязателен: если провайдера нет, `inject` с `optional: true` возвращает `null`.

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, InjectionToken, Type, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// Two payment forms: the checkout does not know them by name
@Component({ selector: 'app-card-form', template: `<p>Card number: <input /></p>` })
class CardForm {}

@Component({ selector: 'app-invoice-form', template: `<p>Company name: <input /></p>` })
class InvoiceForm {}

type PaymentMethod = { id: string; label: string; form: Type<unknown> };

// A multi token: every provider adds one item to the same array
const PAYMENT_METHODS = new InjectionToken<PaymentMethod[]>('PAYMENT_METHODS');
const SURCHARGE = new InjectionToken<number>('SURCHARGE');   // an optional extra setting

@Component({
  selector: 'app-checkout',
  imports: [NgComponentOutlet],
  template: `
    @for (m of methods; track m.id) { <button (click)="selected.set(m)">{{ m.label }}</button> }
    <ng-container *ngComponentOutlet="selected().form" />
    <small>surcharge: {{ surcharge }}</small>
  `,
})
class Checkout {
  protected readonly methods = inject(PAYMENT_METHODS);
  protected readonly surcharge = inject(SURCHARGE, { optional: true }) ?? 0;   // no provider: use a default
  protected readonly selected = signal(this.methods[0]);
}

TestBed.configureTestingModule({
  providers: [
    { provide: PAYMENT_METHODS, multi: true, useValue: { id: 'card', label: 'Card', form: CardForm } },
    { provide: PAYMENT_METHODS, multi: true, useValue: { id: 'invoice', label: 'Invoice', form: InvoiceForm } },
  ],
});

const fixture = await render(Checkout);
const root = fixture.nativeElement as HTMLElement;
const show = () => console.log(html(fixture));

show();
root.querySelectorAll('button')[1].click();       // choose "Invoice"
await fixture.whenStable();
show();

```

```text
<button>Card</button><button>Invoice</button><app-card-form><p>Card number: <input></p></app-card-form><small>surcharge: 0</small>
<button>Card</button><button>Invoice</button><app-invoice-form><p>Company name: <input></p></app-invoice-form><small>surcharge: 0</small>
```

### Разбор

- Два провайдера с `multi: true` собрались в один массив из двух способов; `Checkout` получил их через один `inject(PAYMENT_METHODS)` и вывел две кнопки.
- Сначала выбран первый способ, и `NgComponentOutlet` показал `CardForm`. После нажатия «Invoice» сигнал `selected` поменялся, и на его месте оказалась `InvoiceForm`: компонент подбирается по значению, а не по разметке.
- `surcharge: 0`: провайдера `SURCHARGE` нет, `inject` вернул `null`, и сработало значение по умолчанию после `??`. Без `optional: true` `inject` бросил бы `NG0201`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| набор взаимозаменяемых виджетов (формы оплаты, блоки панели) | `NgComponentOutlet` и реестр | цепочка `@if`/`@switch` по каждому виду |
| всплывающие окна, уведомления, вставка из кода | `ViewContainerRef.createComponent` | компонент, всегда присутствующий в шаблоне и скрытый |
| компонент, строки которого оформляет вызывающий | `ng-template` и `ngTemplateOutlet` | десяток входов для настройки вида |
| расширения, добавляемые модулями приложения | токен с `multi: true` | общий изменяемый массив |
| зависимость, которой может не быть | `inject(TOKEN, { optional: true })` | проверка внутри кода |
| заранее известный набор из двух-трёх вариантов | `@switch` | динамические компоненты |

Сравнение с аналогами: В [React](../../../react/modules/02-props-and-composition/basics.ru.md) компонент можно хранить в переменной и вставить как `<Widget />`, а часть разметки передать функцией (render props) или `children`; в Angular то же достигается `NgComponentOutlet`, `ng-template` и проекцией содержимого. Разновидности подключения зависимостей — в [проектировании: внедрение зависимостей](../../../software-design/modules/07-dependency-injection/basics.ru.md).

## Попробуйте сами

1. Что выведет `<small>`, если добавить провайдер `{ provide: SURCHARGE, useValue: 5 }`?
2. Чем `createComponent` отличается от `NgComponentOutlet`?
3. Как передать списку собственную разметку строки?

<details>
<summary>Ответы</summary>

1. `surcharge: 5`: провайдер найден, и `inject` возвращает его значение вместо `null`; значение по умолчанию после `??` не используется.
2. `NgComponentOutlet` — декларативный способ: компонент выбирается значением прямо в шаблоне. `createComponent` вызывают из кода (уведомление, диалог), он возвращает `ComponentRef`, который можно уничтожить или привязать входы через `bindings`.
3. Положить `<ng-template let-name>...</ng-template>` внутрь `<app-list>`; список получает его через `contentChild(TemplateRef)` и выводит через `ngTemplateOutlet` с `context` (раздел «Шаблон от вызывающего»).

</details>

## Итоги

- `NgComponentOutlet` показывает компонент, выбранный значением, а `createComponent` создаёт его из кода.
- `ng-template` и `ngTemplateOutlet` передают и подставляют разметку вместе с данными (`context`).
- Токен с `multi: true` собирает записи нескольких провайдеров в один массив.
- `inject(TOKEN, { optional: true })` возвращает `null`, если провайдера нет.
- Динамика нужна для расширяемых мест; для фиксированного набора проще `@switch`.

**Дальше:** гибкость требует осторожности с внешними данными. Как Angular защищает шаблоны от внедрения кода — в [модуле 18](../18-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)
- [Внедрение зависимостей в проектировании](../../../software-design/modules/07-dependency-injection/overview.ru.md)

## Источники

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)

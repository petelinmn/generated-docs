---
title: "06 · Директивы и пайпы: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 06 · Директивы и пайпы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 04](../04-component-interaction/basics.ru.md) поведение выносилось в компоненты, а в [модуле 05](../05-dependency-injection/basics.ru.md) — в сервисы. Здесь разобраны два способа расширить сами шаблоны: директивы и каналы. К концу модуля читатель умеет:

- написать атрибутную директиву и менять через `host` классы, атрибуты и события элемента;
- использовать встроенные каналы форматирования;
- создать собственный канал и объяснить, почему он «чистый».

## Модель: наклейка и фильтр

**Директива** (directive) — наклейка на элемент: добавляет ему поведение или вид, но не создаёт собственной разметки (в отличие от компонента, у которого есть шаблон). **Канал** (pipe) — фильтр в шаблоне: берёт значение слева от `|`, преобразует и отдаёт результат, например `price | currency`. **Чистый** (pure) канал — тот, что вызывается только при изменении входа: одинаковый вход всегда даёт тот же результат, поэтому повторный вызов не нужен.

```mermaid
flowchart LR
  V["order.total"] -->|"| currency"| F["$1,234.50"]
  E["&lt;p [appStatus]&gt;"] -->|"directive host"| R["class status-new + title"]
```

## Атрибутная директива

```ts
import { Component, Directive, input } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: '[appHighlight]',
  host: {
    class: 'highlight',
    '[style.background-color]': 'appHighlight()',
  },
})
class Highlight {
  readonly appHighlight = input('yellow');
}

@Component({
  selector: 'app-root',
  imports: [Highlight],
  template: `<p [appHighlight]="'pink'">a</p><p appHighlight="orange">b</p>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<p class="highlight" style="background-color: pink;">a</p><p apphighlight="orange" class="highlight" style="background-color: orange;">b</p>
```

`host` задаёт классы, стили, атрибуты и обработчики элемента.

## События хоста

```ts
import { Component, Directive, signal } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: 'button[appOnce]',
  host: {
    '(click)': 'used.set(true)',
    '[disabled]': 'used()',
    '[attr.aria-pressed]': 'used()',
  },
})
class Once {
  protected readonly used = signal(false);
}

@Component({ selector: 'app-root', imports: [Once], template: `<button appOnce>Pay</button>` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<button apponce="" aria-pressed="false">Pay</button>
<button apponce="" aria-pressed="true" disabled="">Pay</button>
```

## Встроенные пайпы

```ts
import {
  CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe,
} from '@angular/common';
import { Component } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe],
  template: `
    <p>{{ 'hello world' | uppercase }}</p>
    <p>{{ 'hello world' | titlecase }}</p>
    <p>{{ 1234.5 | currency }} | {{ 1234.5 | currency: 'EUR' : 'symbol' : '1.0-0' }}</p>
    <p>{{ 3.14159 | number: '1.2-2' }} | {{ 0.256 | percent: '1.1-1' }}</p>
    <p>{{ day | date }} | {{ day | date: 'yyyy-MM-dd HH:mm' : 'UTC' }}</p>
    <p>{{ list | slice: 1 : 3 }} | {{ data | json }}</p>
    <p>@for (entry of data | keyvalue; track entry.key) { {{ entry.key }}={{ entry.value }}; }</p>
  `,
})
class App {
  protected readonly day = new Date(Date.UTC(2026, 11, 7, 12, 30));
  protected readonly list = [1, 2, 3, 4];
  protected readonly data = { b: 2, a: 1 };
}

const fixture = await render(App);
for (const p of (fixture.nativeElement as HTMLElement).querySelectorAll('p')) console.log(p.textContent!.trim());
```

```text
HELLO WORLD
Hello World
$1,234.50 | €1,235
3.14 | 25.6%
Dec 7, 2026 | 2026-12-07 12:30
2,3 | {
  "b": 2,
  "a": 1
}
a=1;  b=2;
```

Параметры пайпа отделяются двоеточиями.

## Свой пайп

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'truncate' })
class TruncatePipe implements PipeTransform {
  transform(value: string, max = 10): string {
    return value.length > max ? `${value.slice(0, max)}…` : value;
  }
}

@Component({
  selector: 'app-root',
  imports: [TruncatePipe],
  template: `<p>{{ title() | truncate }}</p><p>{{ title() | truncate: 3 }}</p>`,
})
class App {
  protected readonly title = signal('Dependency injection');
}

console.log(html(await render(App)));
```

```text
<p>Dependency…</p><p>Dep…</p>
```

## Пайп нужно импортировать

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ 'a' | uppercase }}`,
})
export class App {}
```

```text
main.ts:5:23 - error NG8004: No pipe found with name 'uppercase'.
To fix this, import the "UpperCasePipe" class from "@angular/common" and add it to the "imports" array of the component.

5   template: `{{ 'a' | uppercase }}`,
                        ~~~~~~~~~
```

## Сценарий: список заказов со статусами

Директива `appStatus` вешает на любой элемент класс и подсказку по статусу заказа. Канал `orderNo` форматирует номер, а `currency` и `date` — встроенные. Счётчик `calls` показывает, как часто работает чистый канал.

```ts
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, Directive, Pipe, PipeTransform, input, signal } from '@angular/core';
import { render } from './harness';

type Status = 'new' | 'paid' | 'shipped';

// An attribute directive: adds a class and a title to ANY element
@Directive({
  selector: '[appStatus]',
  host: {
    '[class]': '"status-" + appStatus()',
    '[attr.title]': '"Status: " + appStatus()',
  },
})
class StatusDirective {
  readonly appStatus = input.required<Status>();
}

// A pipe: pure, so it runs only when its input changes
let calls = 0;
@Pipe({ name: 'orderNo' })
class OrderNoPipe implements PipeTransform {
  transform(id: number): string {
    calls += 1;
    return `#${String(id).padStart(5, '0')}`;
  }
}

@Component({
  selector: 'app-orders',
  imports: [StatusDirective, OrderNoPipe, CurrencyPipe, DatePipe],
  template: `
    @for (order of orders(); track order.id) {
      <p [appStatus]="order.status">
        {{ order.id | orderNo }} | {{ order.total | currency: 'USD' }} | {{ order.date | date: 'yyyy-MM-dd' : 'UTC' }}
      </p>
    }
  `,
})
class Orders {
  readonly orders = signal([
    { id: 7, status: 'new' as Status, total: 1234.5, date: new Date(Date.UTC(2026, 11, 7)) },
    { id: 42, status: 'shipped' as Status, total: 80, date: new Date(Date.UTC(2026, 11, 9)) },
  ]);
}

const fixture = await render(Orders);
const root = fixture.nativeElement as HTMLElement;
const show = () =>
  root.querySelectorAll('p').forEach((p) => console.log(`${p.className} | ${p.title} | ${p.textContent!.trim()}`));

show();
console.log('transform calls after first render:', calls);

// A change of one field of another order: the id values stay the same
fixture.componentInstance.orders.update((list) => list.map((o) => (o.id === 7 ? { ...o, status: 'paid' as Status } : o)));
await fixture.whenStable();
show();
console.log('transform calls after the status change:', calls);

```

```text
status-new | Status: new | #00007 | $1,234.50 | 2026-12-07
status-shipped | Status: shipped | #00042 | $80.00 | 2026-12-09
transform calls after first render: 2
status-paid | Status: paid | #00007 | $1,234.50 | 2026-12-07
status-shipped | Status: shipped | #00042 | $80.00 | 2026-12-09
transform calls after the status change: 2
```

### Разбор

- Директива не создаёт разметку: она меняет существующий `<p>` через `host` — класс `status-new` и атрибут `title` пришли от неё.
- Встроенные каналы вывели `$1,234.50` и дату `2026-12-07`; параметры канала разделяются двоеточиями.
- После первого вывода `transform` вызвался дважды, по одному разу на заказ. Смена статуса заказа 7 создала новый объект заказа, но `id` остался прежним, и чистый канал не вызван снова: `calls` не изменился.
- Класс и подсказка заказа 7 обновились на `status-paid`: директива следует за входом.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| форматировать значение для показа (дата, деньги, регистр) | канал | метод компонента, который вызывается при каждой проверке |
| добавить поведение любому элементу (подсветка, фокус, подсказка) | атрибутная директива | копия логики в каждом компоненте |
| элемент с собственной разметкой | компонент | директива |
| бизнес-расчёт | сервис или `computed` ([модуль 03](../03-signals/basics.ru.md)) | канал |
| фильтрация большого списка | `computed` в классе | канал `filter` |

Сравнение с аналогами: Директивы Angular ближе всего к пользовательским хукам и обёрткам из [React](../../../react/modules/09-custom-hooks/basics.ru.md), каналы — к функциям форматирования вроде `Intl` и методов [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/basics.ru.md). Вместо старых структурных директив `*ngIf` и `*ngFor` используются блоки `@if` и `@for` ([модуль 02](../02-templates/basics.ru.md)).

## Попробуйте сами

1. Что изменится, если в сценарии заменить `track order.id` на `track $index`?
2. Почему канал `orderNo` нельзя использовать без `imports`?
3. Как задать директиве событие клика без `HostListener`?

<details>
<summary>Ответы</summary>

1. Для этого списка вывод не изменится; различие проявится при перестановке или удалении строк: с `$index` Angular привяжет узлы к позициям, а не к заказам.
2. Каналы в шаблоне подключаются через `imports` компонента; иначе компилятор сообщает `NG8004: No pipe found` (см. раздел «Канал нужно импортировать»).
3. В `host`: `'(click)': 'метод()'`, как в примере `Once` (раздел «События хоста»).

</details>

## Итоги

- Атрибутная директива добавляет элементу класс, атрибут или обработчик и не имеет своего шаблона.
- `host` заменяет `HostBinding` и `HostListener`: привязки пишут в метаданных директивы.
- Встроенные каналы форматируют даты, деньги, числа и объекты; параметры идут после двоеточия.
- Собственный канал — класс с методом `transform`; чистый канал вызывается только при изменении входа.
- И директивы, и каналы нужно перечислить в `imports` компонента.

**Дальше:** шаблоны, сервисы и директивы описывают одну страницу. Как перемещаться между страницами, передавать параметры и защищать маршруты — в [модуле 07](../07-routing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [Строки, числа и даты в JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md)

## Источники

- [Directives](https://angular.dev/guide/directives)
- [Attribute directives](https://angular.dev/guide/directives/attribute-directives)
- [Structural directives](https://angular.dev/guide/directives/structural-directives)
- [Directive composition](https://angular.dev/guide/directives/directive-composition-api)
- [Pipes](https://angular.dev/guide/templates/pipes)
- [Host elements](https://angular.dev/guide/components/host-elements)

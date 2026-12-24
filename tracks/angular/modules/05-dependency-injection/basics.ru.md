---
title: "05 · Внедрение зависимостей: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 05 · Внедрение зависимостей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 04](../04-component-interaction/basics.ru.md) данные шли от родителя к потомку. Когда компонентам нужно общее состояние или логика, цепочка входов и выходов неудобна. К концу модуля читатель умеет:

- объявить сервис и получить его через `inject`;
- понимать, откуда берётся экземпляр и когда он общий, а когда свой;
- подменить зависимость в тесте.

## Модель: склад инструментов

**Зависимость** (dependency) — объект, который нужен классу для работы: хранилище корзины, клиент сервера. Вместо того чтобы создавать его самому, класс просит у **инжектора** (injector) — «склада»: `inject(Cart)`. Склад знает, как создать объект, и выдаёт один и тот же экземпляр всем, кто просит. **Провайдер** (provider) — инструкция для склада: «по запросу `Cart` создай такой-то объект». Склады вложены друг в друга: компонент спрашивает свой склад, затем склад родителя и так до корневого.

```mermaid
flowchart BT
  C["Draft: providers [OrderService]"] --> R["root injector: OrderService, TAX_RATE"]
  H["Header"] --> R
  P["Product"] --> R
```

## Сервис

```ts
import { Component, computed, inject, Service, signal } from '@angular/core';
import { render, html } from './harness';

@Service()
class Cart {
  private readonly items = signal<string[]>([]);
  readonly count = computed(() => this.items().length);

  add(item: string): void {
    this.items.update((items) => [...items, item]);
  }
}

@Component({ selector: 'app-badge', template: `<b>{{ cart.count() }}</b>` })
class Badge {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-product', template: `<button (click)="cart.add('tea')">Buy</button>` })
class Product {
  protected readonly cart = inject(Cart);
}

@Component({ selector: 'app-root', imports: [Badge, Product], template: `<app-badge /><app-product />` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-badge><b>0</b></app-badge><app-product><button>Buy</button></app-product>
<app-badge><b>1</b></app-badge><app-product><button>Buy</button></app-product>
```

Оба компонента получили один и тот же объект.

## Service и Injectable

```ts
import { Injectable, inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Clock {
  now = () => '10:00';
}

@Injectable({ providedIn: 'root' }) // the older, longer form
class Greeter {
  private readonly clock = inject(Clock);
  greet = () => `Hello at ${this.clock.now()}`;
}

console.log(TestBed.inject(Greeter).greet());
console.log(TestBed.inject(Greeter) === TestBed.inject(Greeter));
```

```text
Hello at 10:00
true
```

`@Service()` — короткая форма `@Injectable({ providedIn: 'root' })`. Внедрять в него нужно через `inject`:

```ts
import { Service } from '@angular/core';

@Service()
export class Clock {}

@Service()
export class Greeter {
  constructor(private readonly clock: Clock) {}
}
```

```text
main.ts:7:14 - error NG2028: @Service class cannot use constructor dependency injection. Use the `inject` function instead.

7 export class Greeter {
               ~~~~~~~
```

## Когда провайдера нет

```ts
import { Injectable } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Injectable() // no providedIn and not listed anywhere
class Orphan {}

try {
  TestBed.inject(Orphan);
} catch (e) {
  console.log((e as Error).message.split('.')[0]);
}
```

```text
NG0201: No provider found for `Orphan`
```

## Где можно вызывать inject

```ts
import { Component, inject, Service } from '@angular/core';
import { render } from './harness';

@Service()
class Api {
  load = () => 'data';
}

@Component({ selector: 'app-root', template: `<button (click)="onClick()">go</button>` })
class App {
  private readonly api = inject(Api); // right: field initialiser

  protected onClick(): void {
    try {
      inject(Api); // wrong: the context is gone
    } catch (e) {
      console.log((e as Error).message.split(':')[0]);
    }
    console.log(this.api.load());
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
```

```text
NG0203
data
```

Контекст есть в конструкторе, инициализаторе поля, фабрике провайдера или токена, в guard и resolver маршрутизатора.

## Подмена в тестах

```ts
import { Component, inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Service()
class Weather {
  today(): string {
    throw new Error('real network call');
  }
}

@Component({ selector: 'app-root', template: `{{ today }}` })
class App {
  protected readonly today = inject(Weather).today();
}

TestBed.configureTestingModule({
  providers: [{ provide: Weather, useValue: { today: () => 'sunny' } }],
});
const fixture = TestBed.createComponent(App);
await fixture.whenStable();
console.log(html(fixture));
```

```text
sunny
```

## Сценарий: сервис заказа и ставка налога

`OrderService` хранит строки заказа и считает итог с налогом. Налог — число без класса, поэтому он получает токен `InjectionToken`. `Header` и `Product` берут один общий сервис, а `Draft` объявляет `providers: [OrderService]` и получает собственный экземпляр.

```ts
import { Component, InjectionToken, inject, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { render, html } from './harness';

// A configuration value has no class, so it gets a token
const TAX_RATE = new InjectionToken<number>('TAX_RATE', { factory: () => 0.2 });

@Service()
class OrderService {
  private readonly tax = inject(TAX_RATE);
  readonly lines = signal<number[]>([]);
  add(price: number): void {
    this.lines.update((l) => [...l, price]);
  }
  total(): number {
    return this.lines().reduce((s, p) => s + p, 0) * (1 + this.tax);
  }
}

@Component({ selector: 'app-header', template: `<b>{{ order.total() }}</b>` })
class Header {
  protected readonly order = inject(OrderService);
}

@Component({ selector: 'app-product', template: `<button (click)="order.add(50)">Buy</button>` })
class Product {
  protected readonly order = inject(OrderService);
}

// providers on the component: this component and its children get their OWN instance
@Component({
  selector: 'app-draft',
  providers: [OrderService],
  template: `<i>{{ order.total() }}</i><button (click)="order.add(10)">Try</button>`,
})
class Draft {
  protected readonly order = inject(OrderService);
}

@Component({
  selector: 'app-root',
  imports: [Header, Product, Draft],
  template: `<app-header /><app-product /><app-draft />`,
})
class App {}

const fixture = await render(App);
const [buy, draft] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
buy.click();
draft.click();
await fixture.whenStable();
console.log(html(fixture));
console.log('root total:', TestBed.inject(OrderService).total());

// The same service in a test, with the tax replaced
TestBed.resetTestingModule();
TestBed.configureTestingModule({ providers: [{ provide: TAX_RATE, useValue: 0 }] });
const service = TestBed.inject(OrderService);
service.add(50);
console.log('without tax:', service.total());

```

```text
<app-header><b>60</b></app-header><app-product><button>Buy</button></app-product><app-draft><i>12</i><button>Try</button></app-draft>
root total: 60
without tax: 50
```

### Разбор

- `Header` и `Product` вызывают `inject(OrderService)` и получают один объект: нажатие «Buy» добавило 50, и заголовок показывает `60` (`50 * 1.2`).
- `Draft` объявил сервис в `providers`, поэтому получил отдельный экземпляр: нажатие «Try» добавило 10 только в него, и он показывает `12`, а общий итог остался `60`.
- Токен `TAX_RATE` задан фабрикой со значением по умолчанию `0.2`; последняя пара строк показывает замену: в тесте `useValue: 0` убирает налог, и итог равен `50`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| общее состояние нескольких компонентов (корзина, пользователь) | сервис в корне (`@Service()`) | поле в корневом компоненте и цепочка входов |
| логика доступа к серверу | сервис с `inject(HttpClient)` | запросы прямо в компонентах |
| конфигурация, у которой нет класса | `InjectionToken` | глобальная константа: её не подменить в тесте |
| отдельный экземпляр на компонент | `providers` в компоненте | корневой сервис с «очисткой» состояния |
| простая чистая функция | обычная функция | сервис |

Сравнение с аналогами: DI в Angular встроена во фреймворк, в [React](../../../react/modules/08-context-and-reducers/basics.ru.md) похожую роль играют контекст и хуки; принцип описан в [модуле о внедрении зависимостей](../../../software-design/modules/07-dependency-injection/basics.ru.md), а в .NET — в [DI и конфигурации](../../../csharp/modules/13-di-config-logging/basics.ru.md). Отличие Angular: `inject` работает только в контексте внедрения (разделы выше).

## Попробуйте сами

1. Что покажет `Header`, если `Product` вызвал `order.add(50)` дважды?
2. Что изменится, если убрать `providers: [OrderService]` из `Draft`?
3. Почему токен `TAX_RATE` проще подменить в тесте, чем константу?

<details>
<summary>Ответы</summary>

1. `120` (`100 * 1.2`): оба компонента работают с одним сервисом, и итог растёт при каждом вызове.
2. `Draft` начнёт использовать общий сервис: «Try» добавит 10 в общий список, и заголовок покажет `72` (`60 * 1.2`), а не `60`: в общий итог попадёт и значение из `Draft`.
3. Значение берётся через `inject(TAX_RATE)`, а в тесте провайдер заменяют на `useValue: 0`. Константа импортирована напрямую, и её подменить нельзя.

</details>

## Итоги

- Сервис — класс с логикой или состоянием; `@Service()` делает его доступным во всём приложении одним экземпляром.
- Зависимости берут через `inject`, в конструкторе, инициализаторе поля или фабрике, но не в обработчике события.
- Провайдер в компоненте создаёт отдельный экземпляр для него и его потомков.
- `InjectionToken` нужен для значений без класса: настроек, констант.
- В тестах зависимость подменяют провайдером `useValue`.

**Дальше:** сервисы и компоненты готовы, а как расширять поведение самой разметки? Атрибуты, структурные директивы и каналы — в [модуле 06](../06-directives-and-pipes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [Внедрение зависимостей как принцип](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [DI в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [Dependency injection](https://angular.dev/guide/di)
- [Defining providers](https://angular.dev/guide/di/defining-dependency-providers)
- [Hierarchical injection](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [Injection context](https://angular.dev/guide/di/dependency-injection-context)
- [Service API](https://angular.dev/api/core/Service)

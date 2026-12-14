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
updated: 2026-12-08
---

# 05 · Внедрение зависимостей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Сервисы и способы их получить.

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

---
title: "05 · Внедрение зависимостей: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Внедрение зависимостей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Формы провайдера

```ts
import { inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';

class Logger {
  log = (m: string) => `plain: ${m}`;
}
class FancyLogger extends Logger {
  override log = (m: string) => `fancy: ${m}`;
}

const URL = new InjectionToken<string>('api url');
const CLIENT = new InjectionToken<string>('client');
const ALIAS = new InjectionToken<Logger>('alias');

TestBed.configureTestingModule({
  providers: [
    { provide: Logger, useClass: FancyLogger },
    { provide: URL, useValue: '/api' },
    { provide: CLIENT, useFactory: () => `client for ${inject(URL)}` },
    { provide: ALIAS, useExisting: Logger },
  ],
});

console.log(TestBed.inject(Logger).log('hi'));
console.log(TestBed.inject(CLIENT));
console.log(TestBed.inject(ALIAS) === TestBed.inject(Logger));
```

```text
fancy: hi
client for /api
true
```

## useClass против useExisting

```ts
import { Injectable, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Injectable()
class Store {}

const AS_CLASS = new InjectionToken<Store>('as class');
const AS_ALIAS = new InjectionToken<Store>('as alias');

TestBed.configureTestingModule({
  providers: [Store, { provide: AS_CLASS, useClass: Store }, { provide: AS_ALIAS, useExisting: Store }],
});

const store = TestBed.inject(Store);
console.log('useClass:', TestBed.inject(AS_CLASS) === store);
console.log('useExisting:', TestBed.inject(AS_ALIAS) === store);
```

```text
useClass: false
useExisting: true
```

## InjectionToken с фабрикой

```ts
import { inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Config = { retries: number };

// A token with a factory needs no provider.
const CONFIG = new InjectionToken<Config>('config', { factory: () => ({ retries: 3 }) });

console.log(TestBed.runInInjectionContext(() => inject(CONFIG).retries));

TestBed.resetTestingModule();
TestBed.configureTestingModule({ providers: [{ provide: CONFIG, useValue: { retries: 0 } }] });
console.log(TestBed.inject(CONFIG).retries);
```

```text
3
0
```

## Несколько значений

```ts
import { InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type Validator = (value: string) => string | null;
const VALIDATORS = new InjectionToken<Validator[]>('validators');

TestBed.configureTestingModule({
  providers: [
    { provide: VALIDATORS, multi: true, useValue: (v: string) => (v ? null : 'required') },
    { provide: VALIDATORS, multi: true, useValue: (v: string) => (v.length < 3 ? 'too short' : null) },
  ],
});

console.log(TestBed.inject(VALIDATORS).map((check) => check('')).join(', '));
```

```text
required, too short
```

## Иерархия инжекторов

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { render, html } from './harness';

const THEME = new InjectionToken<string>('theme', { factory: () => 'root' });

@Component({ selector: 'app-leaf', template: `{{ theme }};` })
class Leaf {
  protected readonly theme = inject(THEME);
}

@Component({
  selector: 'app-dark',
  imports: [Leaf],
  providers: [{ provide: THEME, useValue: 'dark' }],
  template: `<app-leaf />`,
})
class Dark {}

@Component({ selector: 'app-root', imports: [Leaf, Dark], template: `<app-leaf /><app-dark />` })
class App {}

console.log(html(await render(App)));
```

```text
<app-leaf>root;</app-leaf><app-dark><app-leaf>dark;</app-leaf></app-dark>
```

Ближайший провайдер выше по дереву выигрывает.

## Экземпляр на компонент

```ts
import { Component, DestroyRef, inject, Service, signal } from '@angular/core';
import { render, html } from './harness';

let created = 0;

@Service({ autoProvided: false }) // must be listed in providers
class Draft {
  readonly id = ++created;

  constructor() {
    inject(DestroyRef).onDestroy(() => console.log('draft', this.id, 'destroyed'));
  }
}

@Component({ selector: 'app-form', template: `{{ draft.id }}`, providers: [Draft] })
class Form {
  protected readonly draft = inject(Draft);
}

@Component({
  selector: 'app-root',
  imports: [Form],
  template: `<app-form /> @if (second()) { <app-form /> }`,
})
class App {
  readonly second = signal(true);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.second.set(false);
await fixture.whenStable();
```

```text
<app-form>1</app-form><app-form>2</app-form>
draft 2 destroyed
```

Сервис компонента уничтожается вместе с компонентом.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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

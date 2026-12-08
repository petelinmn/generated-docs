---
title: "05 · Внедрение зависимостей: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Внедрение зависимостей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Опции inject

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { render, html } from './harness';

const NAME = new InjectionToken<string>('name');
const MISSING = new InjectionToken<string>('missing');

@Component({
  selector: 'app-child',
  providers: [{ provide: NAME, useValue: 'child' }],
  template: `{{ own }} / {{ self }} / {{ parent }} / {{ missing }}`,
})
class Child {
  protected readonly own = inject(NAME);
  protected readonly self = inject(NAME, { self: true });
  protected readonly parent = inject(NAME, { skipSelf: true });
  protected readonly missing = String(inject(MISSING, { optional: true }));
}

@Component({
  selector: 'app-root',
  imports: [Child],
  providers: [{ provide: NAME, useValue: 'parent' }],
  template: `<app-child />`,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-child>child / child / parent / null</app-child>
```

## viewProviders

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { render, html } from './harness';

const WHO = new InjectionToken<string>('who', { factory: () => 'root' });

@Component({ selector: 'app-probe', template: `{{ who }}` })
class Probe {
  protected readonly who = inject(WHO);
}

@Component({
  selector: 'app-box',
  imports: [Probe],
  viewProviders: [{ provide: WHO, useValue: 'box' }],
  template: `view: <app-probe /> content: <ng-content />`,
})
class Box {}

@Component({ selector: 'app-root', imports: [Box, Probe], template: `<app-box><app-probe /></app-box>` })
class App {}

console.log(html(await render(App)));
```

```text
<app-box>view: <app-probe>box</app-probe> content: <app-probe>root</app-probe></app-box>
```

`viewProviders` видны только собственному шаблону компонента, но не спроецированному содержимому.

## Свои функции с inject

```ts
import { assertInInjectionContext, Component, DestroyRef, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

// A reusable function that depends on the context of its caller.
function injectTicker() {
  assertInInjectionContext(injectTicker);
  const ticks = signal(0);
  inject(DestroyRef).onDestroy(() => console.log('ticker stopped'));
  return ticks;
}

@Component({ selector: 'app-clock', template: `` })
class Clock {
  readonly ticks = injectTicker();
}

const fixture = TestBed.createComponent(Clock);
console.log(fixture.componentInstance.ticks());
fixture.destroy();
```

```text
0
ticker stopped
```

## Циклические зависимости

```ts
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class A {
  readonly b: unknown = inject(B);
}

@Service()
class B {
  readonly a: unknown = inject(A);
}

try {
  TestBed.inject(A);
} catch (e) {
  console.log((e as Error).message.split('.')[0]);
}
```

```text
NG0200: Circular dependency detected for `A`
```

## Справочник

| Запись | Смысл |
|---|---|
| `@Service()` | синглтон приложения, tree-shakable |
| `@Service({ autoProvided: false })` | перечислить в `providers` вручную |
| `@Service({ factory })` | значение создаёт фабрика |
| `Class` в `providers` | то же, что `{ provide: Class, useClass: Class }` |
| `useClass`, `useValue`, `useFactory`, `useExisting` | как получить значение |
| `multi: true` | накопить в массив |
| `{ optional, self, skipSelf, host }` | как искать |
| `runInInjectionContext(injector, fn)` | выполнить в контексте |

Порядок поиска: инжекторы элементов от запрашивающего вверх, затем инжекторы окружения — маршрута, приложения, платформы; если нигде нет, ошибка или `null` при `optional`. У маршрута могут быть свои `providers` — см. [маршрутизацию](../../overview.ru.md) в дорожной карте.

> ⚠️ Проверить: 

## Подвохи

- Сервис, добавленный в `providers` компонента «на всякий случай», перестаёт быть общим.
- Интерфейс TypeScript не может быть токеном: в runtime его нет.
- Два `InjectionToken` с одинаковым описанием — разные ключи.
- `inject` после `await` или в обработчике бросает `NG0203`.
- Второй провайдер без `multi` молча заменяет первый.
- Корневой сервис живёт всё время приложения: подписки в нём сами не закончатся.
- Провайдеры в `app.config` перекрывают `providedIn: 'root'`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Сколько экземпляров у `@Service()`?</summary>

Один на приложение.

→ [основы](basics.ru.md#сервис)

</details>

<details><summary>2. Можно ли внедрять через конструктор в `@Service`?</summary>

Нет.

→ [основы](basics.ru.md#service-и-injectable)

</details>

<details><summary>3. Где вызывать `inject`?</summary>

В контексте внедрения.

→ [основы](basics.ru.md#где-можно-вызывать-inject)

</details>

<details><summary>4. Как подменить сервис в тесте?</summary>

Провайдером в `TestBed`.

→ [основы](basics.ru.md#подмена-в-тестах)

</details>

<details><summary>5. Чем `useExisting` отличается от `useClass`?</summary>

Даёт тот же экземпляр.

→ [продвинутая](advanced.ru.md#useclass-против-useexisting)

</details>

<details><summary>6. Что вернёт токен с `multi`?</summary>

Массив.

→ [продвинутая](advanced.ru.md#несколько-значений)

</details>

<details><summary>7. Какой провайдер выигрывает?</summary>

Ближайший вверх по дереву.

→ [продвинутая](advanced.ru.md#иерархия-инжекторов)

</details>

<details><summary>8. Когда уничтожается сервис компонента?</summary>

Вместе с компонентом.

→ [продвинутая](advanced.ru.md#экземпляр-на-компонент)

</details>

<details><summary>9. Что даёт `optional`?</summary>

`null` вместо ошибки.

→ [эксперт](expert.ru.md#опции-inject)

</details>

<details><summary>10. Видит ли спроецированный контент `viewProviders`?</summary>

Нет.

→ [эксперт](expert.ru.md#viewproviders)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

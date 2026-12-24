---
title: "07 · Маршрутизация: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 07 · Маршрутизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

До сих пор в примерах была одна страница. Реальное приложение состоит из нескольких, и пользователь переходит между ними по ссылкам и адресам. К концу модуля читатель умеет:

- описать маршруты и показать страницу в `<router-outlet>`;
- делать ссылки через `routerLink` и переходить из кода через `Router`;
- получать параметры пути и запроса как входы компонента и закрывать страницу охранником.

## Модель: карта и указатели

**Маршрут** (route) связывает путь адреса со страницей-компонентом. Маршрутизатор (router) читает адрес, находит первый подходящий маршрут и показывает его компонент на месте `<router-outlet>` — «окна» в корневом шаблоне. Адрес можно менять без перезагрузки страницы: ссылка `routerLink` не загружает сайт заново, а просит маршрутизатор поменять содержимое окна. **Охранник** (guard) — функция, которая решает, пустить ли пользователя на маршрут.

```mermaid
flowchart LR
  U["URL /orders/42?tab=items"] --> R["Router: first matching route"]
  R --> G{"canActivate guard"}
  G -->|"true"| C["Order component (inputs id, tab)"]
  G -->|"UrlTree"| L["redirect to /login"]
  C --> O["router-outlet"]
```

## Маршруты

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Routes } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-home', template: `Home` })
class Home {}

@Component({ selector: 'app-about', template: `About` })
class About {}

@Component({ selector: 'app-missing', template: `Page not found` })
class Missing {}

const routes: Routes = [
  { path: '', component: Home },
  { path: 'about', component: About },
  { path: '**', component: Missing }, // always last
];

TestBed.configureTestingModule({ providers: [provideRouter(routes)] });
const harness = await RouterTestingHarness.create();

for (const url of ['/', '/about', '/nope']) {
  await harness.navigateByUrl(url);
  console.log(url, '->', harness.routeNativeElement!.textContent);
}
```

```text
/ -> Home
/about -> About
/nope -> Page not found
```

В приложении маршруты передают в `provideRouter(routes)` в `app.config.ts`, а `<router-outlet />` ставят в корневой шаблон. `RouterTestingHarness` из примеров делает то же в тесте.

## Ссылки

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { render, html } from './harness';

@Component({ selector: 'app-page', template: `page` })
class Page {}

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <a routerLink="/orders" routerLinkActive="on">Orders</a>
    <a [routerLink]="['/orders', 7]" routerLinkActive="on">Order 7</a>
    <router-outlet />
  `,
})
class App {}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'orders', component: Page }, { path: 'orders/:id', component: Page }])],
});
const fixture = await render(App);
await TestBed.inject(Router).navigateByUrl('/orders/7');
await fixture.whenStable();
console.log(html(fixture).replace(/<\/a>/g, '</a>\n').replace(/ routerlinkactive="on"| routerlink="[^"]*"/g, ''));
```

```text
<a href="/orders" class="on">Orders</a>
<a href="/orders/7" class="on">Order 7</a>
<router-outlet></router-outlet><app-page>page</app-page>
```

`routerLink` переходит без перезагрузки страницы. `routerLinkActive` по умолчанию подсвечивает и ссылки-предки: для точного совпадения задайте `[routerLinkActiveOptions]="{ exact: true }"`.

## Параметры во входах

```ts
import { Component, computed, input } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-user', template: `{{ label() }}` })
class User {
  readonly id = input.required<string>(); // path parameter
  readonly tab = input<string>(); // query parameter
  protected readonly label = computed(() => `user ${this.id()}, tab ${this.tab() ?? 'main'}`);

  constructor() {
    console.log('User created');
  }
}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'users/:id', component: User }], withComponentInputBinding())],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/users/1', '/users/2?tab=orders']) {
  await harness.navigateByUrl(url);
  console.log(harness.routeNativeElement!.textContent);
}
```

```text
User created
user 1, tab main
user 2, tab orders
```

`withComponentInputBinding()` связывает параметры пути, query-параметры и данные маршрута со входами. Компонент не создаётся заново при смене параметра.

## Порядок маршрутов

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ selector: 'app-details', template: `details of a product` })
class Details {}

@Component({ selector: 'app-create', template: `new product form` })
class Create {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'products/:id', component: Details },
      { path: 'products/new', component: Create }, // never reached
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
await harness.navigateByUrl('/products/new');
console.log(harness.routeNativeElement!.textContent);
```

```text
details of a product
```

Статический путь ставьте раньше параметрического.

## Программный переход

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class Page {}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: '**', component: Page }])],
});
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

await router.navigate(['/products', 5], { queryParams: { tab: 'specs' } });
console.log(router.url);

await router.navigate([], { queryParams: { page: 2 }, queryParamsHandling: 'merge' });
console.log(router.url);

await router.navigateByUrl('/a/b/c');
await router.navigate(['..', 'd'], { relativeTo: router.routerState.root.firstChild });
console.log(router.url);
```

```text
/products/5?tab=specs
/products/5?tab=specs&page=2
/a/b/d
```

## Сценарий: страницы магазина и защита маршрута

В магазине три страницы: вход, список заказов и страница заказа с параметром. Список и страница заказа закрыты функцией-охранником `requireLogin`: без входа она возвращает адрес перенаправления. Параметр пути и параметр запроса приходят в компонент как входы.

```ts
import { Component, Service, computed, inject, input, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn, Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Service()
class Session {
  readonly signedIn = signal(false);
}

// A functional guard: lets the user in or returns a redirect
const requireLogin: CanActivateFn = () =>
  inject(Session).signedIn() ? true : inject(Router).createUrlTree(['/login']);

@Component({ selector: 'app-login', template: `Please sign in` })
class Login {}

@Component({ selector: 'app-orders', template: `Your orders` })
class Orders {}

@Component({ selector: 'app-order', template: `{{ label() }}` })
class Order {
  readonly id = input.required<string>();     // from the path :id
  readonly tab = input<string>();             // from the query ?tab=
  protected readonly label = computed(() => `order ${this.id()} / ${this.tab() ?? 'summary'}`);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter(
      [
        { path: 'login', component: Login },
        { path: 'orders', component: Orders, canActivate: [requireLogin] },
        { path: 'orders/:id', component: Order, canActivate: [requireLogin] },
        { path: '', redirectTo: 'orders', pathMatch: 'full' },
      ],
      withComponentInputBinding(),
    ),
  ],
});

const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);
const where = () => `${router.url} -> ${harness.routeNativeElement!.textContent}`;

await harness.navigateByUrl('/orders/42');
console.log('1.', where());                        // guard redirects

TestBed.inject(Session).signedIn.set(true);
await harness.navigateByUrl('/');
console.log('2.', where());                        // redirect "" -> orders

await harness.navigateByUrl('/orders/42?tab=items');
console.log('3.', where());

await router.navigate(['/orders', 43], { queryParams: { tab: 'items' } });
harness.detectChanges(); // the harness re-renders after navigation made from code
console.log('4.', where());

```

```text
1. /login -> Please sign in
2. /orders -> Your orders
3. /orders/42?tab=items -> order 42 / items
4. /orders/43?tab=items -> order 43 / items
```

### Разбор

- Пункт 1: переход на `/orders/42` без входа не завершился: охранник вернул `createUrlTree(['/login'])`, и маршрутизатор открыл `/login`.
- Пункт 2: после входа адрес `/` сработал как перенаправление `'' → orders`; `pathMatch: 'full'` нужен, чтобы пустой путь совпадал только со всем адресом целиком.
- Пункт 3: `:id` и `?tab=` попали во входы `id` и `tab` благодаря `withComponentInputBinding()`; компонент читает их как обычные входы ([модуль 04](../04-component-interaction/basics.ru.md)).
- Пункт 4: `router.navigate(['/orders', 43], { queryParams })` собрал адрес из частей, и параметр сменился без ручной склейки строки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| несколько страниц в одном приложении | маршруты и `router-outlet` | ручной показ компонентов через `@if` |
| страница с идентификатором | параметр пути `:id` | идентификатор в состоянии, которое теряется при обновлении |
| фильтры и вкладки, которые нужно сохранить в адресе | параметры запроса `?tab=` | локальное состояние |
| закрытая часть сайта | охранник `canActivate` | проверка в каждом компоненте |
| сайт со страницами, которые индексируют поисковики | маршруты с серверным рендерингом ([модуль 16](../16-ssr-and-hydration/basics.ru.md)) | только клиентский рендеринг |

Сравнение с аналогами: Маршрутизатор Angular встроен во фреймворк и проверяется компилятором; в [React](../../../react/overview.ru.md) маршрутизатор — отдельная библиотека на выбор. В многостраничном сайте на сервере (классические серверные страницы) каждый переход загружает документ заново, а в одностраничном приложении (single-page application, SPA) браузер получает одну страницу, а маршрутизатор подменяет её содержимое.

## Попробуйте сами

1. Что произойдёт, если поменять местами `products/:id` и `products/new`?
2. Зачем `pathMatch: 'full'` у перенаправления с пустого пути?
3. Как узнать параметр `tab`, если не подключён `withComponentInputBinding()`?

<details>
<summary>Ответы</summary>

1. Адрес `products/new` совпадёт с первым маршрутом, и `:id` станет `new` (см. «Порядок маршрутов»). Статические пути ставят раньше параметризованных.
2. Пустой путь является префиксом любого адреса; без `'full'` перенаправление применялось бы ко всем адресам, не совпавшим с другими маршрутами.
3. Через `ActivatedRoute`: `inject(ActivatedRoute).snapshot.queryParamMap.get('tab')` или поток `queryParamMap`.

</details>

## Итоги

- Маршрут — путь и компонент; список передают в `provideRouter`, а страница показывается в `<router-outlet>`.
- Первый совпавший маршрут побеждает: специфичные пути идут выше параметризованных, `**` — последним.
- `routerLink` и `routerLinkActive` строят ссылки без перезагрузки; из кода переходят через `router.navigate`.
- `withComponentInputBinding()` отдаёт параметры пути, запроса и данные маршрута во входы компонента.
- Охранник `canActivate` возвращает `true` или `UrlTree` для перенаправления.

**Дальше:** страницам нужны данные с сервера. Как запрашивать их через `HttpClient`, добавлять заголовки и тестировать запросы — в [модуле 08](../08-http/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [RxJS: операторы высшего порядка](../../../rxjs/modules/06-higher-order-mapping/overview.ru.md)

## Источники

- [Define routes](https://angular.dev/guide/routing/define-routes)
- [Read route state](https://angular.dev/guide/routing/read-route-state)
- [Route guards](https://angular.dev/guide/routing/route-guards)
- [Data resolvers](https://angular.dev/guide/routing/data-resolvers)
- [Loading strategies](https://angular.dev/guide/routing/loading-strategies)
- [Redirecting](https://angular.dev/guide/routing/redirecting-routes)

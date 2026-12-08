---
title: "07 · Маршрутизация: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Маршрутизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Ленивая загрузка

`reports.ts`:

```ts
import { Component } from '@angular/core';

console.log('reports chunk loaded');

@Component({ selector: 'app-reports', template: `Reports` })
export class Reports {}
```

`admin.routes.ts`:

```ts
import { Component } from '@angular/core';
import { Routes } from '@angular/router';

console.log('admin chunk loaded');

@Component({ selector: 'app-users', template: `Users` })
class Users {}

const routes: Routes = [{ path: 'users', component: Users }];
export default routes;
```

```ts
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

console.log('app started');

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'reports', loadComponent: () => import('./reports').then((m) => m.Reports) },
      { path: 'admin', loadChildren: () => import('./admin.routes') }, // default export
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

await harness.navigateByUrl('/reports');
console.log(harness.routeNativeElement!.textContent);
await harness.navigateByUrl('/admin/users');
console.log(TestBed.inject(Router).url, harness.routeNativeElement!.textContent);
```

```text
app started
reports chunk loaded
Reports
admin chunk loaded
/admin/users Users
```

Модули загрузились только при переходе. В сборке они становятся отдельными файлами.

## Провайдеры маршрута

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

const SECTION = new InjectionToken<string>('section', { factory: () => 'public' });

@Component({ template: `{{ section }}` })
class Page {
  protected readonly section = inject(SECTION);
}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'shop', component: Page },
      { path: 'admin', providers: [{ provide: SECTION, useValue: 'admin' }], children: [{ path: '', component: Page }] },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/shop', '/admin']) {
  await harness.navigateByUrl(url);
  console.log(url, harness.routeNativeElement!.textContent);
}
```

```text
/shop public
/admin admin
```

## Параметры и повторное использование

```ts
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { map } from 'rxjs';

@Component({ selector: 'app-user', template: `snapshot {{ first }}, live {{ id() }}` })
class User {
  private readonly route = inject(ActivatedRoute);
  protected readonly first = this.route.snapshot.paramMap.get('id');
  protected readonly id = toSignal(this.route.paramMap.pipe(map((p) => p.get('id'))));
}

TestBed.configureTestingModule({ providers: [provideRouter([{ path: 'users/:id', component: User }])] });
const harness = await RouterTestingHarness.create();

await harness.navigateByUrl('/users/1');
console.log(harness.routeNativeElement!.textContent);
await harness.navigateByUrl('/users/2'); // the component is reused
console.log(harness.routeNativeElement!.textContent);
```

```text
snapshot 1, live 1
snapshot 1, live 2
```

`snapshot` — слепок на момент создания. Читайте поток `paramMap` или входы.

## Заголовок страницы

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, ResolveFn } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class Page {}

const orderTitle: ResolveFn<string> = (route) => `Order ${route.paramMap.get('id')}`;

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'cart', title: 'Your cart', component: Page },
      { path: 'orders/:id', title: orderTitle, component: Page },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();

for (const url of ['/cart', '/orders/12']) {
  await harness.navigateByUrl(url);
  console.log(document.title);
}
```

```text
Your cart
Order 12
```

Общее правило оформления задают, унаследовав `TitleStrategy`.

## Справочник

| Свойство маршрута | Назначение |
|---|---|
| `path`, `component`, `children` | основа |
| `redirectTo`, `pathMatch` | перенаправление |
| `loadComponent`, `loadChildren` | ленивая загрузка |
| `canActivate`, `canActivateChild` | можно ли войти |
| `canDeactivate` | можно ли уйти |
| `canMatch` | подходит ли маршрут |
| `resolve` | данные до показа |
| `data`, `title`, `providers` | статика, заголовок, зависимости |

| Возврат guard | Результат |
|---|---|
| `true` | переход продолжается |
| `false` | отмена |
| `UrlTree`, `RedirectCommand` | перенаправление |
| `Promise`, `Observable` | берётся первое значение |

Guards в одном массиве запускаются одновременно, а результат определяет первый по порядку не-`true`. `Observable`, завершившийся без значения, проваливает переход. Предзагрузку ленивых разделов включают `withPreloading(PreloadAllModules)`; общую обработку ошибок — `withNavigationErrorHandler`.

> ⚠️ Проверить: 

## Подвохи

- `products/:id` перед `products/new` перехватывает `new`.
- Параметры всегда строки.
- `snapshot` не обновляется при переходе между записями одного маршрута.
- Guard на клиенте не защищает данные: API проверяет права сам.
- Статический импорт компонента, который грузится лениво, возвращает его в основной бандл.
- Приложение с маршрутами на сервере должно отдавать `index.html` на любой путь приложения.
- Долгий resolver выглядит как «клик не работает»: покажите индикатор.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какой маршрут побеждает?</summary>

Первый подходящий.

→ [основы](basics.ru.md#маршруты)

</details>

<details><summary>2. Что нужно для параметров во входах?</summary>

`withComponentInputBinding()`.

→ [основы](basics.ru.md#параметры-во-входах)

</details>

<details><summary>3. Куда ставить `**`?</summary>

Последним.

→ [основы](basics.ru.md#порядок-маршрутов)

</details>

<details><summary>4. Чем отличается `navigateByUrl`?</summary>

Принимает строку целиком.

→ [основы](basics.ru.md#программный-переход)

</details>

<details><summary>5. Зачем `pathMatch: 'full'`?</summary>

Чтобы пустой путь не совпадал со всем.

→ [продвинутая](advanced.ru.md#перенаправления)

</details>

<details><summary>6. Как перенаправить из guard?</summary>

Вернуть `UrlTree`.

→ [продвинутая](advanced.ru.md#guard-входа)

</details>

<details><summary>7. Что будет при `false` из `canMatch`?</summary>

Проверится следующий маршрут.

→ [продвинутая](advanced.ru.md#canmatch)

</details>

<details><summary>8. Блокирует ли resolver переход?</summary>

Да.

→ [продвинутая](advanced.ru.md#resolver)

</details>

<details><summary>9. Когда загружается ленивый компонент?</summary>

При первом переходе.

→ [эксперт](expert.ru.md#ленивая-загрузка)

</details>

<details><summary>10. Почему `snapshot` устарел?</summary>

Компонент переиспользован.

→ [эксперт](expert.ru.md#параметры-и-повторное-использование)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

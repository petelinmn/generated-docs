---
title: "Упражнения: 07 · Маршрутизация"
lang: ru
track: angular
kind: module
doc: exercises
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 07 · Маршрутизация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском через `RouterTestingHarness`.

## 1. Страница товара

**Задача:** параметр `id` как число; покажите `id + 1`.

**Ожидаемый результат:** `8`.

<details><summary>Подсказка</summary>

`numberAttribute`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, input, numberAttribute } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `{{ id() + 1 }}` })
class Product {
  readonly id = input.required<number, string>({ transform: numberAttribute });
}

TestBed.configureTestingModule({
  providers: [provideRouter([{ path: 'products/:id', component: Product }], withComponentInputBinding())],
});
const harness = await RouterTestingHarness.create();
await harness.navigateByUrl('/products/7');
console.log(harness.routeNativeElement!.textContent);
```

```text
8
```

</details>

## 2. Guard по роли

**Задача:** фабрика `hasRole(role)`; пользователя без роли отправляйте на `/denied`.

**Ожидаемый результат:** `/denied`.

<details><summary>Подсказка</summary>

Функция, возвращающая `CanActivateFn`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn, provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

const ROLES = new InjectionToken<string[]>('roles', { factory: () => ['reader'] });

const hasRole =
  (role: string): CanActivateFn =>
  () =>
    inject(ROLES).includes(role) || inject(Router).parseUrl('/denied');

@Component({ template: `` })
class Page {}

TestBed.configureTestingModule({
  providers: [
    provideRouter([
      { path: 'admin', component: Page, canActivate: [hasRole('admin')] },
      { path: 'denied', component: Page },
    ]),
  ],
});
const harness = await RouterTestingHarness.create();
await harness.navigateByUrl('/admin');
console.log(TestBed.inject(Router).url);
```

```text
/denied
```

</details>

## 3. Фильтр в адресе

**Задача:** поменяйте query-параметр `q`, сохранив остальные.

**Ожидаемый результат:** `/list?sort=name&q=tea`.

<details><summary>Подсказка</summary>

`queryParamsHandling: 'merge'`.

</details>

<details><summary>Решение</summary>

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({ template: `` })
class List {}

TestBed.configureTestingModule({ providers: [provideRouter([{ path: 'list', component: List }])] });
const harness = await RouterTestingHarness.create();
const router = TestBed.inject(Router);

await harness.navigateByUrl('/list?sort=name');
await router.navigate([], { queryParams: { q: 'tea' }, queryParamsHandling: 'merge' });
console.log(router.url);
```

```text
/list?sort=name&q=tea
```

</details>

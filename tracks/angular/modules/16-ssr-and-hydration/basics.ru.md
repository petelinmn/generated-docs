---
title: "16 · SSR и гидратация: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR и гидратация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что делает сервер и как выбрать режим.

## Подключение

Новый проект: `ng new --ssr`. Существующий: `ng add @angular/ssr`. Появляются `server.ts`, `main.server.ts`, `app.config.server.ts` и `app.routes.server.ts`.

## Что возвращает сервер

```ts
import { Component, signal } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-root', template: `<h1>{{ title() }}</h1><button (click)="go()">go</button>` })
class App {
  readonly title = signal('Hello');
  go() {}
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
console.log(page.replaceAll('><', '>\n<'));
```

```text
Angular is running in development mode.
<html>
<head>
</head>
<body>
<!--nghm-->
<app-root ng-version="22.3.2" ngh="0" ng-server-context="other">
<h1>Hello</h1>
<button jsaction="click:;">go</button>
</app-root>
<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>
</body>
</html>
```

Атрибуты `ngh`, `jsaction` и блок `ng-state` нужны клиенту для гидратации.

## Режимы по маршрутам

```ts
import { RenderMode, ServerRoute } from '@angular/ssr';

export const serverRoutes: ServerRoute[] = [
  { path: 'about', renderMode: RenderMode.Prerender },
  {
    path: 'product/:id',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => [{ id: '1' }, { id: '2' }],
  },
  { path: 'account', renderMode: RenderMode.Client },
  { path: 'live', renderMode: RenderMode.Server },
  { path: '**', renderMode: RenderMode.Server, status: 404 },
];
```

## Что получается

Страницы, использованные этими маршрутами:

```ts
import { Component, inject, input, REQUEST, RESPONSE_INIT } from '@angular/core';

@Component({ template: `<h1>About</h1>` })
export class About {}

@Component({ template: `<h1>Product {{ id() }}</h1>` })
export class Product {
  readonly id = input.required<string>();
}

@Component({ template: `<h1>Account</h1>` })
export class Account {}

@Component({ template: `<h1>Hello, {{ agent }}</h1>` })
export class Live {
  // Both tokens are null in the browser and during prerendering.
  protected readonly agent = inject(REQUEST)?.headers.get('user-agent') ?? 'browser';
  constructor() {
    const response = inject(RESPONSE_INIT);
    if (response) response.headers = { ...response.headers, 'x-rendered': 'live' };
  }
}

@Component({ template: `<h1>Not found</h1>` })
export class NotFound {}
```

Вывод `ng build` о пререндере и список HTML-файлов:

```text
Prerendered 3 static routes.

about/index.html
index.csr.html
product/1/index.html
product/2/index.html
```

Запросы к собранному серверу (`node dist/ssr-app/server/server.mjs`, переменная `NG_ALLOWED_HOSTS=localhost`):

```text
/about       200  About
/product/2   200  Product 2
/product/3   200  Product 3
/account     200  (no h1 in HTML)
/live        200  Hello, demo-client  x-rendered: live
/nope        404  Not found
```

`/product/3` не пререндерен, но отрисован на лету. У клиентского маршрута в HTML нет содержимого.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Серверный рендеринг в React](../../../react/modules/14-server-rendering/overview.ru.md)

## Источники

- [Server-side rendering](https://angular.dev/guide/ssr)
- [Hydration](https://angular.dev/guide/hydration)
- [Incremental hydration](https://angular.dev/guide/incremental-hydration)
- [Preventing SSRF](https://angular.dev/best-practices/security#preventing-server-side-request-forgery-ssrf)

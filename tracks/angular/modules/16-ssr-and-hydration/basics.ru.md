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
updated: 2026-12-24
---

# 16 · SSR и гидратация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 15](../15-performance/basics.ru.md) шла речь о том, как быстрее загрузить код. Но пока браузер скачивает и запускает JavaScript, страница пуста. Серверный рендеринг (server-side rendering, SSR) решает эту проблему. К концу модуля читатель умеет:

- объяснить, что возвращает сервер и зачем нужна гидратация;
- выбрать режим рендеринга для маршрута: клиент, сервер или предварительная генерация;
- отделять код, работающий только в браузере.

## Модель: готовое блюдо или набор для готовки

Обычное приложение Angular — набор для готовки: браузер получает пустую страницу и код, который строит её сам; пока код не загружен, видна пустота. **Серверный рендеринг** — готовое блюдо: сервер выполняет приложение и отдаёт готовый HTML, и пользователь сразу видит страницу (это важно и для поисковых роботов). **Гидратация** (hydration) — «оживление»: когда JavaScript загрузился, приложение не строит страницу заново, а берёт готовую разметку и подключает к ней обработчики. **Предварительная генерация** (prerender) — блюдо, приготовленное заранее при сборке: для страниц, которые не меняются.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Server (SSR)
  B->>S: GET /orders/1042
  S-->>B: ready HTML + ng-state
  Note over B: page is visible
  B->>B: loads JavaScript
  B->>B: hydration: attaches handlers
```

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

## Сценарий: страница заказа на сервере

`renderApplication` запускает приложение на сервере и возвращает строку HTML: так ответ видят браузер и поисковый робот до загрузки JavaScript. Компонент заказа проверяет платформу и откладывает работу с браузером в `afterNextRender`.

```ts
import '@angular/compiler'; // outside the CLI build the libraries need the JIT compiler
import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, afterNextRender, inject } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({
  selector: 'app-root',
  template: `<h1>Order #{{ id }}</h1><p>rendered {{ where }}</p><button (click)="pay()">Pay</button>`,
})
class App {
  protected readonly id = 1042;
  protected readonly where = isPlatformBrowser(inject(PLATFORM_ID)) ? 'in the browser' : 'on the server';

  constructor() {
    // Code that touches the browser (window, localStorage, measuring) belongs here
    afterNextRender(() => console.log('afterNextRender ran'));
  }

  protected pay(): void {}
}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

// The server renders the page into a string of HTML
const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/orders/1042' });
console.log(page.replaceAll('><', '>\n<'));

```

```text
Angular is running in development mode.
<html>
<head>
</head>
<body>
<!--nghm-->
<app-root ng-version="22.3.4" ngh="0" ng-server-context="other">
<h1>Order #1042</h1>
<p>rendered on the server</p>
<button jsaction="click:;">Pay</button>
</app-root>
<script id="ng-state" type="application/json">{"__nghData__":[{}]}</script>
</body>
</html>
```

### Разбор

- В HTML уже есть `<h1>Order #1042</h1>` и кнопка: пользователь видит содержимое сразу, не дожидаясь JavaScript.
- Строка `rendered on the server` показывает, что компонент выполнялся на сервере: `isPlatformBrowser` вернул `false`.
- Сообщение `afterNextRender ran` не появилось: этот код не выполняется на сервере, поэтому именно там размещают всё, что обращается к `window`, `document`, размерам элементов.
- Служебные метки `ngh`, `jsaction` и блок `ng-state` — данные для гидратации: когда браузер загрузит приложение, оно переиспользует готовую разметку и подключит обработчики, не пересоздавая её.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| публичные страницы, которые должен найти поисковик (каталог, статьи) | SSR или prerender | только клиентский рендеринг |
| страницы, которые не меняются (о компании, документация) | `RenderMode.Prerender` | рендеринг на каждый запрос |
| страницы с данными пользователя или запроса | `RenderMode.Server` | prerender: содержимое устареет |
| закрытая часть за входом, не нужная поисковикам | `RenderMode.Client` | SSR: нагрузка без выгоды |
| внутренний инструмент, SEO не нужно | клиентский рендеринг | SSR: усложнит развёртывание |

Сравнение с аналогами: В [React](../../../react/modules/14-server-rendering/basics.ru.md) серверный рендеринг строится по той же схеме: отрисовать на сервере и гидратировать на клиенте. В Angular режим выбирают для каждого маршрута отдельно (`app.routes.server.ts`). Цена SSR — серверное окружение и необходимость писать код, безопасный на сервере: без `window` и `document` вне `afterNextRender`.

## Попробуйте сами

1. Что покажет сценарий, если в конструкторе обратиться к `window.innerWidth` без проверки платформы?
2. Зачем предварительная генерация нужна для страницы `about`, но не для `/live`?
3. Что делает гидратация, если разметка с сервера и клиента не совпала?

<details>
<summary>Ответы</summary>

1. На сервере `window` не определён, и рендеринг упадёт с ошибкой. Такой код переносят в `afterNextRender` или проверяют `isPlatformBrowser`.
2. `about` не зависит от запроса: её готовят один раз при сборке, и она отдаётся как файл. `/live` зависит от заголовков запроса и рендерится на каждый запрос (режим `Server`).
3. Разметка должна совпадать: при расхождении гидратация не может сопоставить узлы, и Angular сообщает об ошибке (подробнее — в [документации](https://angular.dev/guide/hydration)). Поэтому на сервере и в браузере выводят одно и то же, а различия откладывают в `afterNextRender`.

</details>

## Итоги

- SSR отдаёт готовый HTML: страница видна до загрузки JavaScript и доступна поисковикам.
- Гидратация подключает обработчики к готовой разметке и не пересоздаёт её.
- Режим выбирают для каждого маршрута: `Client`, `Server` или `Prerender`.
- Код, который обращается к `window`, `document`, размерам, выполняют в `afterNextRender` или за проверкой платформы.
- На сервере и в браузере страница должна строиться одинаково, иначе гидратация сообщит о расхождении.

**Дальше:** страница показана, а динамические части и расширенное внедрение зависимостей — в [модуле 17](../17-dynamic-components-and-advanced-di/basics.ru.md); защита от внедрения кода — в [модуле 18](../18-security/basics.ru.md).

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

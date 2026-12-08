---
title: "16 · SSR и гидратация"
lang: ru
track: angular
kind: module
doc: overview
slug: 16-ssr-and-hydration
part: 3
levels: [1, 2, 3, 4]
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR и гидратация

🌐 **Русский** · [English](overview.en.md)

> При серверном рендеринге (SSR) пользователь сразу получает готовый HTML, а гидратация подключает к нему клиентское приложение, не перерисовывая страницу. Цена — код должен работать и там, где нет браузера.

## Коротко

Серверные примеры выполнены функцией `renderApplication` в Node.js, клиентские — в jsdom. Сборка и запросы сделаны на проекте из `ng new --ssr` (Angular 22.3) с сервером на loopback.

## Ключевые идеи

- Режим выбирается для каждого маршрута: сервер, пререндер или клиент.
- Гидратация переиспользует DOM.
- Браузерные API — только после отрисовки в браузере.
- Ответы HTTP с сервера передаются клиенту.
- Серверный и клиентский HTML должны совпадать.

## Минимальный пример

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

## Когда использовать и когда нет

| Страница | Режим |
|---|---|
| не меняется между пользователями (о компании, статьи) | `Prerender` |
| зависит от запроса, важна для поиска | `Server` |
| личный кабинет за входом | `Client` |
| внутреннее приложение без требований к поиску | SSR можно не включать |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем и режимы рендеринга |
| [2. Продвинутая теория](advanced.ru.md) | гидратация, кеш HTTP, серверные подвохи |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 16-ssr-and-hydration level 5` |
| 6. Тесты | пока не создан — `/learn angular 16-ssr-and-hydration level 6` |

## Связанные материалы

- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Серверный рендеринг в React](../../../react/modules/14-server-rendering/overview.ru.md)
- [Angular: безопасность](../18-security/overview.ru.md)

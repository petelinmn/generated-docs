---
title: "15 · Производительность: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Меньше кода при первой загрузке.

## Всё в одном бандле

```ts
import { Routes } from '@angular/router';
import { Home } from './home';
import { Report } from './report';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'report', component: Report },
];
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
main-FUK6CBJS.js    | main          | 241.57 kB |                60.79 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 241.57 kB |                60.79 kB
```

## Ленивый маршрут

```ts
import { Routes } from '@angular/router';
import { Home } from './home';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'report', loadComponent: () => import('./report').then((m) => m.Report) },
];
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-2X4FM6DO.js   | -             | 110.40 kB |                33.22 kB
main-MRNZSVQO.js    | main          |  90.08 kB |                22.80 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 200.47 kB |                56.03 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-2QK3E2BY.js   | report        |  42.37 kB |                 6.39 kB
```

Страница отчёта попала в отдельный чанк `report` и загрузится при переходе на неё.

## Блок defer

```ts
import { Component } from '@angular/core';
import { Report } from './report';

@Component({
  selector: 'app-root',
  imports: [Report],
  template: `@defer (on interaction) { <app-report /> } @placeholder { <button>show</button> }`,
})
export class App {}
```

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-74I2A3AG.js   | -             | 120.52 kB |                36.10 kB
main-FYTWAL27.js    | main          |  90.00 kB |                22.85 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 210.52 kB |                58.96 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-DR6A4WMU.js   | report        |  42.37 kB |                 6.38 kB
```

Здесь тот же отчёт отделён без маршрута: код загрузится после клика по заглушке.

## Бюджеты

Проект CLI задаёт в `angular.json` бюджет `initial`: предупреждение с 500 кБ, ошибка с 1 МБ. С намеренно заниженными значениями 150 и 220 кБ сборка падает:

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
main-FUK6CBJS.js    | main          | 241.57 kB |                60.79 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 241.57 kB |                60.79 kB
▲ [WARNING] bundle initial exceeded maximum budget. Budget 150.00 kB was not met by 91.57 kB with a total of 241.57 kB.
X [ERROR] bundle initial exceeded maximum budget. Budget 220.00 kB was not met by 21.57 kB with a total of 241.57 kB.
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)
- [Производительность и память в JavaScript](../../../javascript/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [Deferred loading](https://angular.dev/guide/templates/defer)
- [Image optimization](https://angular.dev/guide/image-optimization)
- [Chrome DevTools profiling](https://angular.dev/best-practices/profiling-with-chrome-devtools)
- [Preloading strategies](https://angular.dev/api/router/PreloadAllModules)
- [Build budgets](https://angular.dev/reference/configs/workspace-config)

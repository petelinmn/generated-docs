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
updated: 2026-12-24
---

# 15 · Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

[Модуль 07](../07-routing/basics.ru.md) разделил приложение на страницы, а [модуль 12](../12-change-detection/basics.ru.md) объяснил, когда обновляется шаблон. Теперь вопрос скорости: как сделать так, чтобы страница открывалась быстро. К концу модуля читатель умеет:

- загружать код страниц и тяжёлых блоков по требованию (`loadComponent`, `@defer`);
- задавать бюджет размера сборки и читать отчёт `ng build`;
- выбирать правильный `track` в `@for`.

## Модель: чемодан и ручная кладь

Пользователь открывает сайт, и браузер скачивает JavaScript-код приложения. Чем больше код в первой загрузке (**начальный пакет**, initial bundle), тем дольше ждать. **Ленивая загрузка** (lazy loading) делит код на части (chunk): то, что нужно всем, едет в «ручной клади», остальное подгружается позже — при переходе на страницу или когда блок появится на экране. Второй источник замедления — лишняя работа в браузере: перерисовка и пересоздание узлов, которые можно было сохранить.

```mermaid
flowchart LR
  B["ng build"] --> M["main chunk: the first load"]
  B --> L["lazy chunk: report page"]
  B --> D["deferred chunk: @defer block"]
  U["user"] -->|"opens /"| M
  U -->|"opens /report"| L
  U -->|"scrolls / clicks"| D
```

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

## Сценарий: отчёт на панели и список заказов

Тяжёлый отчёт на панели откладывается блоком `@defer`: до срока показывается заместитель `@placeholder`. Во втором примере из списка убирается первая строка, и сравниваются два способа `track`: по `id` и по индексу — для каждого проверяется, переиспользован ли DOM-узел строки «Jam».

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A heavy part of the page: with @defer its code can be loaded later
@Component({ selector: 'app-sales-report', template: `<section>Sales report: 1 204 orders</section>` })
class SalesReport {}

@Component({
  selector: 'app-dashboard',
  imports: [SalesReport],
  template: `
    @defer (on timer(30ms)) {
      <app-sales-report />
    } @placeholder {
      <p>report is not loaded</p>
    }
  `,
})
class Dashboard {}

// Rendering a list: what happens to DOM nodes when the first row is removed
@Component({
  selector: 'app-rows',
  template: `
    <ul id="by-id">@for (r of rows(); track r.id) { <li>{{ r.title }}</li> }</ul>
    <ul id="by-index">@for (r of rows(); track $index) { <li>{{ r.title }}</li> }</ul>
  `,
})
class Rows {
  readonly rows = signal([{ id: 1, title: 'Tea' }, { id: 2, title: 'Jam' }, { id: 3, title: 'Honey' }]);
}

const d = await render(Dashboard);
console.log('at start:   ', html(d));
await sleep(80);
await d.whenStable();
console.log('after 80 ms:', html(d));

const fixture = await render(Rows);
const root = fixture.nativeElement as HTMLElement;
const nodes = (id: string) => Array.from(root.querySelectorAll(`#${id} li`));
const before = { byId: nodes('by-id'), byIndex: nodes('by-index') };

fixture.componentInstance.rows.update((rows) => rows.slice(1));       // remove "Tea"
await fixture.whenStable();
const after = { byId: nodes('by-id'), byIndex: nodes('by-index') };

console.log('track id:    "Jam" node reused =', after.byId[0] === before.byId[1], '| nodes left =', after.byId.length);
console.log('track $index: "Jam" node reused =', after.byIndex[0] === before.byIndex[1], '| first node now says', after.byIndex[0].textContent);

```

```text
at start:    <p>report is not loaded</p>
after 80 ms: <app-sales-report><section>Sales report: 1 204 orders</section></app-sales-report>
track id:    "Jam" node reused = true | nodes left = 2
track $index: "Jam" node reused = false | first node now says Jam
```

### Разбор

- В начале показан заместитель `report is not loaded`, а через 80 мс (условие `on timer(30ms)` выполнено) — сам отчёт. Код отчёта загружается только при срабатывании условия; размер первой загрузки в настоящем проекте проверяется сборкой (см. разделы «Ленивый маршрут» и «Блок defer»).
- `track r.id`: после удаления «Tea» узел «Jam» остался тем же объектом, лишний узел удалён. Это дешёвое обновление: Angular удалил один узел.
- `track $index`: узел «Jam» не переиспользован; первый узел теперь показывает «Jam», то есть Angular переписал текст в существующих узлах и удалил последний. Результат на экране одинаков, но при строках с состоянием или тяжёлыми вложенными компонентами такой список теряет состояние строк.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| страница, нужная не всем (отчёт, админка) | ленивый маршрут `loadComponent` | загрузка в начальном пакете |
| тяжёлый блок на странице (график, редактор) | `@defer` с условием | ленивый маршрут: он делит по страницам |
| список, строки которого добавляются, удаляются, переставляются | `@for` с `track` по идентификатору | `track $index` |
| контроль за ростом сборки | бюджеты в `angular.json` | оценка на глаз |
| медленная работа на странице | профилировщик браузера | оптимизация вслепую |

Сравнение с аналогами: Ленивые маршруты Angular соответствуют `React.lazy` и `Suspense` в [React](../../../react/modules/11-performance/basics.ru.md); `@defer` добавляет условия загрузки (`on viewport`, `on timer`, `when`). Общие приёмы измерения — в [производительности JavaScript](../../../javascript/modules/19-performance-and-memory/basics.ru.md). Для сайтов, где важна скорость первой отрисовки и индексация, добавляют серверный рендеринг ([модуль 16](../16-ssr-and-hydration/basics.ru.md)).

## Попробуйте сами

1. Что выведет сценарий, если заменить `on timer(30ms)` на `on timer(500ms)` и проверить через 80 мс?
2. Когда `track $index` допустим?
3. Какой отчёт сборки показывает, что страница стала ленивой?

<details>
<summary>Ответы</summary>

1. Всё ещё `report is not loaded`: условие не наступило, блок остаётся заместителем.
2. Когда строки без состояния и не переставляются, например список только добавляется в конец; при вставках, удалениях и сортировке нужен `track` по стабильному идентификатору.
3. В разделе «Lazy chunk files» появляется отдельный файл (`report`), а размер «Initial total» уменьшается (раздел «Ленивый маршрут»).

</details>

## Итоги

- Начальный пакет — то, что загружается при первом открытии; его уменьшают ленивой загрузкой.
- `loadComponent` делит код по маршрутам, `@defer` — по блокам внутри страницы.
- Размер контролируют бюджетами в `angular.json`: превышение даёт предупреждение или ошибку сборки.
- `track` по идентификатору сохраняет узлы при изменении списка; `track $index` — только для простых списков.
- Оптимизировать начинают с измерения.

**Дальше:** чтобы страница была видна ещё до загрузки JavaScript, сервер может отдать готовую разметку. Серверный рендеринг и гидратация — в [модуле 16](../16-ssr-and-hydration/basics.ru.md).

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

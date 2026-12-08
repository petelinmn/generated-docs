---
title: "15 · Производительность: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Предзагрузка маршрутов

```ts
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  PreloadAllModules, provideRouter, Router, RouterFeatures, RouterPreloader, withPreloading,
} from '@angular/router';

@Component({ template: `` })
class Page {}

async function run(label: string, ...features: RouterFeatures[]) {
  let loads = 0;
  TestBed.resetTestingModule().configureTestingModule({
    providers: [
      provideRouter(
        [
          { path: '', component: Page },
          { path: 'report', loadComponent: async () => (loads++, Page) },
        ],
        ...features,
      ),
    ],
  });
  const router = TestBed.inject(Router);
  // bootstrapApplication does this itself; a test has to.
  if (features.length) TestBed.inject(RouterPreloader).setUpPreloading();
  router.initialNavigation();
  await new Promise((resolve) => setTimeout(resolve, 50));
  console.log(label, 'loaded before visiting:', loads);
  await router.navigateByUrl('/report');
  console.log(label, 'loaded after visiting: ', loads);
}

await run('default');
await run('preload', withPreloading(PreloadAllModules));
```

```text
default loaded before visiting: 0
default loaded after visiting:  1
preload loaded before visiting: 1
preload loaded after visiting:  1
```

## NgOptimizedImage

```ts
import { NgOptimizedImage } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-images',
  imports: [NgOptimizedImage],
  template: `
    <img ngSrc="/hero.jpg" width="800" height="400" priority alt="hero" />
    <img ngSrc="/photo.jpg" width="200" height="100" alt="photo" />
  `,
})
class Images {}

console.log(html(await render(Images)).replaceAll('><', '>\n<').trim());
```

```text
<img ngsrc="/hero.jpg" width="800" height="400" priority="" alt="hero" loading="eager" fetchpriority="high" decoding="sync" ng-img="true" src="/hero.jpg">
<img ngsrc="/photo.jpg" width="200" height="100" alt="photo" loading="lazy" fetchpriority="auto" decoding="auto" ng-img="true" src="/photo.jpg">
```

Изображение с `priority` (обычно самое крупное на экране) грузится сразу и с высоким приоритетом, остальные — лениво. `width` и `height` обязательны (или `fill`): место резервируется заранее.

## Профилирование

| Инструмент | Что показывает |
|---|---|
| `ng build` | размеры чанков |
| `ng.enableProfiling()` в консоли или `enableProfiling()` из `@angular/core` | дорожку Angular в панели Performance, только в режиме разработки |
| Angular DevTools | дерево компонентов и профили проверок |
| Lighthouse | метрики загрузки |

> ⚠️ Проверить: 

## Подвохи

- Один импорт компонента вне `@defer` возвращает его в начальный бандл.
- Импорт через «бочку» (`index.ts`) может удержать код в основном чанке.
- Вложенные `@defer` с одним триггером дают каскад запросов.
- `@defer` для видимого сразу блока вызывает скачок вёрстки.
- `track $index` на переставляемом списке переносит состояние на чужие строки.
- Предзагрузка всех маршрутов тратит трафик пользователя.
- На сервере `@defer` рендерит заглушку, а не содержимое.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем маршрут делают ленивым?</summary>

`loadComponent` или `loadChildren`.

→ [основы](basics.ru.md#ленивый-маршрут)

</details>

<details><summary>2. Когда загрузится код `@defer (on interaction)`?</summary>

После взаимодействия с заглушкой.

→ [основы](basics.ru.md#блок-defer)

</details>

<details><summary>3. Что делает превышение `maximumError`?</summary>

Сборка падает.

→ [основы](basics.ru.md#бюджеты)

</details>

<details><summary>4. Триггер по умолчанию?</summary>

`on idle`.

→ [продвинутая](advanced.ru.md#триггеры)

</details>

<details><summary>5. Что `track` сохраняет?</summary>

DOM-узлы тех же элементов.

→ [продвинутая](advanced.ru.md#track-в-списках)

</details>

<details><summary>6. Когда пересчитывается `computed`?</summary>

При изменении зависимостей.

→ [продвинутая](advanced.ru.md#вычисления-в-шаблоне)

</details>

<details><summary>7. Как слушать частое событие дешевле?</summary>

Вручную и менять сигнал по порогу.

→ [продвинутая](advanced.ru.md#частые-события)

</details>

<details><summary>8. Что делает `PreloadAllModules`?</summary>

Загружает ленивые маршруты заранее.

→ [эксперт](expert.ru.md#предзагрузка-маршрутов)

</details>

<details><summary>9. Что даёт `priority`?</summary>

Немедленную загрузку с высоким приоритетом.

→ [эксперт](expert.ru.md#ngoptimizedimage)

</details>

<details><summary>10. В каком режиме работает дорожка Angular?</summary>

Только в режиме разработки.

→ [эксперт](expert.ru.md#профилирование)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

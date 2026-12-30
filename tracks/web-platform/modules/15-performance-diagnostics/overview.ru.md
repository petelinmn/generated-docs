---
title: "Диагностика производительности"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 15-performance-diagnostics
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Диагностика производительности

🌐 **Русский** · [English](overview.en.md)

## Коротко

Диагностика — поиск причины медленной работы по измерениям, а не по догадкам: что именно медленно (загрузка, отклик, прокрутка, память), кто занимает время и что его удерживает.

## Ключевые идеи

- Сначала воспроизвести и измерить.
- Network — загрузка; Performance — работа потока; Memory — память.
- Долгая задача — больше 50 мс.
- Утечка — объекты, которые не нужны, но достижимы.
- Изменение проверяют тем же замером.

## Минимальный пример

```js
performance.mark('start');
renderCatalog();
performance.measure('render', 'start');
console.log(performance.getEntriesByName('render')[0].duration);
```

## Когда это нужно

- ✅ Метрика плохая или страница «тормозит».
- ❌ Оптимизация без замера и без жалоб.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | порядок поиска, вкладки DevTools, долгие задачи, утечки памяти |
| [2. Продвинутая теория](advanced.ru.md) | Long Animation Frames, метки, снимки кучи, удерживающие цепочки |
| [3. Экспертная теория](expert.ru.md) | методика, измерения в CI, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 15-performance-diagnostics level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 15-performance-diagnostics level 6` |

## Связанные материалы

- Раньше: [14 · Core Web Vitals](../14-web-vitals/overview.ru.md)
- Дальше: [16 · Кэш и service worker](../16-caching-and-service-workers/overview.ru.md)

---
title: "15 · Производительность"
lang: ru
track: angular
kind: module
doc: overview
slug: 15-performance
part: 3
levels: [1, 2, 3, 4]
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Производительность

🌐 **Русский** · [English](overview.en.md)

> Две разные задачи: быстрее загрузить приложение (меньше кода сразу) и быстрее его обновлять (меньше работы при изменениях). Сначала измеряют, потом чинят.

## Коротко

Размеры получены командой `ng build` (Angular CLI 22.3) в проекте из `ng new`, куда добавлена страница отчёта с файлом данных. Поведение проверено в jsdom; скорость в браузере не измерялась.

## Ключевые идеи

- Ленивые маршруты и `@defer` выносят код из начального бандла.
- Бюджеты не дают ему расти незаметно.
- `track` по идентификатору сохраняет DOM.
- `computed` не пересчитывает без причины.
- Профилируйте до оптимизации.

## Минимальный пример

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-2X4FM6DO.js   | -             | 110.40 kB |                33.22 kB
main-MRNZSVQO.js    | main          |  90.08 kB |                22.80 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 200.47 kB |                56.03 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-2QK3E2BY.js   | report        |  42.37 kB |                 6.39 kB
```

## Когда использовать и когда нет

| Симптом | Что проверить |
|---|---|
| долгая первая загрузка | размер начального бандла, ленивые маршруты, изображения |
| тяжёлый блок ниже экрана | `@defer (on viewport)` |
| список мигает и теряет фокус | выражение `track` |
| тормозит ввод | вычисления в шаблоне, частые события |
| тысячи строк | виртуальная прокрутка или постраничный вывод |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | размер бандла и ленивая загрузка |
| [2. Продвинутая теория](advanced.ru.md) | рендеринг, изображения, профилирование |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 15-performance level 5` |
| 6. Тесты | пока не создан — `/learn angular 15-performance level 6` |

## Связанные материалы

- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)
- [Производительность и память в JavaScript](../../../javascript/modules/19-performance-and-memory/overview.ru.md)
- [Angular: SSR и гидратация](../16-ssr-and-hydration/overview.ru.md)
- [Angular: динамические компоненты и DI](../17-dynamic-components-and-advanced-di/overview.ru.md)

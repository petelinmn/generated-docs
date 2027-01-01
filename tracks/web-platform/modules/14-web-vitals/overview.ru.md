---
title: "Core Web Vitals"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 14-web-vitals
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals

🌐 **Русский** · [English](overview.en.md)

## Коротко

Core Web Vitals — три метрики того, что чувствует пользователь: как быстро появляется главное (LCP), как быстро страница отвечает (INP) и не прыгает ли она (CLS). Их измеряют у настоящих пользователей и в лаборатории.

## Ключевые идеи

- LCP — до 2,5 с; INP — до 200 мс; CLS — до 0,1.
- Оценивают 75-й перцентиль посещений.
- Полевые данные показывают правду, лабораторные помогают искать причину.
- У каждой метрики свои причины и лечение.

## Минимальный пример

```js
new PerformanceObserver(list => console.log(list.getEntries().at(-1)))
  .observe({ type: 'largest-contentful-paint', buffered: true });
```

## Когда это нужно

- ✅ Публичный сайт: от метрик зависят пользователи и позиции в поиске.
- ❌ Гоняться за баллом инструмента вместо опыта людей.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | три метрики, пороги, поле и лаборатория, измерение |
| [2. Продвинутая теория](advanced.ru.md) | разбиение LCP и INP на части, сбор данных, бюджеты |
| [3. Экспертная теория](expert.ru.md) | определения и тонкости, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 14-web-vitals level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 14-web-vitals level 6` |

## Связанные материалы

- Раньше: [09 · Рендеринг](../09-browser-rendering/overview.ru.md), [10 · Загрузка](../10-resource-loading/overview.ru.md), [11 · Изображения и шрифты](../11-images-fonts-media/overview.ru.md)
- Дальше: [15 · Диагностика](../15-performance-diagnostics/overview.ru.md)
- [13 · Рендеринг и производительность (Vue)](../../../vue/modules/13-rendering-and-performance/overview.ru.md)
- [09 · Размер и скорость (Rust Wasm)](../../../rust-wasm/modules/09-size-and-performance/overview.ru.md)

---
title: "Загрузка ресурсов"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 10-resource-loading
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Загрузка ресурсов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Страница состоит из десятков файлов. Браузер решает, что запросить раньше и что можно отложить. Подсказками в разметке это решение поправляют: важное — раньше, невидимое — позже.

## Ключевые идеи

- Стили блокируют отрисовку, обычные скрипты — ещё и разбор.
- `preload` — файл нужен этой странице, но найден будет поздно.
- `preconnect` — заранее открыть соединение.
- `loading="lazy"` — не грузить то, что далеко от экрана.
- Самый быстрый файл — тот, которого нет.

## Минимальный пример

```html
<img src="hero.jpg" fetchpriority="high" alt="Green tea">
<img src="review.jpg" loading="lazy" width="100" height="100" alt="Review">
```

## Когда это нужно

- ✅ Страница долго остаётся пустой или главная картинка приходит поздно.
- ❌ Расставлять `preload` на всё подряд.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что блокирует, порядок загрузки, preload, ленивая загрузка |
| [2. Продвинутая теория](advanced.ru.md) | preconnect, приоритеты, разбиение кода, Resource Timing |
| [3. Экспертная теория](expert.ru.md) | приоритеты Chromium, ранние подсказки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 10-resource-loading level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 10-resource-loading level 6` |

## Связанные материалы

- Раньше: [09 · Рендеринг в браузере](../09-browser-rendering/overview.ru.md)
- Дальше: [11 · Изображения, шрифты и медиа](../11-images-fonts-media/overview.ru.md)
- Что происходит в сети: [сети](../../../networks/overview.ru.md)

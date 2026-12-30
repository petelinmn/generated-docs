---
title: "Изображения, шрифты и медиа"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 11-images-fonts-media
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Изображения, шрифты и медиа

🌐 **Русский** · [English](overview.en.md)

## Коротко

Картинки, шрифты и видео составляют основную часть веса страницы. Правильный формат, размер под экран и зарезервированное место делают страницу легче и не дают ей прыгать.

## Ключевые идеи

- Формат под содержимое: фото, графика, анимация.
- `srcset` и `sizes` — разные файлы под разные экраны.
- `picture` — разный кадр или формат.
- `width` и `height` резервируют место.
- `font-display` решает, что видно, пока шрифт грузится.

## Минимальный пример

```html
<img src="tea-400.jpg" srcset="tea-400.jpg 400w, tea-800.jpg 800w" sizes="(width < 600px) 100vw, 400px"
     width="400" height="300" alt="Tin of green tea">
```

## Когда это нужно

- ✅ Любая страница с фотографиями или своим шрифтом.
- ❌ Иконки и логотипы картинками растровых форматов — лучше SVG.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | форматы, размеры, srcset и picture, веб-шрифты, видео |
| [2. Продвинутая теория](advanced.ru.md) | подмены шрифта, поднаборы, lazy, SVG |
| [3. Экспертная теория](expert.ru.md) | выбор источника, метрики шрифтов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 11-images-fonts-media level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 11-images-fonts-media level 6` |

## Связанные материалы

- Раньше: [10 · Загрузка ресурсов](../10-resource-loading/overview.ru.md)
- Дальше: [12 · Анимации и переходы](../12-animations/overview.ru.md)

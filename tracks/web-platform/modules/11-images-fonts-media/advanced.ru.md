---
title: "Изображения, шрифты и медиа: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Изображения, шрифты и медиа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Поднаборы шрифтов

```css
@font-face { font-family: "Tea Sans"; src: url("tea-cyrillic.woff2") format("woff2"); unicode-range: U+0400-04FF; }
```

Файл загружается, только если на странице есть символы из диапазона. Переменный шрифт (variable font) содержит диапазон насыщенностей в одном файле.

## Меньше прыжка при замене

```css
@font-face {
  font-family: "Tea Fallback";
  src: local("Arial");
  size-adjust: 105%;
  ascent-override: 92%;
}
body { font-family: "Tea Sans", "Tea Fallback", sans-serif; }
```

Метрики запасного шрифта подгоняют под основной, и строки не перестраиваются. Числа подбирают для конкретной пары.

## Ожидание шрифта из скрипта

```js
await document.fonts.ready;
```

Нужно, когда скрипт измеряет текст или рисует на canvas.

## Пропорции в CSS

```css
.card img { width: 100%; aspect-ratio: 4 / 3; object-fit: cover; }
```

`object-fit` решает, как содержимое вписывается в коробку: `cover` обрезает, `contain` вписывает целиком.

## SVG

Встроенный SVG стилизуется CSS (`fill: currentColor`) и доступен скриптам; внешний файл кэшируется. Чужой SVG может содержать скрипты: пользовательские загрузки показывают через `img`, где они не выполняются, или очищают.

## Автоматизация

Нарезку размеров и форматов делают на сборке или сервисом изображений, а не вручную.

## Лучшие практики

- `lazy` всему ниже первого экрана.
- Бюджет веса на страницу и его проверка.
- `decoding="async"` для крупных картинок по желанию.

## Частые ошибки

- ❌ `sizes`, не совпадающий с раскладкой.
- ❌ `preload` картинки, выбираемой через `srcset`, без `imagesrcset`.

## Связанные материалы

- [Адаптивная вёрстка](../06-responsive-design/overview.ru.md)

## Источники

- [MDN: size-adjust](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@font-face/size-adjust)
- [MDN: object-fit](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/object-fit)

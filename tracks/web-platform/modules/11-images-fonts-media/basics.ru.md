---
title: "Изображения, шрифты и медиа: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Изображения, шрифты и медиа: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 06](../06-responsive-design/overview.ru.md), [модуль 10](../10-resource-loading/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Фотография пачки чая снята камерой в 4000 пикселей шириной и весит несколько мегабайт, а на телефоне показывается в 360. Пока она грузится, текст под ней стоит выше, а потом съезжает. Фирменный шрифт приходит ещё позже, и строки перепрыгивают снова.

К концу модуля читатель может выбрать формат, отдать картинку подходящего размера, убрать прыжки и подключить шрифт.

## Форматы

| Формат | Для чего | Особенности |
|---|---|---|
| JPEG | фотографии | сжатие с потерями, нет прозрачности |
| PNG | графика с резкими краями, прозрачность | без потерь, тяжёлый для фото |
| WebP | замена обоим | с потерями и без, прозрачность |
| AVIF | фото и графика | обычно меньше WebP, кодируется дольше |
| SVG | иконки, логотипы, схемы | векторный текстовый формат, масштабируется без потерь |

## Прыжки раскладки

```html
<!doctype html><meta charset="utf-8"><img id="i" src="/slow.png"><p id="t">text</p>
<!doctype html><meta charset="utf-8"><img id="i" src="/slow.png" width="200" height="100"><p id="t">text</p>
```

Сервер отдаёт картинку 200×100 с задержкой 700 мс. Положение абзаца до и после загрузки и накопленный сдвиг (layout shift):

```text
/shift: text y 42 -> 128, layout shift 0.0063
/noshift: text y 128 -> 128, layout shift 0.0000
```

С размерами место занято сразу. Атрибуты задают пропорцию: вместе с `max-width: 100%; height: auto` картинка остаётся гибкой. Оценка сдвига входит в [Web Vitals](../14-web-vitals/overview.ru.md).

## Разные файлы под разные экраны

```html
<!doctype html><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<img id="x" src="/w400.png" srcset="/w400.png 400w, /w800.png 800w, /w1600.png 1600w" sizes="(width < 600px) 100vw, 400px">
<picture>
  <source media="(width < 600px)" srcset="/square.png">
  <source type="image/avif" srcset="/wide.avif">
  <img id="y" src="/wide.png">
</picture>
```

- `srcset` перечисляет файлы и их настоящую ширину (`400w`).
- `sizes` говорит, какой ширины картинка будет на экране: вся ширина окна на узком, 400px на широком.
- Браузер умножает ширину на плотность пикселей и выбирает файл сам.

Что выбрано в Edge (`currentSrc`):

```text
360px dpr 1: img=/w400.png natural=360 shown=360, picture=/square.png
360px dpr 3: img=/w1600.png natural=360 shown=360, picture=/square.png
1200px dpr 1: img=/w400.png natural=400 shown=400, picture=/wide.avif
1200px dpr 2: img=/w800.png natural=400 shown=400, picture=/wide.avif
```

Разбор:

- На 360px с плотностью 3 нужно 1080 физических пикселей, и берётся файл 1600.
- На 1200px картинка занимает 400px; при плотности 2 нужно 800.
- `picture` выбирает по правилам сверху вниз: на узком экране — квадратный кадр, на широком — AVIF, а `img` — запасной вариант.
- `natural` у картинки с `srcset` — ширина с поправкой на плотность, а не число пикселей в файле.

Разница: `srcset` — «один и тот же снимок разного размера, выбирай», `picture` с `media` — «на этом экране покажи именно это».

## Веб-шрифты

```css
@font-face {
  font-family: "Tea Sans";
  src: url("tea-sans.woff2") format("woff2");
  font-weight: 400 700;
  font-display: swap;
}
body { font-family: "Tea Sans", system-ui, sans-serif; }
```

WOFF2 — сжатый формат для веба. `font-display` решает, что показывать до загрузки:

| Значение | Поведение |
|---|---|
| `swap` | сразу запасной шрифт, потом замена |
| `block` | короткое время текст невидим |
| `fallback` | почти сразу запасной; замена только если шрифт пришёл быстро |
| `optional` | если не успел — остаётся запасной |

Системные шрифты (`system-ui`) не стоят ни байта — часто это лучший выбор.

## Видео

```html
<video controls width="640" height="360" preload="metadata" poster="tea.jpg">
  <source src="brew.webm" type="video/webm">
  <source src="brew.mp4" type="video/mp4">
  <track kind="captions" src="brew.vtt" srclang="en" label="English" default>
</video>
```

Браузер берёт первый поддерживаемый источник. Автозапуск обычно разрешён только без звука (`muted`). Субтитры нужны для [доступности](../08-accessibility/overview.ru.md). Длинное видео с переменным качеством отдают потоковыми протоколами.

## Когда что использовать

| Задача | Решение |
|---|---|
| фото товара | AVIF/WebP с JPEG-запасным, `srcset` |
| иконка | встроенный SVG |
| другой кадр на телефоне | `picture` с `media` |
| «гифка» | короткое видео `muted autoplay loop playsinline` |
| фоновое украшение | CSS `background-image` |
| содержательная картинка | `img` с `alt` |

## Попробуйте сами

<details>
<summary>Уберите <code>sizes</code>.</summary>

Браузер будет считать картинку шириной во всё окно и на широком экране скачает файл больше нужного.

</details>

<details>
<summary>Поменяйте местами два <code>source</code>.</summary>

AVIF победит и на телефоне: берётся первый подходящий, квадратный кадр не покажется.

</details>

<details>
<summary>Уберите <code>width</code> и <code>height</code>.</summary>

Вернётся прыжок текста.

</details>

## Ошибки новичка

- ❌ Оригинал с камеры, уменьшенный стилями.
- ❌ PNG для фотографий.
- ❌ Картинки без размеров.
- ❌ Четыре семейства шрифтов по пять начертаний.

## Итоги

- Формат и размер определяют вес.
- `srcset` + `sizes` отдают выбор браузеру, `picture` — автору.
- Размеры убирают прыжки.
- Шрифт — тоже ресурс: мало начертаний и `font-display`.

**Дальше:** статичная страница готова, пора добавить движение — [модуль 12](../12-animations/overview.ru.md). Поднаборы шрифтов — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Блочная модель](../04-box-model-and-flow/overview.ru.md)

## Источники

- [MDN: Responsive images](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Responsive_images)
- [MDN: font-display](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@font-face/font-display)
- [web.dev: Optimize Cumulative Layout Shift](https://web.dev/articles/optimize-cls)

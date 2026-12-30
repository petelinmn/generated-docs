---
title: "Изображения, шрифты и медиа: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Изображения, шрифты и медиа: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как выбирается источник

1. В `picture` берётся первый `source`, у которого подходят `media` и `type`.
2. Из его `srcset` по `sizes` вычисляется плотность каждого кандидата (`w / ширина слота`).
3. Браузер выбирает по плотности экрана; стандарт оставляет ему свободу учитывать сеть и кэш.

Поэтому уже загруженный крупный файл может использоваться и после сужения окна.

## `x`-дескрипторы

`srcset="logo.png 1x, logo@2x.png 2x"` — для картинок фиксированного размера, без `sizes`.

## Шрифты: период блокировки и замены

Стандарт делит загрузку на период блокировки (невидимый текст), замены и отказа; `font-display` задаёт их длительности.

## Справочник

| Атрибут `img` | Назначение |
|---|---|
| `src`, `srcset`, `sizes` | источники |
| `width`, `height` | пропорция и место |
| `alt` | текстовая замена |
| `loading`, `fetchpriority`, `decoding` | загрузка |
| `crossorigin`, `referrerpolicy` | запрос |

## Подвохи

- `sizes` описывает ширину в раскладке, а не файл.
- `picture` сам не является коробкой для стилей: стилизуют `img`.
- Метаданные фото (EXIF) могут содержать координаты съёмки — удаляйте перед публикацией.
- Картинка из CSS не имеет `alt`.
- Анимированный GIF намного тяжелее видео.

## Компромиссы и альтернативы

AVIF мельче, но дольше кодируется; сервис изображений избавляет от нарезки, но добавляет зависимость. Иконочные шрифты уступают SVG в доступности и управлении.

## Code review

Плохо:

```html
<img src="IMG_4032.jpg" style="width:300px">
<style>@font-face { font-family: T; src: url(t.ttf) }</style>
```

Замечания: оригинал в полном размере; нет `alt` и размеров; TTF вместо WOFF2; нет `font-display` и запасного шрифта.

Лучше:

```html
<img src="tea-300.webp" srcset="tea-300.webp 300w, tea-600.webp 600w" sizes="300px" width="300" height="225" alt="Tin of green tea">
<style>@font-face { font-family: T; src: url(t.woff2) format("woff2"); font-display: swap }</style>
```

## Чек-лист code review

- Соответствует ли размер файла слоту?
- Есть ли `width`, `height`, `alt`?
- Верен ли `sizes`?
- Сколько шрифтовых файлов и что видно до их загрузки?
- Есть ли субтитры у видео?

## Вопросы с собеседований

**1. `srcset` против `picture`?**

<details><summary>Ответ</summary>

Выбор размера браузером против художественного выбора автором.

</details>

**2. Что значит `400w`?**

<details><summary>Ответ</summary>

Настоящая ширина файла в пикселях.

</details>

**3. Зачем `sizes`?**

<details><summary>Ответ</summary>

Ширина слота известна до раскладки.

</details>

**4. Почему прыгает текст?**

<details><summary>Ответ</summary>

Размеры неизвестны до загрузки.

</details>

**5. FOIT и FOUT?**

<details><summary>Ответ</summary>

Невидимый текст против запасного шрифта с заменой.

</details>

**6. Когда SVG?**

<details><summary>Ответ</summary>

Векторная графика.

</details>

**7. Что такое переменный шрифт?**

<details><summary>Ответ</summary>

Один файл с осями начертаний.

</details>

**8. Зачем `unicode-range`?**

<details><summary>Ответ</summary>

Грузить только нужные алфавиты.

</details>

**9. Как заменить GIF?**

<details><summary>Ответ</summary>

Видео без звука по кругу.

</details>

**10. Что делает `object-fit: cover`?**

<details><summary>Ответ</summary>

Заполняет коробку с обрезкой.

</details>

**11. Почему опасен пользовательский SVG?**

<details><summary>Ответ</summary>

Может содержать скрипт.

</details>

## Шпаргалка

- Фото: AVIF/WebP + `srcset` + размеры.
- Шрифт: WOFF2 + `font-display: swap` + запасной.

## Связанные материалы

- [Core Web Vitals](../14-web-vitals/overview.ru.md)

## Источники

- [HTML: selecting an image source](https://html.spec.whatwg.org/multipage/images.html#select-an-image-source)
- [CSS Fonts 4](https://www.w3.org/TR/css-fonts-4/)

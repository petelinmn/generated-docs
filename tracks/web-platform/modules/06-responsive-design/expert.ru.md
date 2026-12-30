---
title: "Адаптивная вёрстка: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Адаптивная вёрстка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Два viewport

Layout viewport — по нему считается раскладка и медиазапросы. Visual viewport — видимая часть, меняется при увеличении щипком и появлении клавиатуры; доступна через `window.visualViewport`. `position: fixed` привязан к первому.

## Условия медиазапросов

| Признак | Значения |
|---|---|
| `width`, `height`, `aspect-ratio` | числа, диапазоны |
| `orientation` | `portrait`, `landscape` |
| `resolution` | `dppx`, `dpi` |
| `hover`, `any-hover` | `none`, `hover` |
| `pointer`, `any-pointer` | `none`, `coarse`, `fine` |
| `display-mode` | `browser`, `standalone` |
| `print`, `screen` | тип носителя |

Условия соединяются `and`, `or`, `not`. Переменные CSS в условии не работают: `@media (width >= var(--bp))` недействительно.

## `em` в запросах

`em` и `rem` в условии считаются от начального размера шрифта браузера, а не от `html { font-size }`.

## Что проверяет доступность

WCAG требует, чтобы при ширине 320 пикселей CSS содержимое не требовало прокрутки в двух направлениях (Reflow), а текст увеличивался до 200% без потерь.

## Из скрипта

```js
const wide = matchMedia('(width >= 900px)');
wide.addEventListener('change', e => console.log('wide: ' + e.matches));
```

`ResizeObserver` сообщает о размере конкретного элемента.

## Подвохи

- Полоса прокрутки входит в ширину медиазапроса.
- `100vw` шире содержимого, когда полоса занимает место.
- `@container` без объявленного контейнера-предка не применяется.
- Порядок запросов важен: при равной специфичности побеждает поздний.
- `max-width: 599px` и `min-width: 600px` оставляют щель при дробной ширине; диапазонная запись `< 600px` её не оставляет.

## Компромиссы и альтернативы

Отдельный мобильный сайт позволяет другой сценарий, но удваивает поддержку. Определение устройства по `User-Agent` ненадёжно: спрашивают про возможности, а не про модель.

## Code review

Плохо:

```html
<meta name="viewport" content="width=1200, user-scalable=no">
<style>.page { width: 1200px } h1 { font-size: 4vw } .menu:hover ul { display: block }</style>
```

Замечания: жёсткая ширина и запрет масштаба; шрифт не слушается настроек; меню недоступно пальцем и клавиатурой.

Лучше:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>.page { max-width: 75rem; margin-inline: auto } h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem) }</style>
<button type="button" popovertarget="menu">Menu</button>
<ul id="menu" popover><li><a href="#catalog">Catalog</a></li></ul>
```

## Чек-лист code review

- Есть ли корректный `viewport`?
- Нет ли фиксированных ширин?
- Масштабируется ли текст?
- Доступно ли всё без наведения?
- Учтены ли `reduced-motion` и тёмная тема?

## Вопросы с собеседований

**1. Зачем `meta viewport`?**

<details><summary>Ответ</summary>

Чтобы ширина страницы равнялась ширине устройства, а не ~980px.

</details>

**2. `@media` против `@container`?**

<details><summary>Ответ</summary>

Окно против родительского контейнера.

</details>

**3. Что такое mobile first?**

<details><summary>Ответ</summary>

Базовые стили для узкого экрана, расширения через `min-width`.

</details>

**4. Как работает `clamp()`?**

<details><summary>Ответ</summary>

Желаемое значение, ограниченное снизу и сверху.

</details>

**5. Чем плох `100vh` на телефоне?**

<details><summary>Ответ</summary>

Не учитывает панели браузера.

</details>

**6. Что такое DPR?**

<details><summary>Ответ</summary>

Физических пикселей на пиксель CSS.

</details>

**7. Как узнать, что устройство с пальцем?**

<details><summary>Ответ</summary>

`(pointer: coarse)`.

</details>

**8. Почему нельзя переменную в условии?**

<details><summary>Ответ</summary>

Условие вычисляется вне контекста элемента.

</details>

**9. Что требует Reflow?**

<details><summary>Ответ</summary>

Работу при 320px без двух прокруток.

</details>

**10. Зачем `container-type`?**

<details><summary>Ответ</summary>

Чтобы размер контейнера не зависел от содержимого и не было циклов.

</details>

**11. `px` или `rem` для шрифта?**

<details><summary>Ответ</summary>

`rem`: уважает настройку пользователя.

</details>

## Шпаргалка

- `meta viewport` + `max-width: 100%` у картинок.
- Колонки — `auto-fill`; каркас — `@media`; компонент — `@container`.

## Связанные материалы

- [Core Web Vitals](../14-web-vitals/overview.ru.md)

## Источники

- [Media Queries Level 4](https://www.w3.org/TR/mediaqueries-4/)
- [WCAG 2.2: Reflow](https://www.w3.org/WAI/WCAG22/Understanding/reflow.html)

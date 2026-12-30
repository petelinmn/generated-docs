---
title: "Адаптивная вёрстка: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Адаптивная вёрстка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-flexbox-and-grid/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Каталог «Лавки чая» хорошо выглядит на мониторе. На телефоне шрифт мелкий, три колонки не помещаются, а картинка торчит за край. [Сетка](../05-flexbox-and-grid/basics.ru.md) с `auto-fill` решает часть задачи; остальное — этот модуль.

К концу модуля читатель может подключить viewport, задать гибкие размеры, переключить раскладку по ширине окна и проверить результат без телефона.

## Модель: вода в сосуде

Хорошая раскладка принимает форму сосуда. Сначала делают так, чтобы всё текло само (проценты, `fr`, перенос), и только там, где форма ломается, ставят условие.

```mermaid
flowchart LR
  A["fluid sizes: %, fr, max-width"] --> B{"still breaks?"}
  B -->|yes, window width| C["media query"]
  B -->|yes, parent width| D["container query"]
  B -->|no| E["done"]
```

## Viewport

Viewport — область, в которой рисуется страница. Телефонные браузеры по историческим причинам считают её шириной около 980px и уменьшают результат. Тег `meta` отменяет это:

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

Проверка в эмуляции телефона шириной 390px, с тегом и без:

```text
with viewport meta: innerWidth=390, dpr=3, narrow=true, hover=false
without viewport meta: innerWidth=980, dpr=3, narrow=false, hover=false
```

Без тега условие «уже 600px» ложно, и мобильные стили не включаются. `dpr` (device pixel ratio) — сколько физических пикселей приходится на один пиксель CSS. Не запрещайте масштабирование (`user-scalable=no`): людям со слабым зрением оно нужно.

## Страница и точки перелома

```html
<!doctype html>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
  :root { --cols: 1; }
  body { margin: 0; font-size: 16px; }
  h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem); }
  .catalog { display: grid; grid-template-columns: repeat(var(--cols), 1fr); }
  @media (width >= 600px) { :root { --cols: 2; } }
  @media (min-width: 900px) { :root { --cols: 3; } }
  .slot { container-type: inline-size; }
  .card p { display: block; }
  @container (width >= 400px) { .card { display: flex; } }
  .main .slot { width: 640px; max-width: 100%; }
  aside .slot { width: 240px; }
  img { max-width: 100%; height: auto; }
  .vw { width: 50vw; height: 1px; }
</style>
<h1>Green tea</h1>
<div class="catalog"><div>a</div><div>b</div><div>c</div></div>
<div class="main"><div class="slot"><div class="card">wide slot</div></div></div>
<aside><div class="slot"><div class="card">narrow slot</div></div></aside>
<div class="vw"></div>
<script>
const cs = s => getComputedStyle(document.querySelector(s));
console.log(`width ${innerWidth}: h1 ${cs('h1').fontSize}, columns ${cs('.catalog').gridTemplateColumns.split(' ').length}, main card ${cs('.main .card').display}, aside card ${cs('aside .card').display}, 50vw=${cs('.vw').width}`);
console.log('matchMedia(>=600): ' + matchMedia('(width >= 600px)').matches);
</script>
```

Окно шириной 360, 600, 900 и 1600:

```text
width 360: h1 24px, columns 1, main card block, aside card block, 50vw=180px
matchMedia(>=600): false
width 600: h1 28px, columns 2, main card flex, aside card block, 50vw=300px
matchMedia(>=600): true
width 900: h1 34px, columns 3, main card flex, aside card block, 50vw=450px
matchMedia(>=600): true
width 1600: h1 40px, columns 3, main card flex, aside card block, 50vw=800px
matchMedia(>=600): true
```

Разбор:

- Медиазапрос `@media` включает правила по ширине окна. `(width >= 600px)` и `(min-width: 600px)` — две записи одного условия.
- Колонки меняются через переменную: раскладка описана один раз.
- `h1` растёт вместе с окном, но не меньше 24px и не больше 40px: это `clamp(минимум, желаемое, максимум)`.
- Карточка в широком слоте стала горизонтальной при 600, а в боковой колонке осталась вертикальной при любой ширине окна: `@container` смотрит на родителя.

## Мобильные стили первыми

Базовые правила описывают узкий экран, а запросы `min-width` добавляют колонки. Так телефон получает простейший набор, и правила не приходится отменять.

Точки перелома выбирают не по моделям телефонов, а там, где ломается содержимое: сузьте окно и посмотрите.

## Гибкие единицы

| Единица | От чего |
|---|---|
| `%` | от родителя |
| `rem` | от шрифта корня |
| `vw`, `vh` | 1% ширины и высоты окна |
| `dvh` | 1% видимой высоты с учётом панелей браузера |
| `ch` | ширина символа «0» |
| `cqw` | 1% ширины контейнера |

Текст читается удобно при строке около 45–80 знаков: `max-width: 65ch`.

## Картинки

```css
img { max-width: 100%; height: auto; }
```

Картинка не шире родителя и сохраняет пропорции. Разные файлы для разных экранов — в [модуле 11](../11-images-fonts-media/overview.ru.md).

## Как проверять

В DevTools кнопка Toggle device toolbar (Ctrl+Shift+M) задаёт размеры и эмулирует касания. Эмуляция не заменяет настоящий телефон: клавиатура, панели браузера и скорость отличаются.

## Когда что использовать

| Задача | Подходит |
|---|---|
| карточки разного числа в ряд | `auto-fill` без запросов |
| смена каркаса страницы | `@media` |
| компонент в разных местах | `@container` |
| плавный размер заголовка | `clamp()` |
| другая картинка по смыслу | `picture` |

## Попробуйте сами

<details>
<summary>Уберите <code>meta viewport</code> и откройте страницу в эмуляции телефона.</summary>

Ширина станет 980, появятся три мелкие колонки.

</details>

<details>
<summary>Задайте боковому слоту ширину 450px.</summary>

Карточка в нём станет горизонтальной даже в узком окне.

</details>

<details>
<summary>Увеличьте в браузере шрифт по умолчанию.</summary>

Размеры в `rem` вырастут, размеры в `px` — нет.

</details>

## Ошибки новичка

- ❌ Забыть `meta viewport`.
- ❌ Фиксированные ширины в пикселях.
- ❌ Размер шрифта только в `vw`: он не масштабируется пользователем.
- ❌ Прятать на телефоне половину содержимого.

## Итоги

- Viewport обязателен.
- Сначала гибкость, затем точки перелома.
- `@media` — про окно и устройство, `@container` — про место компонента.
- Проверяют сужением окна и на настоящем устройстве.

**Дальше:** каталог помещается на экран, теперь нужно принять заказ — [модуль 07](../07-forms/overview.ru.md). Тёмная тема и настройки движения — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Блочная модель](../04-box-model-and-flow/overview.ru.md)

## Источники

- [MDN: Responsive web design](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/CSS_layout/Responsive_Design)
- [MDN: Viewport meta tag](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/meta/name/viewport)
- [MDN: Container queries](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Containment/Container_queries)

---
title: "Каскад и селекторы: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Каскад и селекторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-html-semantics/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В «Лавке чая» есть общий стиль кнопок, стиль главной кнопки и особый вид в корзине. Все три правила касаются одного элемента, а цвет у него один. Пока порядок выбора неизвестен, стили подбираются наугад и обрастают `!important`.

К концу модуля читатель может по набору правил предсказать итоговое значение свойства и объяснить, почему победило именно оно.

## Правило CSS

```css
.sale { color: firebrick; }
```

`.sale` — селектор (selector): какие элементы выбрать. В фигурных скобках — объявления «свойство: значение». Стили подключают файлом через `<link rel="stylesheet">` или тегом `<style>`.

| Селектор | Выбирает |
|---|---|
| `button` | элементы по имени |
| `.primary` | по классу |
| `#checkout` | по `id` |
| `[type="button"]` | по атрибуту |
| `.card p` | `p` на любой глубине внутри `.card` |
| `.card > p` | только дочерние `p` |
| `.button.primary` | элемент с обоими классами |
| `a:hover`, `li:first-child` | по состоянию и положению (псевдоклассы) |
| `p::first-line` | часть элемента (псевдоэлемент) |
| `h1, h2` | список: оба |

## Откуда берутся стили

Объявления приходят из трёх мест. У браузера есть собственная таблица: по ней заголовки крупные, а ссылки синие. Стили автора сайта — файлы, `<style>` и атрибут `style="…"` у элемента. Пользователь тоже может навязать свои настройки, например крупный шрифт. Обычные объявления автора сильнее браузерных при любой специфичности, поэтому одного `button { … }` достаточно, чтобы переопределить вид кнопки по умолчанию.

Значение свойства нередко относительное. `px` — пиксель CSS, `em` — размер шрифта элемента, `rem` — размер шрифта корневого элемента (обычно 16px), `%` — доля от размера родителя. Подробно размеры разбираются в [модуле 04](../04-box-model-and-flow/overview.ru.md).

## Страница для опыта

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Tea Shop: cascade</title>
  <style>
    body { color: #222222; font-family: sans-serif; }
    button { padding: 8px 16px; }
    .button { background: rgb(220, 220, 220); }
    .button.primary { background: rgb(0, 100, 0); color: white; }
    #checkout .button { background: rgb(0, 0, 139); }
    .card p { margin: 0; }
    .sale { color: rgb(178, 34, 34); }
  </style>
</head>
<body>
  <article class="card">
    <h2>Green tea</h2>
    <p class="sale">Sale: <strong>6.90 EUR</strong></p>
    <button class="button">Details</button>
    <button class="button primary">Add to cart</button>
  </article>
  <section id="checkout">
    <button class="button primary">Pay</button>
  </section>
</body>
</html>
```

Итоговые значения спрашивают у браузера (консоль DevTools):

```js
for (const button of document.querySelectorAll('button')) {
  const style = getComputedStyle(button);
  console.log(`${button.textContent}: ${style.backgroundColor}, text ${style.color}, font ${style.fontFamily}`);
}
const strong = getComputedStyle(document.querySelector('strong'));
console.log(`strong: color ${strong.color}, margin-top ${strong.marginTop}, weight ${strong.fontWeight}`);
console.log(`h2: size ${getComputedStyle(document.querySelector('h2')).fontSize}`);
```

```text
Details: rgb(220, 220, 220), text rgb(0, 0, 0), font Arial
Add to cart: rgb(0, 100, 0), text rgb(255, 255, 255), font Arial
Pay: rgb(0, 0, 139), text rgb(255, 255, 255), font Arial
strong: color rgb(178, 34, 34), margin-top 0px, weight 700
h2: size 24px
```

## Модель: турнир за каждое свойство

Браузер не выбирает «правило целиком». Для каждого свойства каждого элемента он собирает все подходящие объявления и проводит отбор.

```mermaid
flowchart TB
  A["all declarations for one property"] --> B{"origin and importance"}
  B --> C{"cascade layer"}
  C --> D{"specificity"}
  D --> E{"order in source: the later one"}
  E --> W["cascaded value"]
  A -.none.-> I{"inherited property?"}
  I -->|yes| P["value of the parent"]
  I -->|no| N["initial value"]
```

Начинать читать удобно с середины: слои и важность — в [продвинутой теории](advanced.ru.md), а в обычном коде решают специфичность и порядок.

## Специфичность

Специфичность (specificity) — три числа: количество ID, количество классов, атрибутов и псевдоклассов, количество имён элементов и псевдоэлементов. Сравниваются слева направо.

| Селектор | Специфичность |
|---|---|
| `button` | 0-0-1 |
| `.button` | 0-1-0 |
| `.button.primary` | 0-2-0 |
| `#checkout .button` | 1-1-0 |

Разбор вывода:

- «Details» подходит под `button` и `.button`: фон из `.button`, отступы из `button` — разные свойства не конкурируют.
- «Add to cart»: `.button.primary` (0-2-0) сильнее `.button` (0-1-0).
- «Pay»: `#checkout .button` (1-1-0) сильнее всех по фону. Цвет текста это правило не задаёт, поэтому остался белый из `.button.primary`.

Один ID перевешивает любое количество классов. Поэтому для стилей берут классы: правило с ID потом трудно переопределить.

При равной специфичности побеждает объявление, стоящее позже.

## Наследование

`strong` никто не красил, но он красный: `color` наследуется (inheritance) от абзаца `.sale`. Шрифт кнопок при этом `Arial`, хотя `body` просит `sans-serif`: у элементов формы есть собственные стили браузера, и они сильнее наследования. Поэтому часто пишут `button { font: inherit; }`.

| Наследуются | Не наследуются |
|---|---|
| `color`, `font-*`, `line-height`, `text-align`, `visibility`, `cursor` | `margin`, `padding`, `border`, `background`, `width`, `display` |

Вес 700 у `strong` и размер 24px у `h2` пришли из таблицы стилей самого браузера. Её видно в DevTools на вкладке Elements → Styles с пометкой `user agent stylesheet`; там же проигравшие объявления показаны зачёркнутыми.

## Когда что использовать

| Нужно | Подходит | Не подходит |
|---|---|---|
| стиль компонента | один класс `.card` | ID: не переопределить |
| вариант компонента | второй класс `.button.primary` | `!important` |
| общие параметры текста | на `body` и наследование | повторять в каждом правиле |
| разовое значение из скрипта | атрибут `style` или переменная | правило на лету строкой |

Альтернативы обычным таблицам — CSS-модули и библиотеки вроде Tailwind; они меняют способ именования, но каскад под ними тот же. См. [архитектуру CSS](../13-css-architecture/overview.ru.md).

## Попробуйте сами

<details>
<summary>Поменяйте местами правила <code>.button</code> и <code>.button.primary</code>.</summary>

Ничего не изменится: решает специфичность, а не порядок.

</details>

<details>
<summary>Замените <code>#checkout .button</code> на <code>.checkout .button</code> (и <code>id</code> на <code>class</code>) и поставьте правило выше <code>.button.primary</code>.</summary>

Специфичность станет равной (0-2-0), победит позднее правило — кнопка «Pay» будет зелёной.

</details>

<details>
<summary>Добавьте <code>button { font: inherit; }</code>.</summary>

Кнопки возьмут шрифт страницы: объявление автора сильнее стиля браузера.

</details>

## Ошибки новичка

- ❌ Лечить всё `!important`.
- ❌ Стилизовать по ID.
- ❌ Писать длинные цепочки `body main .card div p` — их тяжело переопределить.
- ❌ Ждать, что `border` унаследуется.

## Итоги

- Отбор идёт по каждому свойству отдельно.
- Специфичность сравнивается раньше порядка.
- Часть свойств наследуется, остальные берут начальное значение.
- DevTools показывает победителя и зачёркнутых.

**Дальше:** цвета выбраны, но почему блоки занимают именно столько места — [модуль 04](../04-box-model-and-flow/overview.ru.md). Слои и переменные — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Как работает страница](../01-how-a-page-works/overview.ru.md)

## Источники

- [CSS Cascading and Inheritance](https://www.w3.org/TR/css-cascade-5/)
- [Selectors Level 4: specificity](https://www.w3.org/TR/selectors-4/#specificity-rules)
- [MDN: Cascade, specificity, inheritance](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Handling_conflicts)

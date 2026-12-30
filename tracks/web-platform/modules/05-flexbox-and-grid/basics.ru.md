---
title: "Flexbox и Grid: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox и Grid: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-box-model-and-flow/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В каталоге «Лавки чая» карточки должны стоять в ряд, переноситься на узком экране и иметь равную высоту. [Обычный поток](../04-box-model-and-flow/basics.ru.md) ставит блоки только друг под другом. Flexbox и Grid — два режима раскладки для детей контейнера.

К концу модуля читатель может собрать меню, ряд карточек и каркас страницы и объяснить, откуда взялась ширина каждой колонки.

## Модель

Flexbox — это полка: вещи стоят в ряд, и свободное место делится между ними. Grid — это шкаф с ячейками: сначала размечаются полки и перегородки, потом вещи раскладываются по местам.

```mermaid
flowchart TB
  C["container: display flex or grid"] --> I1["item"]
  C --> I2["item"]
  C --> I3["item"]
  C -.->|flex| A["one main axis, sizes come from items"]
  C -.->|grid| B["rows and columns, sizes come from the container"]
```

Свойства делятся на два набора: одни пишут контейнеру, другие — его прямым детям.

## Flexbox

`display: flex` ставит детей в ряд вдоль главной оси (main axis); поперечная ось (cross axis) идёт перпендикулярно. `flex-direction: column` поворачивает оси.

| Свойство контейнера | Что делает |
|---|---|
| `gap` | промежутки между элементами |
| `justify-content` | распределение вдоль главной оси |
| `align-items` | выравнивание поперёк (по умолчанию `stretch` — равная высота) |
| `flex-wrap: wrap` | перенос на следующие строки |

У элемента три числа в свойстве `flex`: `flex-basis` — исходный размер, `flex-grow` — доля лишнего места, `flex-shrink` — доля нехватки.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  .row { display: flex; width: 600px; gap: 20px; margin-bottom: 8px; }
  .row > div { height: 30px; }
  #grow > div { flex: 1; }
  #ratio > div:nth-child(1) { flex: 1; } #ratio > div:nth-child(2) { flex: 2; }
  #auto > div { flex: 1 1 auto; } #auto > div:nth-child(1) { width: 300px; }
  #shrink > div { width: 400px; } #shrink > div:nth-child(2) { flex-shrink: 3; }
  #wrap { flex-wrap: wrap; } #wrap > div { flex: 1 1 180px; }
</style>
<div class="row" id="grow"><div>a</div><div>b</div><div>c</div></div>
<div class="row" id="ratio"><div>a</div><div>b</div></div>
<div class="row" id="auto"><div>a</div><div>b</div></div>
<div class="row" id="shrink"><div>a</div><div>b</div></div>
<div class="row" id="wrap"><div>a</div><div>b</div><div>c</div><div>d</div></div>
<script>
for (const row of document.querySelectorAll('.row'))
  console.log(row.id + ': ' + [...row.children].map(c => { const r = c.getBoundingClientRect(); return Math.round(r.width * 10) / 10 + (row.id === 'wrap' ? `@y${r.y - row.getBoundingClientRect().y}` : ''); }).join(', '));
</script>
```

```text
grow: 186.7, 186.7, 186.7
ratio: 193.3, 386.7
auto: 436, 144
shrink: 345, 235
wrap: 186.7@y0, 186.7@y0, 186.7@y0, 600@y50
```

Разбор:

- `grow`: `flex: 1` означает базу 0; из 600 вычитаются два промежутка, 560 делится на три.
- `ratio`: 580 делится как 1 : 2.
- `auto`: база — собственный размер. Первый начинает с 300, второй — с ширины буквы, остаток делится поровну, и первый остаётся больше на свою базу.
- `shrink`: хотят 800 + 20, есть 600, не хватает 220. Второй отдаёт втрое больше: 55 и 165.
- `wrap`: четвёртый не поместился (4 × 180 + 60 > 600) и один занял всю вторую строку.

## Grid

`display: grid` и список колонок:

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  .catalog { display: grid; gap: 20px; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); }
  .card { height: 50px; }
  .page { display: grid; grid-template-columns: 200px 1fr; grid-template-areas: "head head" "side main"; gap: 10px; }
  .page header { grid-area: head; } .page aside { grid-area: side; } .page main { grid-area: main; }
  .fr { display: grid; grid-template-columns: 100px 1fr 2fr; }
</style>
<div class="catalog" id="six"><div class="card">1</div><div class="card">2</div><div class="card">3</div><div class="card">4</div><div class="card">5</div></div>
<div class="page"><header>h</header><aside>s</aside><main>m</main></div>
<div class="fr"><div>a</div><div>b</div><div>c</div></div>
<script>
const w = s => [...document.querySelector(s).children].map(c => Math.round(c.getBoundingClientRect().width)).join(', ');
console.log('viewport ' + innerWidth);
console.log(`#six: ${getComputedStyle(document.querySelector('#six')).gridTemplateColumns} | cards ${w('#six')}`);
for (const s of ['header', 'aside', 'main']) { const r = document.querySelector(s).getBoundingClientRect(); console.log(`${s}: x=${r.x} width=${r.width}`); }
console.log('.fr: ' + getComputedStyle(document.querySelector('.fr')).gridTemplateColumns);
</script>
```

Окно шириной 900:

```text
viewport 900
#six: 210px 210px 210px 210px | cards 210, 210, 210, 210, 210
header: x=0 width=900
aside: x=0 width=200
main: x=210 width=690
.fr: 100px 266.656px 533.344px
```

То же при 500:

```text
viewport 500
#six: 240px 240px | cards 240, 240, 240, 240, 240
header: x=0 width=500
aside: x=0 width=200
main: x=210 width=290
.fr: 100px 133.328px 266.672px
```

- `minmax(200px, 1fr)` и `auto-fill`: браузер создаёт столько колонок по 200px, сколько помещается, и растягивает их поровну. Пятая карточка уходит во вторую строку и сохраняет ширину колонки — в отличие от `wrap` во Flexbox.
- `grid-template-areas` рисует каркас словами; боковая колонка фиксирована, основная забирает остаток.
- `fr` делит то, что осталось после фиксированных колонок: 800 → 1 : 2.

## Выравнивание

`justify-*` — вдоль строки, `align-*` — поперёк. `*-items` задаёт всем, `*-self` — одному. Центрирование по обеим осям:

```css
.empty-cart { display: grid; place-items: center; min-height: 200px; }
```

## Когда что использовать

| Задача | Подходит | Почему |
|---|---|---|
| меню, строка кнопок | Flexbox | размеры диктует содержимое |
| «прижать кнопку к низу карточки» | Flexbox `column` + `margin-top: auto` | одна ось |
| равные колонки каталога | Grid | размеры диктует контейнер |
| каркас страницы | Grid с областями | две оси сразу |
| табличные данные | `table` | нужны роли и заголовки |
| обтекание текста | `float` | Flex и Grid этого не делают |

## Попробуйте сами

<details>
<summary>В ряду <code>grow</code> замените <code>flex: 1</code> на <code>flex: 1 1 auto</code> и напишите в один блок длинный текст.</summary>

Этот блок станет шире: база теперь равна ширине содержимого.

</details>

<details>
<summary>Замените <code>auto-fill</code> на <code>auto-fit</code> и оставьте две карточки.</summary>

Пустые колонки схлопнутся, и две карточки растянутся на всю ширину.

</details>

<details>
<summary>Добавьте контейнеру <code>.row</code> <code>justify-content: space-between</code> без <code>flex</code> у детей.</summary>

Дети возьмут ширину по содержимому, свободное место уйдёт в промежутки.

</details>

## Ошибки новичка

- ❌ Писать `justify-content` элементу, а не контейнеру.
- ❌ Ждать, что `flex: 1` даст равные колонки при очень длинном слове.
- ❌ Задавать ширины в процентах вместе с `gap` — сумма выйдет больше 100%.
- ❌ Оборачивать всё во вложенные flex-контейнеры там, где хватило бы одной сетки.

## Итоги

- Flexbox распределяет место вдоль одной оси, Grid строит сетку.
- `flex-basis` — старт, `grow` и `shrink` делят разницу.
- `fr` и `minmax` делают сетку гибкой.
- `gap` заменяет отступы у детей.

**Дальше:** сетка подстраивается сама, но меню и шрифты — нет. [Модуль 06](../06-responsive-design/overview.ru.md) — об экранах разного размера. Ловушка с длинным словом разобрана в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Семантика HTML](../02-html-semantics/overview.ru.md)

## Источники

- [MDN: Basic concepts of flexbox](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Flexible_box_layout/Basic_concepts)
- [MDN: Grid layout](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Grid_layout)

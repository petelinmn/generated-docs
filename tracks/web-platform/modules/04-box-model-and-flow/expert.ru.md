---
title: "Блочная модель и поток: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Блочная модель и поток: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как считаются размеры

Ширина блока в потоке идёт сверху вниз: от содержащего блока (containing block) к детям. Высота — снизу вверх: от содержимого. Поэтому `height: 50%` не действует, если высота родителя не определена, а процентные `padding` и `margin` по вертикали считаются от **ширины** содержащего блока.

| `position` | Содержащий блок |
|---|---|
| `static`, `relative`, `sticky` | область содержимого ближайшего блочного предка |
| `absolute` | область padding ближайшего позиционированного предка |
| `fixed` | окно, если нет предка с `transform`, `filter`, `perspective`, `contain` |

## Уравнение горизонтали

Для блока в потоке `margin-left + border + padding + width + padding + border + margin-right` равно ширине содержащего блока. Значения `auto` делят остаток; если всё задано и не сходится, браузер меняет правый отступ.

## Строчное форматирование

Высоту строки задаёт `line-height`, а не размер букв. Картинка стоит на базовой линии, отсюда зазор под ней в блоке; он убирается `display: block` или `vertical-align`. Пробел между `inline-block` в разметке виден на экране.

## Справочник

| Свойство | Значения |
|---|---|
| `display` | `block`, `inline`, `inline-block`, `flow-root`, `flex`, `grid`, `contents`, `none` |
| `box-sizing` | `content-box`, `border-box` |
| `position` | `static`, `relative`, `absolute`, `fixed`, `sticky` |
| `inset` | сокращение `top right bottom left` |
| `z-index` | целое или `auto` |
| `float` / `clear` | `left`, `right`, `inline-start`, `inline-end` |
| `contain` | `size`, `layout`, `paint`, `style`, `content`, `strict` |
| `aspect-ratio` | отношение сторон |

## Подвохи

- `display: contents` убирает коробку, оставляя детей; роли для программ чтения могут пострадать.
- `sticky` без `top`/`bottom` не прилипает.
- `transform` не меняет поток: соседи стоят на прежних местах.
- `100vw` включает ширину полосы прокрутки и может дать горизонтальную прокрутку.
- `outline` не занимает места, `border` занимает.

## Компромиссы и альтернативы

`float` остался для обтекания; колонки делают Grid и Flexbox. Позиционирование у точки-якоря через CSS anchor positioning заменяет расчёты в скриптах, но требует проверить поддержку в нужных браузерах.

## Code review

Плохо:

```css
.modal { position: absolute; z-index: 999999; width: 500px; height: 300px; left: 200px; }
.card { width: 100%; padding: 20px; }
```

Замечания: окно не по центру и не переживает узкий экран; фиксированная высота режет длинный текст; `z-index` наугад; без `border-box` карточка вылезает.

Лучше:

```css
.modal { width: min(500px, 100% - 32px); max-height: 80vh; overflow: auto; margin: auto; }
.card { box-sizing: border-box; width: 100%; padding: 20px; }
```

Саму модальность даёт элемент `dialog`.

## Чек-лист code review

- Задан ли `box-sizing: border-box`?
- Нет ли фиксированной высоты под текст?
- Понятно ли происхождение каждого `z-index`?
- Есть ли позиционированный предок у `absolute`?
- Выдержит ли вёрстка узкий экран?

## Вопросы с собеседований

**1. Из чего состоит блочная модель?**

<details><summary>Ответ</summary>

content, padding, border, margin.

</details>

**2. `content-box` против `border-box`?**

<details><summary>Ответ</summary>

Во втором `width` включает отступы и рамку.

</details>

**3. Когда схлопываются отступы?**

<details><summary>Ответ</summary>

Вертикальные у блоков в потоке: соседи, родитель и крайний ребёнок, пустой блок.

</details>

**4. Как прекратить схлопывание с родителем?**

<details><summary>Ответ</summary>

Рамка, padding или `display: flow-root`.

</details>

**5. От чего считается `padding-top: 10%`?**

<details><summary>Ответ</summary>

От ширины содержащего блока.

</details>

**6. `relative` против `absolute`?**

<details><summary>Ответ</summary>

Первый оставляет место в потоке.

</details>

**7. Почему `z-index: 9999` не помогает?**

<details><summary>Ответ</summary>

Элемент заперт в контексте наложения предка.

</details>

**8. Почему `fixed` ведёт себя как `absolute`?**

<details><summary>Ответ</summary>

У предка есть `transform` или похожее свойство.

</details>

**9. Что такое BFC?**

<details><summary>Ответ</summary>

Самостоятельная область раскладки: содержит float, не схлопывает отступы наружу.

</details>

**10. `display: none` против `visibility: hidden`?**

<details><summary>Ответ</summary>

Первый убирает место.

</details>

**11. Почему не действует `height: 100%`?**

<details><summary>Ответ</summary>

Высота родителя не определена.

</details>

## Шпаргалка

- `border-box` всегда.
- Центр блока: `margin-inline: auto`.
- Значок на углу: `relative` у родителя, `absolute` у значка.

## Связанные материалы

- [Анимации](../12-animations/overview.ru.md)

## Источники

- [MDN: Containing block](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Display/Containing_block)
- [CSS Box Sizing Module](https://www.w3.org/TR/css-sizing-3/)

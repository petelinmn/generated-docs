---
title: "Flexbox и Grid: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox и Grid: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как Flexbox делит место

1. Для каждого элемента берётся гипотетический размер: `flex-basis`, ограниченный `min` и `max`.
2. Элементы разбиваются на строки.
3. Считается свободное место; оно распределяется по `flex-grow`, а нехватка — по `flex-shrink`, **умноженному на базу**: большой элемент отдаёт больше.
4. Элементы, упёршиеся в `min`/`max`, замораживаются, остаток делится снова.

Сумма `flex-grow` меньше 1 раздаёт только соответствующую часть места.

## Сокращения flex

| Запись | grow shrink basis |
|---|---|
| не задано | `0 1 auto` |
| `flex: 1` | `1 1 0%` |
| `flex: auto` | `1 1 auto` |
| `flex: none` | `0 0 auto` |

## Как Grid определяет дорожки

Сначала фиксированные и по содержимому, затем `fr` делят остаток. `1fr` — это `minmax(auto, 1fr)`: минимум зависит от содержимого.

## Справочник

| Контейнер Grid | Что задаёт |
|---|---|
| `grid-template-columns/rows/areas` | явную сетку |
| `grid-auto-flow` | `row`, `column`, `dense` |
| `grid-auto-rows/columns` | размеры неявных дорожек |
| `justify-content`, `align-content` | положение всей сетки |
| `justify-items`, `align-items` | положение в ячейках |

| Функция | Смысл |
|---|---|
| `repeat()` | повтор дорожек |
| `minmax()` | диапазон |
| `fit-content()` | по содержимому с пределом |
| `auto-fill` / `auto-fit` | число колонок по месту |

## Подвохи

- Внешние отступы во Flex и Grid не схлопываются.
- Текст без тега внутри flex-контейнера становится отдельным анонимным элементом, и пробелы у границ исчезают.
- `float`, `clear` и `vertical-align` на flex-элементы не действуют.
- `dense` переставляет элементы визуально — порядок чтения расходится с видимым.
- `z-index` у flex- и grid-элементов действует без `position`.

## Компромиссы и альтернативы

Flexbox с процентами подходит для простых рядов, но выравнивание между строками даёт только Grid. Библиотеки сеток добавляют классы поверх тех же двух режимов.

## Code review

Плохо:

```css
.row { display: flex; }
.col { width: 33.33%; margin-right: 20px; float: left; }
```

Замечания: `float` внутри flex не действует; проценты плюс отступы переполняют ряд; длинный текст растянет колонку.

Лучше:

```css
.row { display: grid; gap: 20px; grid-template-columns: repeat(3, minmax(0, 1fr)); }
```

## Чек-лист code review

- Выбран ли режим по числу измерений?
- Используется ли `gap`?
- Выдержит ли раскладка длинное слово и пустой список?
- Совпадает ли визуальный порядок с порядком DOM?
- Нет ли фиксированных ширин, ломающих узкий экран?

## Вопросы с собеседований

**1. Чем Grid отличается от Flexbox?**

<details><summary>Ответ</summary>

Двумя измерениями и сеткой, заданной контейнером.

</details>

**2. Что значит `flex: 1`?**

<details><summary>Ответ</summary>

`1 1 0%`.

</details>

**3. Почему элемент не сжимается?**

<details><summary>Ответ</summary>

`min-width: auto`; нужно `min-width: 0`.

</details>

**4. `justify-content` против `align-items`?**

<details><summary>Ответ</summary>

Главная ось против поперечной.

</details>

**5. Что такое `fr`?**

<details><summary>Ответ</summary>

Доля свободного места.

</details>

**6. `auto-fill` против `auto-fit`?**

<details><summary>Ответ</summary>

Второй схлопывает пустые колонки.

</details>

**7. Как прижать подвал карточки к низу?**

<details><summary>Ответ</summary>

Колонка flex и `margin-top: auto`.

</details>

**8. Как учитывается `flex-shrink`?**

<details><summary>Ответ</summary>

Умножается на базовый размер.

</details>

**9. Что делает `subgrid`?**

<details><summary>Ответ</summary>

Передаёт вложенной сетке дорожки родителя.

</details>

**10. Чем опасен `order`?**

<details><summary>Ответ</summary>

Расхождением вида и порядка обхода.

</details>

**11. Как центрировать по двум осям?**

<details><summary>Ответ</summary>

`display: grid; place-items: center`.

</details>

## Шпаргалка

- Ряд — `flex` + `gap`.
- Каталог — `repeat(auto-fill, minmax(min(200px, 100%), 1fr))`.
- Длинный текст — `min-width: 0`.

## Связанные материалы

- [Рендеринг в браузере](../09-browser-rendering/overview.ru.md)

## Источники

- [CSS Flexible Box Layout](https://www.w3.org/TR/css-flexbox-1/#resolve-flexible-lengths)
- [CSS Grid Layout](https://www.w3.org/TR/css-grid-2/)

---
title: "Flexbox и Grid"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 05-flexbox-and-grid
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox и Grid

🌐 **Русский** · [English](overview.en.md)

## Коротко

Flexbox раскладывает элементы вдоль одной оси и делит свободное место между ними. Grid задаёт строки и колонки сразу и ставит элементы в ячейки. Вместе они заменяют приёмы с `float` и ручными расчётами.

## Ключевые идеи

- Flexbox — одно измерение, Grid — два.
- `flex: grow shrink basis` описывает, как элемент растёт и сжимается.
- `gap` задаёт промежутки без внешних отступов.
- `fr` — доля свободного места в сетке.
- `repeat(auto-fill, minmax(200px, 1fr))` даёт адаптивную сетку без медиазапросов.

## Минимальный пример

```css
.catalog { display: grid; gap: 20px; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); }
```

## Когда это нужно

- ✅ Меню, панели кнопок, карточки, каркас страницы.
- ❌ Табличные данные — это `table`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | оси, flex-grow/shrink/basis, gap, выравнивание, сетка и области |
| [2. Продвинутая теория](advanced.ru.md) | auto-fill и auto-fit, min-width, subgrid, порядок |
| [3. Экспертная теория](expert.ru.md) | алгоритм распределения места, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 05-flexbox-and-grid level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 05-flexbox-and-grid level 6` |

## Связанные материалы

- Раньше: [04 · Блочная модель и поток](../04-box-model-and-flow/overview.ru.md)
- Дальше: [06 · Адаптивная вёрстка](../06-responsive-design/overview.ru.md)

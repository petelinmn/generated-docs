---
title: "Блочная модель и поток"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 04-box-model-and-flow
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Блочная модель и поток

🌐 **Русский** · [English](overview.en.md)

## Коротко

Каждый элемент на экране — прямоугольная коробка: содержимое, внутренний отступ, рамка, внешний отступ. Без особых указаний коробки складываются в обычный поток (normal flow): блоки друг под другом, строчные — в строку. Позиционирование вынимает коробку из этого порядка или сдвигает её.

## Ключевые идеи

- По умолчанию `width` задаёт только содержимое; `box-sizing: border-box` включает отступы и рамку.
- Вертикальные внешние отступы блоков схлопываются.
- Строчным элементам нельзя задать ширину и высоту.
- `position` меняет, от чего отсчитываются координаты.
- `z-index` действует внутри своего контекста наложения.

## Минимальный пример

```css
*, *::before, *::after { box-sizing: border-box; }
.card { width: 200px; padding: 16px; border: 4px solid; }
```

## Когда это нужно

- ✅ Блок оказался шире ожидаемого, отступ «пропал», меню прячется под шапкой.
- ✅ Перед Flexbox и Grid.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | коробка элемента, box-sizing, блочные и строчные, отступы, позиционирование |
| [2. Продвинутая теория](advanced.ru.md) | схлопывание, контексты форматирования и наложения, overflow |
| [3. Экспертная теория](expert.ru.md) | алгоритмы размеров, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 04-box-model-and-flow level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 04-box-model-and-flow level 6` |

## Связанные материалы

- Раньше: [03 · Каскад и селекторы](../03-css-cascade-and-selectors/overview.ru.md)
- Дальше: [05 · Flexbox и Grid](../05-flexbox-and-grid/overview.ru.md)

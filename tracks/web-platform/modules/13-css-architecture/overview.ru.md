---
title: "Архитектура CSS"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 13-css-architecture
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Архитектура CSS

🌐 **Русский** · [English](overview.en.md)

## Коротко

CSS глобален: любое правило может задеть любой элемент. Архитектура — это договорённости, которые не дают стилям большого сайта мешать друг другу: порядок слоёв, имена классов, общие значения и границы компонентов.

## Ключевые идеи

- Низкая и ровная специфичность.
- `@layer` задаёт порядок групп явно.
- Дизайн-токены — именованные значения в переменных.
- Имя класса или инструмент ограничивает область действия.
- Тема — это другой набор значений токенов.

## Минимальный пример

```css
@layer reset, tokens, base, components, utilities;
@layer tokens { :root { --color-accent: darkgreen; --space-2: 8px; } }
```

## Когда это нужно

- ✅ Больше одного разработчика или больше нескольких страниц.
- ❌ Одностраничный набросок.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | глобальность и специфичность, слои, BEM, токены, темы |
| [2. Продвинутая теория](advanced.ru.md) | CSS Modules, utility-подход, CSS-in-JS, @scope |
| [3. Экспертная теория](expert.ru.md) | миграция, инструменты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 13-css-architecture level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 13-css-architecture level 6` |

## Связанные материалы

- Раньше: [03 · Каскад и селекторы](../03-css-cascade-and-selectors/overview.ru.md)
- Дальше: [14 · Core Web Vitals](../14-web-vitals/overview.ru.md)

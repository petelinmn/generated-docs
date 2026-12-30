---
title: "Каскад и селекторы"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 03-css-cascade-and-selectors
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Каскад и селекторы

🌐 **Русский** · [English](overview.en.md)

## Коротко

На один элемент часто претендуют несколько правил. Каскад (cascade) — порядок, по которому браузер выбирает победителя для каждого свойства: важность и слой, затем специфичность селектора, затем порядок в тексте. Чего правила не задали, берётся от родителя или по умолчанию.

## Ключевые идеи

- Побеждает не «последнее правило», а сначала более специфичное.
- Специфичность: ID, затем классы и атрибуты, затем элементы.
- Свойства текста наследуются, рамки и отступы — нет.
- `@layer` задаёт приоритет групп правил независимо от специфичности.
- Пользовательские свойства (`--accent`) подставляются на этапе вычисления.

## Минимальный пример

```css
.button { background: gainsboro; }
.button.primary { background: darkgreen; }   /* more specific, wins */
```

## Когда это нужно

- ✅ «Стиль не применяется», и тянет дописать `!important`.
- ✅ Проектирование стилей, которые не ломают друг друга.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | селекторы, специфичность, порядок, наследование |
| [2. Продвинутая теория](advanced.ru.md) | слои, переменные, :is/:where/:has, вложенность |
| [3. Экспертная теория](expert.ru.md) | алгоритм каскада, ключевые слова, недействительные объявления, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 03-css-cascade-and-selectors level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 03-css-cascade-and-selectors level 6` |

## Связанные материалы

- Раньше: [02 · Семантика HTML](../02-html-semantics/overview.ru.md)
- Дальше: [04 · Блочная модель и поток](../04-box-model-and-flow/overview.ru.md)

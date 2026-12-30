---
title: "Анимации и переходы"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 12-animations
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Анимации и переходы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Анимация показывает, что произошло: карточка «переехала» в корзину, панель открылась. CSS умеет плавные переходы между двумя состояниями и анимации по кадрам; из скрипта тем же управляет Web Animations API.

## Ключевые идеи

- `transition` — от старого значения к новому.
- `@keyframes` + `animation` — сценарий по кадрам.
- `transform` и `opacity` дешевле всего.
- Переходу нужно начальное вычисленное состояние.
- `prefers-reduced-motion` — уважать просьбу о меньшем движении.

## Минимальный пример

```css
.button { transition: transform 150ms ease-out; }
.button:active { transform: scale(0.96); }
```

## Когда это нужно

- ✅ Связать причину и следствие, показать изменение.
- ❌ Украшение, задерживающее пользователя.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | переходы, keyframes, transform и opacity, движение по желанию |
| [2. Продвинутая теория](advanced.ru.md) | Web Animations API, события, переходы видов, появление из display:none |
| [3. Экспертная теория](expert.ru.md) | порядок в каскаде, композитор, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 12-animations level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 12-animations level 6` |

## Связанные материалы

- Раньше: [09 · Рендеринг в браузере](../09-browser-rendering/overview.ru.md)
- Дальше: [13 · Архитектура CSS](../13-css-architecture/overview.ru.md)

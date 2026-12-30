---
title: "Адаптивная вёрстка"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 06-responsive-design
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Адаптивная вёрстка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Одна и та же страница открывается на телефоне, ноутбуке и широком мониторе. Адаптивная вёрстка подстраивает раскладку под доступное место: гибкими размерами, медиазапросами и контейнерными запросами.

## Ключевые идеи

- Без `meta viewport` телефон рисует «настольную» страницу и уменьшает её.
- Сначала гибкие размеры, потом точки перелома.
- Медиазапрос смотрит на окно, контейнерный — на родителя.
- `clamp()` даёт плавный размер с пределами.
- Адаптируются и к настройкам пользователя: тёмная тема, меньше движения.

## Минимальный пример

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

```css
h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem); }
@media (width >= 600px) { .catalog { grid-template-columns: 1fr 1fr; } }
```

## Когда это нужно

- ✅ Любой публичный сайт.
- ❌ Отдельная мобильная версия по другому адресу — почти всегда лишняя работа.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | viewport, гибкие размеры, медиазапросы, картинки |
| [2. Продвинутая теория](advanced.ru.md) | контейнерные запросы, clamp, предпочтения пользователя, ввод |
| [3. Экспертная теория](expert.ru.md) | единицы и условия, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 06-responsive-design level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 06-responsive-design level 6` |

## Связанные материалы

- Раньше: [05 · Flexbox и Grid](../05-flexbox-and-grid/overview.ru.md)
- Дальше: [07 · Формы](../07-forms/overview.ru.md)

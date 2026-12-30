---
title: "Веб-компоненты"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 18-web-components
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Веб-компоненты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Веб-компоненты — стандартный способ сделать собственный тег: `<tea-card>` со своей разметкой, стилями и поведением, который работает в любом фреймворке и без него.

## Ключевые идеи

- Custom element — класс, привязанный к имени с дефисом.
- Shadow DOM изолирует разметку и стили.
- `slot` пускает внутрь содержимое пользователя.
- Настройка снаружи — атрибутами, переменными CSS и `::part`.
- Доступность — ответственность автора.

## Минимальный пример

```js
class TeaBadge extends HTMLElement {
  connectedCallback() { this.textContent = 'New'; }
}
customElements.define('tea-badge', TeaBadge);
```

## Когда это нужно

- ✅ Виджеты и дизайн-система для разных приложений.
- ❌ Обычные части одного приложения на фреймворке.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | custom elements, shadow DOM, template, слоты, стили |
| [2. Продвинутая теория](advanced.ru.md) | формы, ARIA, декларативный shadow DOM, использование с фреймворками |
| [3. Экспертная теория](expert.ru.md) | события, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 18-web-components level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 18-web-components level 6` |

## Связанные материалы

- Раньше: [13 · Архитектура CSS](../13-css-architecture/overview.ru.md), [07 · Формы](../07-forms/overview.ru.md)

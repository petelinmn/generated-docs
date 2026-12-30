---
title: "Семантика HTML"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 02-html-semantics
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Семантика HTML

🌐 **Русский** · [English](overview.en.md)

## Коротко

HTML называет части страницы: заголовок, навигация, основное содержимое, кнопка, таблица. По этим названиям браузер даёт поведение (фокус, клавиатуру, отправку формы) и строит дерево доступности для программ чтения с экрана. `div` не говорит ни о чём.

## Ключевые идеи

- Элемент выбирают по смыслу, а внешний вид задают стилями.
- Ссылка ведёт по адресу, кнопка выполняет действие.
- `header`, `nav`, `main`, `footer` образуют ориентиры (landmarks).
- Заголовки `h1`–`h6` — оглавление страницы, а не размеры шрифта.
- Готовые `dialog`, `details`, `popover` избавляют от самодельных скриптов.

## Минимальный пример

```html
<nav aria-label="Main"><a href="#catalog">Catalog</a></nav>
<main><h1>Green tea</h1><button type="button">Add to cart</button></main>
```

## Когда это нужно

- ✅ Любая страница: это основа доступности и поисковой индексации.
- ❌ `div` и `span` уместны, когда подходящего по смыслу элемента нет.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | элементы по смыслу, структура страницы, заголовки, ссылки и кнопки |
| [2. Продвинутая теория](advanced.ru.md) | диалоги, popover, details, таблицы |
| [3. Экспертная теория](expert.ru.md) | модель содержимого, роли, подвохи разбора, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 02-html-semantics level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 02-html-semantics level 6` |

## Связанные материалы

- Раньше: [01 · Как работает страница](../01-how-a-page-works/overview.ru.md)
- Дальше: [03 · Каскад и селекторы](../03-css-cascade-and-selectors/overview.ru.md)

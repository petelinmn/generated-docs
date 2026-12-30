---
title: "Архитектура CSS: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Архитектура CSS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## CSS Modules

```css
/* Card.module.css */
.title { color: var(--color-accent); }
```

```js
import styles from './Card.module.css';
element.className = styles.title;
```

Сборщик переименовывает класс в уникальный, и `.title` из разных файлов не пересекаются. Это функция сборщика, а не браузера.

## Utility-подход

Классы вроде `flex gap-4 text-sm` берутся из ограниченной шкалы. Стили почти перестают расти, а повторы выносят в компоненты фреймворка, а не в новые классы.

## Библиотеки в слое

```css
@import url("vendor.css") layer(vendor);
@layer vendor, components;
```

Чужие стили проигрывают своим без гонки специфичности.

## Токены как данные

Токены хранят в одном файле (например, JSON в формате Design Tokens) и генерируют из него CSS, стили для мобильных приложений и документацию.

## Темизация без мигания

```html
<script>document.documentElement.dataset.theme = localStorage.getItem('theme') ?? 'light';</script>
```

Маленький встроенный скрипт в `head` выполняется до первой отрисовки. По умолчанию уважают `prefers-color-scheme`.

## Лучшие практики

- Линтер стилей (stylelint) с запретом ID и `!important`.
- Мёртвые правила искать по вкладке Coverage.
- Визуальные тесты компонентов.

## Частые ошибки

- ❌ Токены «на каждый случай» — сотни имён, которыми никто не пользуется.
- ❌ Модификатор, применённый без блока.

## Связанные материалы

- [Каскад](../03-css-cascade-and-selectors/overview.ru.md)

## Источники

- [CSS Modules](https://github.com/css-modules/css-modules)
- [Design Tokens Community Group](https://www.designtokens.org/)

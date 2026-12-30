---
title: "Упражнения: Архитектура CSS"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Архитектура CSS

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Переименовать по BEM

**Задача:** `.card .title.big` → имена BEM.

**Ожидаемый результат:** один класс на правило.

<details><summary>Подсказка</summary>

Модификатор.

</details>

<details><summary>Решение</summary>

```css
.card__title { font-size: 1rem; }
.card__title--big { font-size: 1.5rem; }
```

</details>

## 2. 🟡 Тёмная тема по настройке

**Задача:** тема следует системной, но атрибут `data-theme` её переопределяет.

**Ожидаемый результат:** без атрибута — по системе.

<details><summary>Подсказка</summary>

`color-scheme` и `light-dark()`.

</details>

<details><summary>Решение</summary>

```css
:root { color-scheme: light dark; --color-accent: light-dark(darkgreen, lightgreen); }
:root[data-theme="light"] { color-scheme: light; }
:root[data-theme="dark"] { color-scheme: dark; }
```

</details>

## 3. 🔴 Миграция

**Задача:** есть `legacy.css` с `#app .btn`. Новая кнопка `.button` должна побеждать без правки старого файла.

**Ожидаемый результат:** новый класс действует на элемент с обоими классами.

<details><summary>Подсказка</summary>

Слой при импорте.

</details>

<details><summary>Решение</summary>

```css
@layer legacy, components;
@import url("legacy.css") layer(legacy);
@layer components { .button { background: darkgreen; } }
```

`@import` должен стоять до других правил, объявление порядка слоёв перед ним допустимо.

</details>

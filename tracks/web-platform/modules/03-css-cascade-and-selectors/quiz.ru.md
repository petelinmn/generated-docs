---
title: "Квиз: Каскад и селекторы"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Каскад и селекторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая специфичность у `#cart .item a`?

- A) 0-0-3
- B) 1-1-1
- C) 1-2-0
- D) 0-3-0

<details><summary>Ответ</summary>

**B.** Один ID, один класс, один элемент.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой цвет у `<p class="a b">`?

```css
.a.b { color: green; }
.b { color: red; }
```

<details><summary>Ответ</summary>

Зелёный: 0-2-0 сильнее 0-1-0.

</details>

## 3. 🟢 Выберите наследуемые свойства

- [ ] A) `color`
- [ ] B) `border`
- [ ] C) `font-size`
- [ ] D) `padding`

<details><summary>Ответ</summary>

**A, C.**

</details>

## 4. 🟢 Почему кнопка не берёт шрифт `body`?

<details><summary>Ответ</summary>

У неё есть стиль браузера; нужен `font: inherit`.

</details>

## 5. 🟡 Что победит: `#x` в слое `components` или `.y` в более позднем `utilities`?

<details><summary>Ответ</summary>

`.y`: слой сравнивается раньше специфичности.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 А если оба объявления с `!important`?

<details><summary>Ответ</summary>

Победит ранний слой, то есть `components`.

</details>

## 7. 🟡 Какой цвет у абзаца внутри чёрного `body`?

```css
:root { --gap: 8px; }
p { color: blue; }
p { color: var(--gap); }
```

<details><summary>Ответ</summary>

Чёрный: значение недействительно после подстановки, берётся унаследованное.

</details>

## 8. 🟡 Какова специфичность `:where(#a, .b) span`?

<details><summary>Ответ</summary>

0-0-1.

</details>

## 9. 🔴 Дочерний элемент с `font-size: 40px`, родитель: `font-size: 20px; line-height: 1.5em`. Высота строки ребёнка?

<details><summary>Ответ</summary>

30px: наследуется вычисленное значение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему правило `.a, .b::nonexistent { … }` не действует даже на `.a`?

<details><summary>Ключевые пункты ответа</summary>

- неизвестный селектор делает недействительным весь список;
- `:is()` прощает такие аргументы, обычный список — нет.

</details>

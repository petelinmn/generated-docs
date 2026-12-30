---
title: "Квиз: Блочная модель и поток"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Блочная модель и поток

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Ширина на экране при `width: 100px; padding: 10px; border: 5px solid`?

- A) 100px
- B) 115px
- C) 130px
- D) 120px

<details><summary>Ответ</summary>

**C.** 100 + 20 + 10.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 А с `box-sizing: border-box`?

<details><summary>Ответ</summary>

100px, содержимое 70px.

</details>

## 3. 🟢 Расстояние между блоками с `margin-bottom: 30px` и `margin-top: 20px`?

<details><summary>Ответ</summary>

30px.

</details>

## 4. 🟢 Почему `width` не действует на `a`?

<details><summary>Ответ</summary>

Это строчный элемент; нужен `inline-block` или `block`.

</details>

## 5. 🟡 От чего отсчитывается `absolute`?

<details><summary>Ответ</summary>

От ближайшего позиционированного предка.

</details>

## 6. 🟡 Выберите то, что создаёт контекст наложения

- [ ] A) `opacity: 0.99`
- [ ] B) `position: relative` без `z-index`
- [ ] C) `transform: translateX(0)`
- [ ] D) `isolation: isolate`

<details><summary>Ответ</summary>

**A, C, D.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Высота родителя с одним `float` высотой 60px и строкой в 20px?

<details><summary>Ответ</summary>

20px; с `display: flow-root` — 60px.

</details>

## 8. 🟡 Найдите ошибку

```css
.side { overflow: hidden; }
.side .filters { position: sticky; }
```

<details><summary>Ответ</summary>

Нет `top`, а предок с `overflow: hidden` стал областью прокрутки.

</details>

## 9. 🔴 `#header { z-index: 1 }`, внутри меню с `z-index: 9999`, рядом окно с `z-index: 2`. Что сверху?

<details><summary>Ответ</summary>

Окно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему под картинкой в блоке остаётся зазор?

<details><summary>Ключевые пункты ответа</summary>

- картинка строчная и стоит на базовой линии;
- снизу место под выносные элементы букв;
- `display: block` убирает.

</details>

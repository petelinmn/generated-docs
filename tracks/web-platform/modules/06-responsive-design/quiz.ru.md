---
title: "Квиз: Адаптивная вёрстка"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Адаптивная вёрстка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что произойдёт без `meta viewport` на телефоне?

- A) страница не откроется
- B) ширина будет около 980px, всё уменьшится
- C) отключатся стили
- D) ничего

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как не дать картинке вылезти за родителя?

<details><summary>Ответ</summary>

`max-width: 100%; height: auto`.

</details>

## 3. 🟢 Чему равен `clamp(20px, 5vw, 40px)` при ширине 600?

<details><summary>Ответ</summary>

30px.

</details>

## 4. 🟢 Что такое mobile first?

<details><summary>Ответ</summary>

Сначала стили для узкого экрана.

</details>

## 5. 🟡 На что смотрит `@container`?

<details><summary>Ответ</summary>

На ближайшего предка-контейнера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Контейнер может стилизовать сам себя своим запросом.
- [ ] B) `(hover: hover)` говорит о наличии наведения.
- [ ] C) `dvh` учитывает сворачивающиеся панели.
- [ ] D) Ширина окна говорит, что управляют пальцем.

<details><summary>Ответ</summary>

**B, C.**

</details>

## 7. 🟡 Для чего `prefers-reduced-motion`?

<details><summary>Ответ</summary>

Уменьшить анимации тем, кому движение мешает.

</details>

## 8. 🟡 Найдите ошибку: `@media (width >= var(--tablet))`

<details><summary>Ответ</summary>

Переменные в условии не работают.

</details>

## 9. 🔴 От чего считается `em` внутри медиазапроса?

<details><summary>Ответ</summary>

От начального размера шрифта браузера.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем layout viewport отличается от visual viewport?

<details><summary>Ключевые пункты ответа</summary>

- по первому считается раскладка;
- второй — видимая часть при увеличении и клавиатуре.

</details>

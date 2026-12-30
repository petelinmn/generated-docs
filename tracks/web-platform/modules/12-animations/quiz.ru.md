---
title: "Квиз: Анимации и переходы"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Анимации и переходы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нужно, чтобы переход сработал?

- A) `@keyframes`
- B) изменение значения свойства
- C) `setTimeout`
- D) `position: absolute`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем сдвигать панель?

<details><summary>Ответ</summary>

`transform`.

</details>

## 3. 🟢 Что значит `alternate`?

<details><summary>Ответ</summary>

Чётные повторы идут в обратную сторону.

</details>

## 4. 🟢 Для чего `prefers-reduced-motion`?

<details><summary>Ответ</summary>

Убрать или смягчить движение по желанию пользователя.

</details>

## 5. 🟡 Ширина на середине линейного перехода 100 → 300?

<details><summary>Ответ</summary>

200.

</details>

## 6. 🟡 Что вернёт `getAnimations()` во время перехода?

<details><summary>Ответ</summary>

Объект `CSSTransition`.

</details>

## 7. 🟡 Найдите ошибку: `el.style.display='none'; el.style.display='';` «чтобы перезапустить анимацию»

<details><summary>Ответ</summary>

Без вычисления стиля между строками браузер изменения не увидит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `@starting-style`?

<details><summary>Ответ</summary>

Начальное состояние для появляющегося элемента.

</details>

## 9. 🔴 Что случится с промисом `finished` после `cancel()`?

<details><summary>Ответ</summary>

Будет отклонён.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему анимация на `requestAnimationFrame` замирает при тяжёлом скрипте, а CSS `transform` — нет?

<details><summary>Ключевые пункты ответа</summary>

- первый выполняется в главном потоке;
- второй может идти на композиторе.

</details>

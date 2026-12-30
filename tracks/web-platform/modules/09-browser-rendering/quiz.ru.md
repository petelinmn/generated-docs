---
title: "Квиз: Рендеринг в браузере"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Квиз: Рендеринг в браузере

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что происходит после изменения только `color`?

- A) раскладка и отрисовка
- B) стиль, отрисовка, композиция
- C) только композиция
- D) ничего

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько времени на кадр при 60 Гц?

<details><summary>Ответ</summary>

Около 16,7 мс.

</details>

## 3. 🟢 Что вызывает раскладку?

- [ ] A) `offsetWidth` после записи
- [ ] B) `textContent`
- [ ] C) `getBoundingClientRect` после записи
- [ ] D) `childElementCount`

<details><summary>Ответ</summary>

**A, C.**

</details>

## 4. 🟢 Чем двигать элемент в анимации?

<details><summary>Ответ</summary>

`transform`.

</details>

## 5. 🟡 Что напечатается раньше: `microtask` или `rAF 1`?

<details><summary>Ответ</summary>

`microtask`.

</details>

## 6. 🟡 Как уступить поток внутри долгого цикла?

<details><summary>Ответ</summary>

`scheduler.yield()` или `setTimeout`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите ошибку

```js
for (const c of cards) c.style.height = box.offsetHeight + 'px';
```

<details><summary>Ответ</summary>

Высоту нужно прочитать один раз до цикла.

</details>

## 8. 🟡 Что делает поток композиции при занятом главном?

<details><summary>Ответ</summary>

Продолжает анимации `transform`/`opacity` и прокрутку без блокирующих обработчиков.

</details>

## 9. 🔴 Вызывается ли `requestAnimationFrame` в скрытой вкладке?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как искать причину рывков при прокрутке?

<details><summary>Ключевые пункты ответа</summary>

- записать профиль Performance;
- найти длинные задачи и принудительные раскладки;
- проверить обработчики прокрутки и дорогую отрисовку.

</details>

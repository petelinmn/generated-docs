---
title: "Упражнения: Анимации и переходы"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Анимации и переходы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Отклик кнопки

**Задача:** кнопка слегка уменьшается при нажатии.

**Ожидаемый результат:** плавно за 100 мс, без сдвига соседей.

<details><summary>Подсказка</summary>

`:active` и `scale`.

</details>

<details><summary>Решение</summary>

```css
button { transition: transform 100ms ease-out; }
button:active { transform: scale(0.95); }
```

</details>

## 2. 🟡 «Прыжок» счётчика

**Задача:** из скрипта увеличить значок корзины и вернуть без CSS-классов.

**Ожидаемый результат:** повторный вызов снова анимирует.

<details><summary>Подсказка</summary>

`animate()`.

</details>

<details><summary>Решение</summary>

```js
const bump = () => badge.animate(
  [{ transform: 'scale(1)' }, { transform: 'scale(1.4)' }, { transform: 'scale(1)' }],
  { duration: 250, easing: 'ease-out' });
```

</details>

## 3. 🔴 Удалить после исчезновения

**Задача:** плавно погасить строку корзины и удалить её из DOM.

**Ожидаемый результат:** удаление после конца анимации, без `setTimeout`.

<details><summary>Подсказка</summary>

`finished`.

</details>

<details><summary>Решение</summary>

```js
async function removeRow(row) {
  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
  await row.animate([{ opacity: 1 }, { opacity: 0 }], { duration: reduce ? 0 : 200, fill: 'forwards' }).finished;
  row.remove();
}
```

</details>

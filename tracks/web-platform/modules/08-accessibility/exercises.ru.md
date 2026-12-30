---
title: "Упражнения: Доступность"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Доступность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Имя для кнопки

**Задача:** кнопке «×» в корзине дать имя «Remove green tea».

**Ожидаемый результат:** в дереве доступности `button "Remove green tea"`.

<details><summary>Подсказка</summary>

`aria-label`.

</details>

<details><summary>Решение</summary>

```html
<button type="button" aria-label="Remove green tea">×</button>
```

</details>

## 2. 🟡 Найдите кнопки без имени

**Задача:** вывести кнопки без текста, `aria-label` и картинки с `alt`.

**Ожидаемый результат:** только проблемные кнопки.

<details><summary>Подсказка</summary>

Это упрощённая проверка, не полный алгоритм имени.

</details>

<details><summary>Решение</summary>

```js
document.querySelectorAll('button').forEach(b => {
  const named = b.textContent.trim() || b.getAttribute('aria-label') || b.getAttribute('aria-labelledby') || b.querySelector('img[alt]:not([alt=""])');
  if (!named) console.log(b.outerHTML);
});
```

</details>

## 3. 🔴 Фокус после удаления

**Задача:** после удаления строки корзины перевести фокус на кнопку следующей строки, а если строк нет — на заголовок.

**Ожидаемый результат:** фокус не уходит на `body`.

<details><summary>Подсказка</summary>

Соседа нужно найти до удаления.

</details>

<details><summary>Решение</summary>

```js
list.addEventListener('click', e => {
  const button = e.target.closest('button');
  if (!button) return;
  const row = button.closest('li');
  const next = row.nextElementSibling ?? row.previousElementSibling;
  row.remove();
  (next?.querySelector('button') ?? document.querySelector('h2[tabindex="-1"]')).focus();
});
```

</details>

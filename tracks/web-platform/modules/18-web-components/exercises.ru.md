---
title: "Упражнения: Веб-компоненты"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Веб-компоненты

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Значок

**Задача:** `<tea-badge count="3">` показывает число и обновляется при смене атрибута.

**Ожидаемый результат:** текст следует за атрибутом.

<details><summary>Подсказка</summary>

`observedAttributes`.

</details>

<details><summary>Решение</summary>

```js
customElements.define('tea-badge', class extends HTMLElement {
  static observedAttributes = ['count'];
  attributeChangedCallback(_, __, value) { this.textContent = value; }
});
```

</details>

## 2. 🟡 Событие покупки

**Задача:** кнопка внутри shadow DOM сообщает наружу о покупке.

**Ожидаемый результат:** обработчик на `document` получает `detail.id`.

<details><summary>Подсказка</summary>

`composed`.

</details>

<details><summary>Решение</summary>

```js
customElements.define('tea-buy', class extends HTMLElement {
  constructor() {
    super();
    const button = document.createElement('button');
    button.textContent = 'Buy';
    button.onclick = () => this.dispatchEvent(new CustomEvent('buy',
      { detail: { id: this.id }, bubbles: true, composed: true }));
    this.attachShadow({ mode: 'open' }).append(button);
  }
});
```

</details>

## 3. 🔴 Поле формы

**Задача:** элемент количества отправляет значение вместе с формой.

**Ожидаемый результат:** `new FormData(form).get('qty')` возвращает число.

<details><summary>Подсказка</summary>

`ElementInternals`.

</details>

<details><summary>Решение</summary>

```js
customElements.define('tea-qty', class extends HTMLElement {
  static formAssociated = true;
  constructor() {
    super();
    const internals = this.attachInternals();
    const input = Object.assign(document.createElement('input'), { type: 'number', value: '1', min: '1' });
    input.setAttribute('aria-label', 'Quantity');
    internals.setFormValue(input.value);
    input.oninput = () => internals.setFormValue(input.value);
    this.attachShadow({ mode: 'open', delegatesFocus: true }).append(input);
  }
});
```

`<form><tea-qty name="qty"></tea-qty></form>`.

</details>

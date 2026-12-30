---
title: "Exercises: Web components"
lang: en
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

# Exercises: Web components

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A badge

**Task:** `<tea-badge count="3">` shows the number and updates when the attribute changes.

**Expected result:** the text follows the attribute.

<details><summary>Hint</summary>

`observedAttributes`.

</details>

<details><summary>Solution</summary>

```js
customElements.define('tea-badge', class extends HTMLElement {
  static observedAttributes = ['count'];
  attributeChangedCallback(_, __, value) { this.textContent = value; }
});
```

</details>

## 2. 🟡 A buy event

**Task:** a button inside shadow DOM reports a purchase outside.

**Expected result:** a `document` handler receives `detail.id`.

<details><summary>Hint</summary>

`composed`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 A form field

**Task:** a quantity element sends its value with the form.

**Expected result:** `new FormData(form).get('qty')` returns the number.

<details><summary>Hint</summary>

`ElementInternals`.

</details>

<details><summary>Solution</summary>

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

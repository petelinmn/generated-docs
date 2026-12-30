---
title: "Web components: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Web components: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Properties and attributes

```js
get price() { return Number(this.getAttribute('price')); }
set price(value) { this.setAttribute('price', value); }
```

Simple values are reflected to attributes, objects are passed only as properties.

## Events

```js
this.dispatchEvent(new CustomEvent('add-to-cart', { detail: { id: this.id }, bubbles: true, composed: true }));
```

Without `composed: true` the event does not leave the shadow DOM.

## Taking part in forms

```js
class TeaQuantity extends HTMLElement {
  static formAssociated = true;
  #internals = this.attachInternals();
  set value(v) { this.#internals.setFormValue(v); }
}
```

`ElementInternals` gives a form value, validation and a default role (`this.#internals.role`).

## Declarative shadow DOM

```html
<tea-card>
  <template shadowrootmode="open"><h3><slot name="title"></slot></h3></template>
  <span slot="title">Green tea</span>
</tea-card>
```

Markup from the server has a shadow root at once, without script.

## Shared styles

```js
const sheet = new CSSStyleSheet();
sheet.replaceSync(':host { display: block }');
this.shadowRoot.adoptedStyleSheets = [sheet];
```

## Frameworks

Check whether the framework passes objects as properties and listens to custom events. React 19 supports this for custom elements.

## Best practices

- Native elements inside (`button`, `input`).
- `delegatesFocus: true` for composite fields.

## Common mistakes

- ❌ ARIA references (`aria-labelledby`) do not work across a shadow root boundary.
- ❌ A repeated `attachShadow` in `connectedCallback`.

## Related materials

- [Angular](../../../angular/overview.en.md)

## Sources

- [web.dev: More capable form controls](https://web.dev/articles/more-capable-form-controls)
- [MDN: ElementInternals](https://developer.mozilla.org/en-US/docs/Web/API/ElementInternals)

---
title: "Web components: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Web components: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 07](../07-forms/overview.en.md), [module 13](../13-css-architecture/overview.en.md) · **Time:** ~3 h

## What this module is about

A tea card is needed in three applications: a React storefront, an Angular back office and a static blog. Writing the same thing three times is unappealing, and the blog's styles break the layout.

By the end you can declare your own element, isolate its markup, accept content through slots and let the user configure the look.

## The model: a household appliance

Outside are buttons and sockets (attributes, slots, `::part`), inside a circuit in a casing (shadow DOM). The owner of the house does not reach into the wires.

```mermaid
flowchart TB
  H["tea-card (host)"] --> SR["shadow root: h3 + slot"]
  H --> L["light DOM: user's content"]
  L -.projected into.-> SR
```

## Key concepts

**A custom element** is a tag with a hyphenated name backed by a JavaScript class that extends `HTMLElement`. To markup it is an ordinary tag: it can be written in HTML, created from script, styled and listened to.

**The lifecycle** is the class methods the browser calls itself: on creation (`constructor`), on insertion into the document (`connectedCallback`), on removal (`disconnectedCallback`) and on a change of the listed attributes (`attributeChangedCallback`).

**Shadow DOM** is a separate tree inside an element. Page selectors do not reach it and its styles do not get out. The element on the page is called the **host**, and everything the user wrote between its tags is the **light DOM**.

**`template`** is markup the browser parses but neither shows nor runs. Copies are made from it for each instance.

**A slot** (`slot`) is a place in shadow DOM where the user's content is displayed. The nodes do not move anywhere: they remain children of the host and are only painted in the slot. Without a slot the host's content is not visible at all.

**Retargeting** is the replacement of the event target for outer handlers: so as not to reveal the inner structure, the browser tells them that the event happened on the host.

## A full example

```html
<!doctype html><meta charset="utf-8">
<style>
  p { color: rgb(178, 34, 34); }
  tea-card { color: rgb(0, 0, 139); --accent: rgb(0, 100, 0); }
  tea-card::part(price) { font-weight: 700; }
</style>
<template id="t">
  <style>p { margin: 0; } h3 { color: var(--accent, black); margin: 0; } :host { display: block; }</style>
  <h3><slot name="title">Tea</slot></h3>
  <p part="price"><slot></slot></p>
</template>
<tea-card price="7.50"><span slot="title">Green tea</span><span>7.50 EUR</span></tea-card>
<script>
const card = document.querySelector('tea-card');
console.log('before define: ' + card.constructor.name);
class TeaCard extends HTMLElement {
  static observedAttributes = ['price'];
  constructor() {
    super();
    console.log('constructor, price=' + this.getAttribute('price'));
    this.attachShadow({ mode: 'open' }).append(document.querySelector('#t').content.cloneNode(true));
  }
  connectedCallback() { console.log('connected'); }
  disconnectedCallback() { console.log('disconnected'); }
  attributeChangedCallback(name, old, value) { console.log(`attribute ${name}: ${old} -> ${value}`); }
}
customElements.define('tea-card', TeaCard);
card.setAttribute('price', '6.90');
const h3 = card.shadowRoot.querySelector('h3');
console.log(`p in shadow: ${getComputedStyle(card.shadowRoot.querySelector('p')).color}, h3: ${getComputedStyle(h3).color}`);
console.log('price weight: ' + getComputedStyle(card.shadowRoot.querySelector('p')).fontWeight);
console.log('document.querySelector("h3"): ' + document.querySelector('h3'));
console.log('assigned to default slot: ' + card.shadowRoot.querySelector('slot:not([name])').assignedNodes().map(n => n.textContent).join(''));
card.shadowRoot.addEventListener('click', e => console.log('inside target: ' + e.target.localName));
document.addEventListener('click', e => console.log(`outside target: ${e.target.localName}, path starts ${e.composedPath().slice(0, 3).map(n => n.nodeName).join(' > ')}`));
h3.click();
card.remove();
document.body.append(card);
</script>
```

```text
before define: HTMLElement
constructor, price=7.50
attribute price: null -> 7.50
connected
attribute price: 7.50 -> 6.90
p in shadow: rgb(0, 0, 139), h3: rgb(0, 100, 0)
price weight: 700
document.querySelector("h3"): null
assigned to default slot: 7.50 EUR
inside target: h3
outside target: tea-card, path starts H3 > #document-fragment > TEA-CARD
disconnected
connected
```

Reading it in order:

- Before `define` the tag is a plain `HTMLElement`; after registration the browser brings it to life.
- The order: constructor, initial attributes, `connected`.
- The outer rule `p { color: red }` did not get inside: the paragraph is blue because **inherited** properties come from the host.
- The `--accent` variable passed inside and coloured the heading.
- `::part(price)` let the price be made bold from outside.
- The document's `querySelector` does not see the inner `h3`.
- A slot shows the user's content, which stays in the ordinary DOM.
- From outside the event appears to come from `tea-card` (retargeting).
- Removing and returning calls `disconnected` and `connected` again.

In the accessibility tree there is a level-3 heading "Green tea" and a paragraph "7.50 EUR".

## What can be changed from outside

| Way | What it changes |
|---|---|
| attributes and properties | data and modes |
| CSS variables | colours, spacing |
| `::part()` | particular parts |
| slots | content |

## When to use what

A shared library for different stacks or an embeddable widget — web components. One React or Angular application — their own components are simpler. Wrappers such as Lit remove the routine.

## Try it yourself

<details>
<summary>Remove <code>observedAttributes</code>.</summary>

`attributeChangedCallback` is not called.

</details>

<details>
<summary>Remove the content with <code>slot="title"</code>.</summary>

The fallback text "Tea" appears.

</details>

<details>
<summary>Replace <code>mode: 'open'</code> with <code>'closed'</code>.</summary>

`card.shadowRoot` becomes `null` and the code after the definition fails; the reference from `attachShadow` is needed.

</details>

## Beginner mistakes

- ❌ A name without a hyphen.
- ❌ Reading child elements in the constructor.
- ❌ Subscribing to `window` without unsubscribing in `disconnectedCallback`.
- ❌ Making a button from a `div` inside a component.

## Summary

- Your own tag is a class and `customElements.define`.
- Shadow DOM isolates, but inheritance and variables pass.
- Slots and `::part` are configuration points.
- `connected` may be called more than once.

This is the last module of the track: from markup to your own elements. Forms, server rendering and frameworks are in [advanced theory](advanced.en.md).

## Related materials

- [React](../../../react/overview.en.md)
- [Accessibility](../08-accessibility/overview.en.md)

## Sources

- [MDN: Using custom elements](https://developer.mozilla.org/en-US/docs/Web/API/Web_components/Using_custom_elements)
- [MDN: Using shadow DOM](https://developer.mozilla.org/en-US/docs/Web/API/Web_components/Using_shadow_DOM)

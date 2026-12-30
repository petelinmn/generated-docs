---
title: "Web components: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Web components: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Upgrading elements

`customElements.whenDefined('tea-card')` waits for registration. While an element is undefined, `:not(:defined)` applies — this is how the flash is hidden. A property set before the upgrade shadows the class setter — it has to be "moved over" in the constructor or `connectedCallback`.

## Constructor restrictions

When created with `createElement` the constructor must not add attributes or children to the host itself; a shadow root is allowed.

## Selectors

| Selector | Where | What |
|---|---|---|
| `:host`, `:host([x])` | inside | the host |
| `::slotted(span)` | inside | direct slot content |
| `::part(name)` | outside | marked parts |
| `:defined` | anywhere | registered ones |

## Gotchas

- `::slotted` does not reach nested descendants.
- Outer rules on the host beat inner `:host` ones.
- A name is registered once per registry; a repeat is an error.
- `closed` is not protection.
- Customized built-ins (`is="…"`) are not supported everywhere.

## Trade-offs and alternatives

Isolation hampers a global theme and some accessibility and testing tools. Without shadow DOM (light DOM) styling is easier but there is no protection. Lit and Stencil simplify code.

## Code review

Bad:

```js
class TeaButton extends HTMLElement {
  connectedCallback() {
    this.innerHTML = `<div class="btn">${this.getAttribute('label')}</div>`;
    window.addEventListener('keydown', e => this.onKey(e));
  }
}
```

Comments: not a button; an attribute in `innerHTML` is XSS; the handler is never removed and is added on every connection.

Better:

```js
class TeaButton extends HTMLElement {
  #button = document.createElement('button');
  constructor() { super(); this.attachShadow({ mode: 'open', delegatesFocus: true }).append(this.#button); }
  connectedCallback() { this.#button.textContent = this.getAttribute('label'); }
}
```

## Code review checklist

- Is there a native interactive element inside?
- Are `connected` and `disconnected` symmetrical?
- Are attributes output safely?
- Are events `composed`?
- What can be configured from outside?

## Interview questions

**1. What do web components consist of?**

<details><summary>Answer</summary>

Custom elements, shadow DOM, template and slot.

</details>

**2. Why a hyphen in the name?**

<details><summary>Answer</summary>

So as not to clash with standard tags.

</details>

**3. Lifecycle methods?**

<details><summary>Answer</summary>

`constructor`, `connected`, `disconnected`, `attributeChanged`, `adopted`.

</details>

**4. Do outer styles get inside?**

<details><summary>Answer</summary>

Selectors no, inheritance and variables yes.

</details>

**5. What is retargeting?**

<details><summary>Answer</summary>

From outside the host appears as the event target.

</details>

**6. `open` versus `closed`?**

<details><summary>Answer</summary>

Whether `shadowRoot` is accessible from outside.

</details>

**7. What does `slot` do?**

<details><summary>Answer</summary>

Shows light DOM content in the needed place.

</details>

**8. Why `template`?**

<details><summary>Answer</summary>

An inert blank for cloning.

</details>

**9. How to take part in a form?**

<details><summary>Answer</summary>

`formAssociated` and `ElementInternals`.

</details>

**10. What is declarative shadow DOM?**

<details><summary>Answer</summary>

A shadow root from HTML without script.

</details>

**11. When are web components not needed?**

<details><summary>Answer</summary>

In one application with its own component model.

</details>

## Cheat sheet

- `define('tea-x', Class)` · `attachShadow` · `slot` · `::part` · `composed: true`.

## Related materials

- [CSS architecture](../13-css-architecture/overview.en.md)

## Sources

- [HTML Standard: Custom elements](https://html.spec.whatwg.org/multipage/custom-elements.html)
- [DOM Standard: Shadow trees](https://dom.spec.whatwg.org/#shadow-trees)

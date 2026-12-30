---
title: "HTML semantics: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# HTML semantics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-how-a-page-works/overview.en.md) · **Time:** ~2 h

## What this module is about

The parser builds a [DOM tree](../01-how-a-page-works/basics.en.md) from HTML. For the screen it hardly matters which elements it consists of: styles turn any block into a "button". But a Tea Shop buyer who uses a keyboard or a screen reader will not find such a button. Semantics is the meaning carried by the chosen element.

By the end you can mark up a product page so that it has structure, working links and buttons, and check that.

## Who reads the markup

Markup is read not only by those who look at the screen. A screen reader speaks the page to a blind person and lets them jump between headings and links. A person who finds a mouse hard to use moves between elements with the Tab key: the element they are on has focus and is usually outlined. A search robot understands what a page is about from its headings and links. All of them need not colours and sizes but an answer to "what is this".

The `div` (a block) and `span` (a piece of a line) elements do not answer it: they are empty containers for styles.

## A page of divs only

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop: div soup</title></head>
<body>
  <div class="header">
    <div class="logo">Tea Shop</div>
    <div class="menu"><div onclick="location.hash='catalog'">Catalog</div></div>
  </div>
  <div class="content">
    <div class="title">Green tea</div>
    <div>Price: 7.50 EUR</div>
    <div class="button" onclick="alert('added')">Add to cart</div>
  </div>
</body>
</html>
```

With a mouse everything "works". A check from the console shows the rest:

```js
const headings = document.querySelectorAll('h1, h2, h3, h4, h5, h6');
console.log('headings: ' + headings.length);
headings.forEach(h => console.log(h.localName + ' ' + h.textContent));
const focusable = [...document.querySelectorAll('*')].filter(el => el.tabIndex >= 0);
console.log('focusable: ' + focusable.map(el => el.localName + ' "' + el.textContent.trim() + '"').join(', '));
```

```text
headings: 0
focusable:
```

There are no headings and no element receives focus: the Tab key reaches neither the catalog nor the cart. For a screen reader the whole page is one piece of text.

## The same page by meaning

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop: green tea</title></head>
<body>
  <header>
    <a href="/">Tea Shop</a>
    <nav aria-label="Main">
      <ul>
        <li><a href="#catalog">Catalog</a></li>
        <li><a href="#delivery">Delivery</a></li>
      </ul>
    </nav>
  </header>
  <main>
    <article>
      <h1>Green tea</h1>
      <p>Price: <data value="7.50">7.50 EUR</data></p>
      <button type="button">Add to cart</button>
      <h2>Brewing</h2>
      <table>
        <caption>Brewing parameters</caption>
        <tr><th scope="col">Water</th><th scope="col">Time</th></tr>
        <tr><td>80 °C</td><td>2 min</td></tr>
      </table>
    </article>
  </main>
  <footer><small>Tea Shop, 2026</small></footer>
</body>
</html>
```

The same script:

```text
headings: 2
h1 Green tea
h2 Brewing
focusable: a "Tea Shop", a "Catalog", a "Delivery", button "Add to cart"
```

Four elements are reachable from the keyboard without a line of script.

## The model: two trees

From the DOM the browser builds a second tree, the accessibility tree. It keeps roles ("link", "heading", "table"), names ("Catalog") and states. Screen readers and automated tests use it.

```mermaid
flowchart LR
  HTML["HTML elements"] --> DOM["DOM tree"]
  DOM --> AX["accessibility tree: role, name, state"]
  DOM --> VIS["pixels"]
  AX --> SR["screen reader, tests"]
```

In DevTools it is visible on the Elements tab in the Accessibility pane. A fragment for the page above (a snapshot taken with Playwright):

```text
- banner:
  - link "Tea Shop"
  - navigation "Main":
    - list:
      - listitem:
        - link "Catalog"
      - listitem:
        - link "Delivery"
- main:
  - article:
    - heading "Green tea" [level=1]
    - paragraph: "Price: 7.50 EUR"
    - button "Add to cart"
    - heading "Brewing" [level=2]
    - table "Brewing parameters"
- contentinfo: Tea Shop, 2026
```

`header` became `banner`, `footer` became `contentinfo`, the table `caption` became its name. The `div` page gave a single line of text.

## The page frame

| Element | Meaning |
|---|---|
| `header` | the header of a page or section |
| `nav` | a navigation block |
| `main` | the main content, one visible per page |
| `article` | a self-contained item: product, article, review |
| `section` | a thematic section with a heading |
| `aside` | side content |
| `footer` | the footer of a page or section |

`header`, `nav`, `main`, `footer` give landmarks: a screen reader user jumps between them. If a page has two `nav`, they are told apart with `aria-label`.

## Headings

Levels form an outline: `h1` is the page topic, `h2` its sections, `h3` subsections. Levels are not skipped for looks: font size is changed in CSS. Blind users move around mostly by the list of headings.

## Link or button

| | `<a href>` | `<button>` |
|---|---|---|
| What it does | opens an address | performs an action |
| Keyboard | Enter | Enter and space |
| Middle mouse button | opens in a new tab | nothing |
| Example | "Catalog" | "Add to cart" |

An `<a>` without `href` gets no focus and is not a link. A button inside a form submits it by default (`type="submit"`), so ordinary actions are written with `type="button"`.

## Text, lists, images, tables

- `ul` — order does not matter, `ol` — it does, `dl` — "term — value" pairs.
- `strong` is importance, `em` stress; `b` and `i` highlight without that meaning.
- `img` always has `alt`: a description for a meaningful image, an empty string for a decorative one.
- `table` is for tabular data, with `caption` and `th`; for arranging blocks there are [Flexbox and Grid](../05-flexbox-and-grid/overview.en.md).

## An image and a field label

```html
<img src="tea.jpg" alt="Tin of green tea" width="200" height="200">
<label for="qty">Quantity</label>
<input id="qty" type="number" min="1" value="1">
```

`alt` is read instead of the image and shown if the file did not load. `width` and `height` reserve space before loading, so the text below does not jump. A `label` with `for` equal to the field `id` names the field: a screen reader says "Quantity", and a click on the label moves focus into the field. A hint inside the field (`placeholder`) does not replace a label: it disappears as soon as typing starts.

## When to use what

| Need | Fits | Does not fit, better |
|---|---|---|
| an action on click | `button` | `div onclick` → `button` |
| a transition | `a href` | `button` + `location` → a link |
| a collapsible block | `details` | a hand-written script |
| grouping for styles only | `div`, `span` | `section` without a heading |

The alternative to the right element is ARIA attributes (`role="button"`), but they change only the announced role: focus and keyboard have to be written by hand. More in the [accessibility module](../08-accessibility/overview.en.md).

## Try it yourself

<details>
<summary>In the div page add <code>tabindex="0"</code> to the "Add to cart" block. What changes?</summary>

The block appears in the focusable list, but Enter and space do not call `onclick`, and the "button" role is not announced.

</details>

<details>
<summary>Remove <code>aria-label</code> from <code>nav</code>.</summary>

The `navigation` landmark stays, but without the name "Main".

</details>

<details>
<summary>Replace <code>button type="button"</code> inside a form with a <code>button</code> without a type.</summary>

Clicking submits the form: the default type is `submit`.

</details>

## Beginner mistakes

- ❌ A `div` with `onclick` instead of a button.
- ❌ A heading for the sake of large text.
- ❌ An image without `alt` — the reader announces the file name.
- ❌ A table to arrange blocks.
- ❌ A link with `href="#"` for an action.

## Summary

- An element conveys meaning and gives ready behaviour.
- From the DOM an accessibility tree with roles and names is built.
- Landmarks and headings are page navigation.
- A link is a transition, a button an action.

**Next:** the structure exists, but the page looks default. Which of several CSS rules wins is [module 03](../03-css-cascade-and-selectors/overview.en.md). Dialogs and popups are in [advanced theory](advanced.en.md).

## Related materials

- [Accessibility in React](../../../react/overview.en.md)

## Sources

- [HTML: sections](https://html.spec.whatwg.org/multipage/sections.html)
- [MDN: HTML elements reference](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements)
- [MDN: The button element](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/button)

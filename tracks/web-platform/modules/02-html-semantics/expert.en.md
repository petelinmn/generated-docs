---
title: "HTML semantics: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# HTML semantics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Content model

The standard sets what may be inside an element: "flow", "phrasing", "interactive" content. The parser fixes a violation by rearranging the tree.

```html
<p id="a">text<div>block</div></p>
<div id="b"/><span>after</span>
<table><tr><td>1</td></tr></table>
<ul><li>a<li>b</ul>
<a href="/x"><a href="/y">n</a></a>
```

What the DOM gets:

- `<p id="a">text</p><div>block</div><p></p>` — the `div` closed the paragraph;
- `<div id="b">` stayed open: the slash means nothing, the following text is inside;
- the table got a `tbody`;
- each `li` is closed by the next one;
- the second link closed the first.

## Roles that depend on context

- A `header` directly in `body` is `banner`; inside `article` it is not.
- A `section` without a name is not announced as `region`; `section aria-label="Reviews"` is.
- `img alt=""` is excluded from the accessibility tree, `alt="Tea tin"` gives `img "Tea tin"`.
- `input type="checkbox"` takes its name from the associated `label`.
- `details` appears as a group named by `summary`.

## Reference

| Group | Elements |
|---|---|
| frame | `header nav main article section aside footer` |
| headings | `h1`–`h6`, `hgroup` |
| text blocks | `p ul ol li dl dt dd blockquote pre figure hr div` |
| inline | `a strong em code kbd time data abbr mark small span br` |
| interactive | `a[href] button input select textarea details dialog` |
| tables | `table caption thead tbody tfoot tr th td` |
| embedded | `img picture video audio iframe svg canvas` |

Global attributes: `id`, `class`, `lang`, `dir`, `title`, `hidden`, `tabindex`, `inert`, `data-*`. `tabindex="0"` adds an element to the tab order, `-1` allows focus from script only, positive values break the order. `inert` switches a subtree off for mouse, keyboard and screen readers.

## Gotchas

- `title` does not replace a label: it cannot be seen on a touch screen.
- `hidden` is overridden by a `display` style.
- A `<button>` without `type` in a form submits it.
- The heading outline by `section` nesting is not implemented by browsers: only the `h` number sets the level.

## Trade-offs and alternatives

Component libraries draw their own dialogs and lists for the sake of appearance. The price is repeating focus, keyboard and roles. Built-in elements give this for free but are styled within limits; [web components](../18-web-components/overview.en.md) are a way to package your own element.

## Code review

Bad:

```html
<div class="btn" onclick="buy()">Buy</div>
<div class="h">Reviews</div>
<img src="tea.jpg">
<a href="#" onclick="openFilters()">Filters</a>
```

Comments: the button is unreachable from the keyboard; the heading is not a heading; no `alt`; a link is used for an action.

Better:

```html
<button type="button" id="buy">Buy</button>
<h2>Reviews</h2>
<img src="tea.jpg" alt="Tin of green tea">
<button type="button" popovertarget="filters">Filters</button>
```

## Code review checklist

- Are actions `button` and transitions `a href`?
- Is there a `main` and meaningful landmarks?
- Do headings form an outline?
- Do images have `alt` and fields a `label`?
- Is there no `role` where an element exists?

## Interview questions

**1. Why semantics if there is CSS?**

<details><summary>Answer</summary>

Behaviour, accessibility, search: all come from the element's meaning, not its look.

</details>

**2. `section` versus `div`?**

<details><summary>Answer</summary>

`section` is a thematic section with a heading; `div` carries no meaning.

</details>

**3. `article` versus `section`?**

<details><summary>Answer</summary>

An `article` makes sense on its own, outside the page.

</details>

**4. What is the accessibility tree?**

<details><summary>Answer</summary>

Roles, names and states built by the browser from the DOM.

</details>

**5. How does `b` differ from `strong`?**

<details><summary>Answer</summary>

`strong` means importance, `b` only highlighting.

</details>

**6. When `alt=""`?**

<details><summary>Answer</summary>

For a decorative image.

</details>

**7. What does `inert` do?**

<details><summary>Answer</summary>

Switches a subtree off for interaction and the accessibility tree.

</details>

**8. `show()` and `showModal()`?**

<details><summary>Answer</summary>

The second makes the rest of the page unavailable and supports Esc.

</details>

**9. Why is `<div/>` not an empty element?**

<details><summary>Answer</summary>

In HTML the self-closing syntax is ignored for ordinary elements.

</details>

**10. The first rule of ARIA?**

<details><summary>Answer</summary>

Do not use ARIA if a fitting HTML element exists.

</details>

**11. What is a positive `tabindex` and why is it bad?**

<details><summary>Answer</summary>

It takes the element out of document order; the tab order becomes unpredictable.

</details>

## Cheat sheet

- Transition — `a`, action — `button`.
- Frame — `header nav main footer`.
- `dialog` asks, `popover` hints, `details` expands.

## Related materials

- [Accessibility](../08-accessibility/overview.en.md)

## Sources

- [HTML: content models](https://html.spec.whatwg.org/multipage/dom.html#content-models)
- [ARIA in HTML](https://www.w3.org/TR/html-aria/)

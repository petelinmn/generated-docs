---
title: "Accessibility: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Accessibility: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-html-semantics/overview.en.md), [module 07](../07-forms/overview.en.md) · **Time:** ~3 h

## What this module is about

A Tea Shop buyer may not see the screen, may not hold a mouse, may tell colours apart worse than others, or may simply stand in bright sun with a phone. If the "Add to cart" button answers only to clicks and is pale grey, some people will not buy tea. [Module 02](../02-html-semantics/basics.en.md) showed that the browser builds an accessibility tree from HTML. Here is what goes beyond choosing elements.

By the end you can go through a page with a keyboard alone, check element names and contrast and fix what you find.

## The model: four questions

The international standard WCAG (Web Content Accessibility Guidelines) groups requirements under four principles.

```mermaid
flowchart LR
  P["Perceivable: can I perceive it?"] --> O["Operable: can I operate it?"]
  O --> U["Understandable: do I understand it?"]
  U --> R["Robust: do tools understand it?"]
```

| Principle | Example on the tea page |
|---|---|
| perceivable | text instead of a picture, enough contrast |
| operable | everything reachable from the keyboard |
| understandable | a form error written in words |
| robust | correct roles and names |

Requirements have three levels: A, AA and AAA. AA is the usual target.

## Keyboard

`Tab` moves to the next interactive element, `Shift+Tab` to the previous one, `Enter` and space press. The order follows the DOM.

```html
<button style="order:2">A</button>
<div style="display:flex"><button style="order:2">first in DOM</button><button style="order:1">second in DOM</button></div>
<button tabindex="3">tabindex 3</button>
<div tabindex="0">div0</div><div tabindex="-1">div-1</div>
<div inert><button>inert</button></div><button disabled>disabled</button>
```

Five presses of `Tab`:

```text
order 2: tabindex 3 -> A -> first in DOM -> second in DOM -> div0
```

- A positive `tabindex` pulled the element to the front — that is why it is not used.
- CSS `order` swapped buttons on screen but not in the tab order.
- `tabindex="0"` made a `div` focusable, `-1` did not (script only).
- `inert` and `disabled` are excluded.

## Visible focus

A keyboard user must see where they are. The browser draws an outline by itself. The `:focus-visible` pseudo-class applies when the outline is really needed:

```html
<button id="a">A</button><button id="c">B</button><input id="t">
```

```text
click a: focus-visible=false
Tab c: focus-visible=true
click t: focus-visible=true
```

A click on a button does not cause an outline, moving with a key does, a text field always gets one. So instead of `outline: none` write your own style:

```css
:focus-visible { outline: 3px solid darkblue; outline-offset: 2px; }
```

## The name of an element

A screen reader announces a role and a name: "button, Close". Where the name comes from:

```html
<button type="button"><svg width="16" height="16" aria-hidden="true"></svg></button>
<button type="button" aria-label="Close"><svg width="16" height="16" aria-hidden="true"></svg></button>
<button type="button"><img src="cart.png" alt="Cart"> <span>2</span></button>
<label for="q">Search</label><input id="q" placeholder="green tea">
<input placeholder="Email">
<a href="#x" aria-label="Green tea details">More</a>
<p id="hint">5 digits</p><label>Zip <input aria-describedby="hint" aria-invalid="true"></label>
<div role="button">fake</div>
<div style="display:none">none</div><div aria-hidden="true">decor</div><span style="position:absolute;clip-path:inset(50%);width:1px;height:1px;overflow:hidden">visually hidden text</span>
<div role="status" id="live"></div>
```

The accessibility tree of this page (shortened, a Playwright snapshot):

```text
- button
- button "Close"
- button "Cart 2"
- text: Search
- textbox "Search"
- textbox "Email"
- link "Green tea details"
- paragraph: 5 digits
- text: Zip
- textbox "Zip" [invalid]
- button "fake"
- text: visually hidden text
- status
```

Reading it:

- The first button has no name: the user hears only "button".
- A name is made from content (`Cart 2`), from `label`, from `aria-label`; the latter replaces the visible text "More".
- `placeholder` gave the name "Email", but that is a fallback: it disappears on typing.
- `display:none` and `aria-hidden` removed content; the visually hidden trick kept text for screen readers while hiding it from the screen.
- `div role="button"` looks like a button to a screen reader but is not reached by `Tab`.

Tabbing through this whole page: `button -> button -> button -> input#q -> input -> a -> input` — "fake" is not there.

## Contrast

Contrast is the ratio of luminances of text and background from 1 : 1 to 21 : 1.

| Colours | Ratio | AA for normal text (4.5) |
|---|---|---|
| black on white | 21.00 | yes |
| `#767676` on white | 4.54 | yes |
| `#999999` on white | 2.85 | no |
| white on `darkgreen` | 7.44 | yes |
| white on `lightgreen` | 1.42 | no |

For large text (from 24px, or 18.66px bold) 3 : 1 is enough. DevTools shows the ratio in the colour picker. Meaning is not conveyed by colour alone: add error text to a red field border.

## When to use what

| Task | Fits | Does not fit |
|---|---|---|
| an icon button | `aria-label` or hidden text | `title` only |
| a decorative icon | `aria-hidden="true"` | the name "icon" |
| an "added" message | `role="status"` | `alert()` |
| a custom widget | a ready HTML element | a `div` with `role` |

## How to check

1. Put the mouse aside and place an order with the keyboard.
2. Zoom to 200%.
3. Look at the accessibility tree in DevTools.
4. Run Lighthouse or axe: they find part of the mistakes, not all.
5. Go through the key scenario with a screen reader (Narrator, NVDA, VoiceOver).

## Try it yourself

<details>
<summary>Add <code>title="Menu"</code> to the first button.</summary>

A name appears, but the tooltip is unavailable to touch and keyboard; `aria-label` or text is more reliable.

</details>

<details>
<summary>Write <code>button:focus { outline: none }</code> and tab through the page.</summary>

It becomes unclear where focus is.

</details>

<details>
<summary>Put <code>aria-hidden="true"</code> on a block with a button.</summary>

The button stays in the `Tab` order but the screen reader says nothing about it — never do this.

</details>

## Beginner mistakes

- ❌ A removed focus outline.
- ❌ An icon button without a name.
- ❌ An error shown by colour only.
- ❌ Believing that a green report of a checker means accessibility.

## Summary

- Keyboard, name, visible focus and contrast are the basis.
- The tab order is set by the DOM.
- HTML gives accessibility for free; ARIA supplements.
- Tools do not find everything, a manual check is required.

**Next:** the page is understandable to people; now what the browser does to draw it — [module 09](../09-browser-rendering/overview.en.md). Focus in single-page applications and announcements are in [advanced theory](advanced.en.md).

## Related materials

- [Responsive design](../06-responsive-design/overview.en.md)

## Sources

- [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- [WCAG: Contrast (Minimum)](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)
- [MDN: Accessibility](https://developer.mozilla.org/en-US/docs/Web/Accessibility)

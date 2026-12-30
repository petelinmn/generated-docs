---
title: "HTML semantics: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# HTML semantics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Dialog

A `dialog` opened with `showModal()` blocks the rest of the page, moves focus inside and closes with Esc.

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Cart</title></head>
<body>
  <button type="button" id="open">Remove item</button>
  <dialog id="confirm" aria-labelledby="t">
    <h2 id="t">Remove green tea?</h2>
    <form method="dialog">
      <button value="cancel" autofocus>Cancel</button>
      <button value="remove">Remove</button>
    </form>
  </dialog>
  <button popovertarget="help">Delivery help</button>
  <div id="help" popover>Delivery takes 2–3 days.</div>
  <script>
    const dialog = document.querySelector('#confirm');
    document.querySelector('#open').addEventListener('click', () => dialog.showModal());
    dialog.addEventListener('close', () => console.log('closed with: ' + JSON.stringify(dialog.returnValue)));
  </script>
</body>
</html>
```

A session: open, press Esc, open again and press Remove. Focus and events:

```text
focus: Cancel
open=true modal=true
closed with: ""
focus after Esc: Remove item
closed with: "remove"
```

A form with `method="dialog"` closes the window without submitting and puts the `value` of the pressed button into `returnValue`. After closing, focus returned to the button that opened the dialog. `autofocus` is on the safe action.

## Popover

The `popover` attribute and `popovertarget` on a button from the same example give a popup with no script:

```text
popover open: true
popover open: false
```

The second value was taken after Esc. Unlike a modal dialog, a popover does not block the page and closes on a click outside. The choice: an answer is required — `dialog`, a hint or menu — `popover`.

## A collapsible block

```html
<details>
  <summary>More</summary>
  Long description of the tea.
</details>
```

`summary` receives focus and expands the content without a script. The `open` attribute sets the initial state.

## Elements for data

| Element | For |
|---|---|
| `time datetime="2026-12-30"` | a date in machine format |
| `data value="7.50"` | a value behind the visible text |
| `figure` + `figcaption` | an illustration with a caption |
| `address` | contacts of the author of the material |
| `code`, `kbd`, `samp` | code, keys, program output |

## Best practices

- HTML by meaning first, styles after; with CSS off the page should still read.
- One `main`; headings without skipped levels.
- Link names make sense out of context: not "here" but "delivery terms".
- Check the accessibility tree, not only the look.

## Common mistakes

- ❌ `dialog.show()` where blocking is needed — that is a non-modal window.
- ❌ An interactive element inside an interactive one (a button in a link).
- ❌ A `role` on top of a fitting element (`<button role="button">`).

## Related materials

- [Forms](../07-forms/overview.en.md)

## Sources

- [HTML: the dialog element](https://html.spec.whatwg.org/multipage/interactive-elements.html#the-dialog-element)
- [MDN: Popover API](https://developer.mozilla.org/en-US/docs/Web/API/Popover_API)

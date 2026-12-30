---
title: "How a page works"
lang: en
track: web-platform
kind: module
doc: overview
slug: 01-how-a-page-works
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# How a page works

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A browser receives text over the network, builds a tree of objects from it and draws the page from that tree. Scripts change the tree and the screen follows. The module explains this path: without it styles, performance and frameworks are hard to understand.

## Key ideas

- HTML is text; the DOM (Document Object Model) is a tree of objects built from it.
- The parser does not reject errors, it repairs them by the rules of the standard.
- A plain `<script>` stops parsing; `defer`, `async` and `type="module"` do not.
- `DOMContentLoaded` means the tree is ready; `load` means resources are loaded too.
- Without `<!doctype html>` quirks mode switches on.
- DevTools shows the tree and the network as the browser sees them.

## Minimal example

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop</title></head>
<body><h1>Tea Shop</h1></body>
</html>
```

## When you need it

- ✅ The page "flickers", a script does not find an element, the layout differs from the source.
- ✅ Before learning CSS, performance and any framework.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | request, parsing, DOM, scripts, DevTools |
| [2. Advanced](advanced.en.md) | script execution order, encoding, quirks mode, live collections |
| [3. Expert](expert.en.md) | the parsing algorithm, the event loop, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 01-how-a-page-works level 5` |
| 6. Tests | not generated yet — `/learn web-platform 01-how-a-page-works level 6` |

## Related materials

- Next: [02 · HTML semantics](../02-html-semantics/overview.en.md)
- The scripting language: [JavaScript](../../../javascript/overview.en.md)
- What happens on the network: [networks](../../../networks/overview.en.md)

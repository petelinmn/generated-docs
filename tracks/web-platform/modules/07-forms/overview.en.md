---
title: "Forms"
lang: en
track: web-platform
kind: module
doc: overview
slug: 07-forms
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Forms

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A form is how a page passes data to a server. The browser itself collects field values, checks them, encodes and sends them; a script is needed only where that is not enough.

## Key ideas

- Only fields with a `name` are submitted.
- `GET` puts data into the address, `POST` into the request body.
- `required`, `type`, `min`, `pattern` give validation without a script.
- Every field has a `label`.
- Validation in the browser helps the user but does not protect the server.

## Minimal example

```html
<form action="/order" method="post">
  <label>Email <input name="email" type="email" required></label>
  <button>Order</button>
</form>
```

## When you need it

- ✅ Any input: search, sign-in, order.
- ❌ An action without data — a button or a link is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | fields and labels, names, GET and POST submission, built-in validation |
| [2. Advanced](advanced.en.md) | the validation API, FormData, submitter, sending from script |
| [3. Expert](expert.en.md) | the submission algorithm, encodings, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 07-forms level 5` |
| 6. Tests | not generated yet — `/learn web-platform 07-forms level 6` |

## Related materials

- Before: [06 · Responsive design](../06-responsive-design/overview.en.md)
- Next: [08 · Accessibility](../08-accessibility/overview.en.md)
- [06 · Forms (Vue)](../../../vue/modules/06-forms/overview.en.md)

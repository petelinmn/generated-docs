---
title: "Forms: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Forms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The submission algorithm

1. Check whether `novalidate` or `formnovalidate` skips validation.
2. Constraint validation; the first invalid field gets focus and a message.
3. The `submit` event; `preventDefault()` cancels the rest.
4. Building the list of pairs; the `formdata` event.
5. Encoding by `enctype` and navigation to `action`.

## Encodings

| `enctype` | For |
|---|---|
| `application/x-www-form-urlencoded` | the default |
| `multipart/form-data` | files |
| `text/plain` | debugging |

## Implicit submission

Enter in a text field submits the form through the first submit button in document order — so button order matters.

## Button attributes

`formaction`, `formmethod`, `formenctype`, `formnovalidate`, `formtarget` change behaviour for one button. The `form="id"` attribute ties a field outside the form to it.

## Gotchas

- `disabled` is not sent, `readonly` is.
- All fields inside `fieldset disabled` are disabled.
- `maxlength` limits user input, not assignment from script.
- `name="submit"` shadows the `form.submit` method.
- An empty file in `multipart` still creates a part.
- A double click sends two requests: the server must be idempotent.

## Security

Any client check can be bypassed with a direct request. State-changing requests are protected against CSRF — see [application security](../../../application-security/overview.en.md).

## Trade-offs and alternatives

A framework's controlled fields keep state in code and give flexibility at the price of code and re-renders; a native form with `FormData` is simpler and works without a script.

## Code review

Bad:

```html
<div>
  <input placeholder="Email" id="e">
  <input placeholder="Zip" type="number">
  <div class="btn" onclick="send()">Order</div>
</div>
```

Comments: no `form`, Enter does not work; no `name` or `label`; a postal code as a number loses the leading zero; the button is not a button.

Better:

```html
<form action="/order" method="post">
  <label>Email <input name="email" type="email" autocomplete="email" required></label>
  <label>Zip <input name="zip" inputmode="numeric" pattern="\d{5}" autocomplete="postal-code"></label>
  <button>Order</button>
</form>
```

## Code review checklist

- Is there a `form` and a submit button?
- Do all fields have `name` and `label`?
- Are the method and `enctype` right?
- Is validation repeated on the server?
- Is the changing request protected from CSRF and repeats?

## Interview questions

**1. GET versus POST in a form?**

<details><summary>Answer</summary>

Data in the address versus the body; GET does not change state.

</details>

**2. What is not submitted?**

<details><summary>Answer</summary>

Without `name`, `disabled`, unchecked flags, buttons not pressed.

</details>

**3. `submit()` versus `requestSubmit()`?**

<details><summary>Answer</summary>

The first bypasses validation and the event.

</details>

**4. How to send a file?**

<details><summary>Answer</summary>

`method="post"` and `multipart/form-data`.

</details>

**5. `readonly` versus `disabled`?**

<details><summary>Answer</summary>

The first is sent and can be focused.

</details>

**6. What does `setCustomValidity('')` do?**

<details><summary>Answer</summary>

Clears the custom error.

</details>

**7. Why not `number` for a postal code?**

<details><summary>Answer</summary>

It is a string of digits, not a number.

</details>

**8. `:invalid` and `:user-invalid`?**

<details><summary>Answer</summary>

The second waits for interaction.

</details>

**9. What happens on Enter?**

<details><summary>Answer</summary>

Implicit submission with the first button.

</details>

**10. Is server validation needed?**

<details><summary>Answer</summary>

Always.

</details>

**11. What is progressive enhancement of a form?**

<details><summary>Answer</summary>

It works without a script and is nicer with one.

</details>

## Cheat sheet

- `form` + `name` + `label` + `button`.
- Search — GET, change — POST.

## Related materials

- [Browser security](../17-browser-security/overview.en.md)

## Sources

- [HTML: constraints](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#constraints)
- [HTML: implicit submission](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#implicit-submission)

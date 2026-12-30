---
title: "Forms: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Forms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-html-semantics/overview.en.md), [module 06](../06-responsive-design/overview.en.md) · **Time:** ~2.5 h

## What this module is about

The Tea Shop catalog is shown, what remains is to take an order: an email address, a quantity, a delivery method. The `form` element does all of this. Without knowing its rules data "gets lost", the button sends the wrong thing, and validation is rewritten in script.

By the end you can build an order form, predict what the server receives and switch on built-in validation.

## The model: a paper form and an envelope

A form is a paper form. Boxes that have names (`name`) are copied into an envelope, nameless boxes stay on the desk. The method decides whether the content is written on the envelope (`GET`, in the address) or put inside (`POST`, in the body).

```mermaid
sequenceDiagram
  participant U as user
  participant B as browser
  participant S as server
  U->>B: press submit button
  B->>B: check constraints
  B->>B: collect name=value pairs
  B->>S: GET with query, or POST with body
  S->>B: new page
```

## What goes to the server

Three forms and a small server that prints the request:

```html
<form action="/order"><input name="q" value="зелёный чай"><button>go</button></form>
<form action="/order" method="post"><input name="q" value="green tea & more"><button>go</button></form>
<form action="/order" method="post"><input type="file" name="f"><button>go</button></form>
```

Pressing the button in each gives (in the third the file `a.txt` is chosen):

```text
GET /order?q=%D0%B7%D0%B5%D0%BB%D1%91%D0%BD%D1%8B%D0%B9+%D1%87%D0%B0%D0%B9 | type=- | body=
POST /order | type=application/x-www-form-urlencoded | body=q=green+tea+%26+more
POST /order | type=application/x-www-form-urlencoded | body=f=a.txt
```

- `GET`: pairs in the query string; Russian letters are encoded as UTF-8 bytes, a space became `+`. Such an address can be saved and shared — good for search.
- `POST`: the same rules but in the body; `&` inside a value is escaped as `%26`.
- The third form lost the file: only the name was sent. Files need `enctype="multipart/form-data"`.

## Which fields are collected

```html
<!doctype html>
<meta charset="utf-8">
<form id="order" action="/order" method="post">
  <label>Email <input name="email" type="email" required></label>
  <label>Quantity <input name="qty" type="number" min="1" max="10" value="1"></label>
  <label>Zip <input name="zip" pattern="\d{5}" inputmode="numeric"></label>
  <label><input type="checkbox" name="gift"> Gift wrap</label>
  <label><input type="radio" name="delivery" value="post" checked> Post</label>
  <label><input type="radio" name="delivery" value="courier"> Courier</label>
  <input name="note" value="hi" disabled>
  <input value="no name">
  <button name="action" value="buy">Buy</button>
</form>
<script>
const form = document.querySelector('#order');
const el = form.elements;
const data = () => new URLSearchParams(new FormData(form)).toString();
console.log('data: ' + data());
console.log('valid: ' + form.checkValidity());
console.log('email: valueMissing=' + el.email.validity.valueMissing);
el.email.value = 'anna';
console.log('email typeMismatch=' + el.email.validity.typeMismatch);
el.email.value = 'anna@example.com';
el.qty.value = '12'; el.zip.value = '12a';
console.log(`qty rangeOverflow=${el.qty.validity.rangeOverflow}, zip patternMismatch=${el.zip.validity.patternMismatch}`);
el.qty.value = '2'; el.zip.value = ''; el.gift.checked = true;
console.log('valid: ' + form.checkValidity());
console.log('data: ' + data());
</script>
```

`FormData` collects the same pairs the browser would send:

```text
data: email=&qty=1&zip=&delivery=post
valid: false
email: valueMissing=true
email typeMismatch=true
qty rangeOverflow=true, zip patternMismatch=true
valid: true
data: email=anna%40example.com&qty=2&zip=&gift=on&delivery=post
```

Reading it:

- Empty fields are submitted with an empty value.
- An unchecked `checkbox` is not submitted at all; a checked one without `value` sends `on`.
- Of radio buttons sharing a `name` one is sent.
- A `disabled` field and a field without `name` are not sent.
- A button gets into the data only if it submits.
- An empty `zip` passes validation: `pattern` does not make a field required.

## Field types

| `type` | What it gives |
|---|---|
| `text`, `search`, `tel`, `url` | a string; a fitting keyboard on a phone |
| `email` | format check |
| `number` | arrows, `min`, `max`, `step` |
| `password` | hidden input |
| `date`, `time` | date and time picking |
| `checkbox`, `radio` | a flag and a single choice |
| `file` | file choice |

Besides `input` there are `textarea`, `select` and `button`. For a postal code or card number take `type="text"` with `inputmode="numeric"`: these are not numbers, and a leading zero must survive.

## Labels and comfort

```html
<fieldset>
  <legend>Delivery</legend>
  <label><input type="radio" name="delivery" value="post"> Post</label>
  <label><input type="radio" name="delivery" value="courier"> Courier</label>
</fieldset>
<label for="mail">Email</label>
<input id="mail" name="email" type="email" autocomplete="email" required>
```

`fieldset` with `legend` names a group. `autocomplete` lets the browser fill in saved data.

## When to use what

| Need | Fits |
|---|---|
| search, filters | `method="get"` |
| changing data | `method="post"` |
| simple validation | attributes |
| checks across fields | `setCustomValidity` |
| sending without reload | the `submit` event and `fetch` |

## Try it yourself

<details>
<summary>Remove <code>name</code> from the email field.</summary>

It will be missing from the data although the `required` check stays.

</details>

<details>
<summary>Add <code>value="yes"</code> to the checkbox.</summary>

A checked one sends `gift=yes`.

</details>

<details>
<summary>Add <code>enctype="multipart/form-data"</code> to the third form.</summary>

The body consists of parts, and part `f` holds the file content.

</details>

## Beginner mistakes

- ❌ A field without `name`.
- ❌ `placeholder` instead of `label`.
- ❌ Changing data through `GET`.
- ❌ Trusting browser validation on the server.

## Summary

- `name=value` pairs of enabled fields are sent.
- The method and `enctype` define where and how.
- Attributes validate without a script.
- A `label` is mandatory.

**Next:** the form works with a mouse; whether everyone can fill it in is [module 08](../08-accessibility/overview.en.md). Controlling validation from script is in [advanced theory](advanced.en.md).

## Related materials

- [Networks: HTTP](../../../networks/overview.en.md)

## Sources

- [MDN: Web forms](https://developer.mozilla.org/en-US/docs/Learn_web_development/Extensions/Forms)
- [HTML: form submission](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#form-submission-algorithm)
- [MDN: Constraint validation](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Constraint_validation)

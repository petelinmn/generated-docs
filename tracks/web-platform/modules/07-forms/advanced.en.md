---
title: "Forms: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Forms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The validation API

A field has a `validity` object with flags, a `validationMessage` string and the methods `checkValidity()`, `reportValidity()`, `setCustomValidity()`.

```js
el.zip.setCustomValidity('We do not deliver there');
console.log('valid: ' + form.checkValidity() + ', message: ' + el.zip.validationMessage);
el.zip.setCustomValidity('');
```

```text
valid: false, message: We do not deliver there
```

A custom message keeps the field invalid until it is reset with an empty string.

## The submit event

For the form from the basics:

```js
let log = [];
form.addEventListener('invalid', e => log.push('invalid ' + e.target.name), true);
form.addEventListener('submit', e => { e.preventDefault(); log.push('submit, submitter=' + e.submitter?.value + ', data=' + new URLSearchParams(new FormData(form, e.submitter)).toString()); });
el.email.value = '';
form.requestSubmit(); el.email.value = 'a@b.co'; form.requestSubmit(form.querySelector('button'));
console.log(log.join('\n'));
```

```text
invalid email
submit, submitter=buy, data=email=a%40b.co&qty=2&zip=&gift=on&delivery=post&action=buy
```

- With an invalid form there is no `submit`: instead the field gets `invalid`.
- `FormData(form, submitter)` adds the pair of the pressed button.
- `requestSubmit()` behaves like a button press; `form.submit()` skips validation and the event.

## Numbers

A field's `value` is always a string; `valueAsNumber` gives a number. Text that is not a number cannot be assigned: Edge prints a console warning and `value` becomes empty.

## Sending from script

```js
form.addEventListener('submit', async e => {
  e.preventDefault();
  const response = await fetch(form.action, { method: form.method, body: new URLSearchParams(new FormData(form, e.submitter)) });
  if (!response.ok) document.querySelector('#status').textContent = 'Order failed';
});
```

Without the script the form still works — that is progressive enhancement. Passing `FormData` directly gives `multipart/form-data`.

## State styles

`:user-invalid` applies after the user has interacted, so an empty form does not turn red at once; `:invalid` applies from the first render.

## Best practices

- The right `type`, `autocomplete`, `inputmode`.
- An error as text next to the field, linked with `aria-describedby`.
- Do not disable the submit button until input is "perfect".

## Common mistakes

- ❌ Handling the button's `click` instead of `submit`.
- ❌ Forgetting to reset `setCustomValidity`.

## Related materials

- [JavaScript](../../../javascript/overview.en.md)

## Sources

- [MDN: FormData() constructor](https://developer.mozilla.org/en-US/docs/Web/API/FormData/FormData)
- [MDN: requestSubmit](https://developer.mozilla.org/en-US/docs/Web/API/HTMLFormElement/requestSubmit)
- [MDN: :user-invalid](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Selectors/:user-invalid)

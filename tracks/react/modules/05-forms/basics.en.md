---
title: "Forms: basics"
lang: en
track: react
kind: module
doc: basics
slug: 05-forms
part: 1
tags: [react, forms, controlled-components, validation, form-data]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Forms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state and events](../03-state-and-events/overview.en.md) · **Time:** ~2 h

## What this module is about

State from [module 03](../03-state-and-events/basics.en.md) can already store a number. A form is the main way to get data from a user: an email, a delivery address, agreement with terms. By the end of the module the reader can:

- build controlled fields (the value is stored in state) and uncontrolled ones (the browser stores the value and data is read through `FormData`);
- work with checkboxes, radio buttons, lists and text areas;
- link fields with labels (`label`, `useId`) and compute errors from state.

## The model: a form with two ways to fill it

A **controlled** field is a form rewritten by a secretary: each keystroke goes through a handler and the secretary (state) decides what to show. An **uncontrolled** field is a form filled by the visitor themselves; the data is collected on submit. The first way gives full control (live validation, formatting, button blocking), the second is simpler and cheaper. A value that can be computed from state (an error, button availability) is not stored separately.

```mermaid
flowchart LR
  K[keystroke] --> H["onChange handler"]
  H --> S["state: email"]
  S --> R["render: show value, error, button state"]
  R --> I["input shows the state value"]
```

## Controlled fields

```tsx
function Upper() {
  const [v, setV] = useState('');
  return <input value={v} onChange={e => setV(e.target.value.toUpperCase())} />;
}
// typing "abc" shows "ABC"
```

State holds the value; every keystroke goes through `onChange`, and the field shows whatever state says. Update it synchronously, or the caret may jump.

## Uncontrolled fields

```tsx
function Search() {
  function submit(e: SubmitEvent<HTMLFormElement>) {     // SubmitEvent from 'react'
    e.preventDefault();
    const data = new FormData(e.currentTarget);
    console.log(data.get('q'));
  }
  return <form onSubmit={submit}><input name="q" defaultValue="" /><button>go</button></form>;
}
```

The browser keeps the value. `defaultValue` sets only the starting one. Fields need a `name` to appear in `FormData`.

## Every control

```tsx
<input type="checkbox" checked={agree} onChange={e => setAgree(e.target.checked)} />
<input type="radio" name="plan" value="pro" checked={plan === 'pro'} onChange={e => setPlan(e.target.value)} />
<select value={city} onChange={e => setCity(e.target.value)}>...</select>
<select multiple value={tags} onChange={e => setTags(Array.from(e.target.selectedOptions, o => o.value))}>...</select>
<textarea value={bio} onChange={e => setBio(e.target.value)} />
```

Checkboxes and radio buttons use `checked`; `select` and `textarea` use `value` (no `selected` attribute, no text between tags). A `multiple` select takes an array.

## Labels

Every field needs a label: wrap the input in `<label>`, or link them by id. `useId` makes ids that do not collide when the component appears several times.

```tsx
function Field({ label }: { label: string }) {
  const id = useId();
  return <><label htmlFor={id}>{label}</label><input id={id} /></>;
}
// <label for="_R_1_">A</label><input id="_R_1_"/><label for="_R_2_">B</label><input id="_R_2_"/>
```

## A scenario: a checkout form

The order form has a text field, a list and a checkbox. The error and the availability of the button are computed from state during render ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useId, useState, type FormEvent } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

function Field({ label, children }: { label: string; children: (id: string) => React.ReactNode }) {
  const id = useId();                     // a unique id: the label and the input are linked
  return <div><label htmlFor={id}>{label}</label>{children(id)}</div>;
}

function Checkout({ onOrder }: { onOrder: (order: object) => void }) {
  const [email, setEmail] = useState('');
  const [delivery, setDelivery] = useState('post');
  const [agree, setAgree] = useState(false);

  // Derived data is computed during render: no separate "errors" state
  const emailError = email.includes('@') ? '' : 'enter a valid email';
  const canSubmit = !emailError && agree;

  function submit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();                   // no page reload
    onOrder({ email, delivery, agree });
  }

  return (
    <form onSubmit={submit}>
      <Field label="Email">{(id) => <input id={id} value={email} onChange={(e) => setEmail(e.target.value)} />}</Field>
      <p role="alert">{email && emailError}</p>
      <Field label="Delivery">
        {(id) => (
          <select id={id} value={delivery} onChange={(e) => setDelivery(e.target.value)}>
            <option value="post">Post</option>
            <option value="courier">Courier</option>
          </select>
        )}
      </Field>
      <Field label="I agree">{(id) => <input id={id} type="checkbox" checked={agree} onChange={(e) => setAgree(e.target.checked)} />}</Field>
      <button disabled={!canSubmit}>Order</button>
    </form>
  );
}

const orders: object[] = [];
render(<Checkout onOrder={(o) => orders.push(o)} />);
const button = screen.getByText('Order') as HTMLButtonElement;
const status = () => console.log(`button disabled=${button.disabled}, alert="${screen.getByRole('alert').textContent}"`);

status();
fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'ann' } });
status();
fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'ann@shop.test' } });
status();
fireEvent.click(screen.getByLabelText('I agree'));          // a checkbox: checked, not value
fireEvent.change(screen.getByLabelText('Delivery'), { target: { value: 'courier' } });
status();
fireEvent.submit(button.closest('form')!);
console.log('submitted:', JSON.stringify(orders));
```

```text
button disabled=true, alert=""
button disabled=true, alert="enter a valid email"
button disabled=true, alert=""
button disabled=false, alert=""
submitted: [{"email":"ann@shop.test","delivery":"courier","agree":true}]
```

### Walkthrough

- All three fields are controlled: the value is stored in state and `onChange` updates it. A field shows what state says so it can be controlled from code (reset, formatting, validation).
- The error and the `canSubmit` flag are not stored in state: they are computed from `email` and `agree` on every render and cannot get out of sync. For “ann” the message appeared, for “ann@shop.test” it disappeared and the button became available only after the agreement (a checkbox is read through `checked` and not `value`).
- `useId` provided unique ids so `getByLabelText` found the fields by their label: the `label`–`input` link is needed by people with screen readers too.
- `preventDefault` cancelled the page reload and the data went to `onOrder`; the output shows the final order with all three values.
- If the form data is needed only on submit without validation as the user types, uncontrolled fields and `FormData` are enough ([the section above](#uncontrolled-fields)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| validation, formatting, dependent fields as the user types | controlled fields | uncontrolled |
| a simple form, data needed only on submit | uncontrolled + `FormData` | ten `useState` |
| a complex form (dozens of fields, nested arrays) | a form library (React Hook Form, Formik) | by hand |
| a validation schema shared by client and server | zod, Valibot | checks in handlers |
| a form submitted to a server with a pending state | form actions ([module 13](../13-actions/basics.en.md)) | a manual `fetch` in `onSubmit` |

Comparison with analogues: Controlled fields re-render the component on every keystroke which is unnoticeable for small forms and slows large ones; uncontrolled ones do not re-render it. Form libraries take over field registration and validation. Native HTML features (`required`, `type="email"`, `pattern`) give validation without code and work together with React. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `value={email}` is left without `onChange`?
2. How to find out in a handler whether a checkbox is checked?
3. What changes if the error is stored in a separate `useState`?

<details>
<summary>Answers</summary>

1. The field becomes read-only: input does not change state and the value stays the same; React warns in the console. `onChange` or `defaultValue` is needed.
2. Through `e.target.checked` and not `e.target.value` (a checkbox's `value` is the attribute string).
3. The error state would have to be updated together with `email` in every handler; it is easy to forget and the message would diverge from the field. A computed value need not be stored.

</details>

## Beginner mistakes

- ❌ `value` without `onChange` → ✅ add the handler, or use `defaultValue`.
- ❌ Reading `e.target.value` of a checkbox → ✅ `e.target.checked`.
- ❌ A field without a label → ✅ `<label>` or `htmlFor` with an id.
- ❌ A "cancel" button without `type="button"` → ✅ it submits the form.

## Summary

- A controlled field: `value` from state and `onChange`; an uncontrolled one: `defaultValue` and reading via `FormData` or a ref.
- Checkboxes and radio buttons use `checked`, lists and text areas use `value`; a `multiple` list takes an array.
- Each field is linked with a `label` (`htmlFor` and `useId`), otherwise the form is inaccessible to screen readers.
- Errors and button availability are computed from state during render.
- `preventDefault` in `onSubmit` cancels the reload; a “Cancel” button without `type="button"` submits the form.

**Next:** how to perform side effects — loading data, subscriptions, timers — after rendering, in [module 06](../06-effects/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: input](https://react.dev/reference/react-dom/components/input)
- [React: select](https://react.dev/reference/react-dom/components/select)
- [React: textarea](https://react.dev/reference/react-dom/components/textarea)
- [React: form](https://react.dev/reference/react-dom/components/form)
- [React: useId](https://react.dev/reference/react/useId)

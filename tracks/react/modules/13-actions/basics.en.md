---
title: "Actions: basics"
lang: en
track: react
kind: module
doc: basics
slug: 13-actions
part: 3
tags: [react, actions, forms, optimistic-updates, transitions]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Actions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [forms](../05-forms/overview.en.md), [transitions](../12-concurrent-features/overview.en.md) · **Time:** ~2 h

## What this module is about

Forms from [module 05](../05-forms/basics.en.md) collected data in state and sent it by hand through `onSubmit`. Every submission dragged along flags “sending”, “error”, “success”. React 19 added actions: functions that handle form submission and manage waiting themselves. By the end of the module the reader can:

- pass a function to `<form action>` and receive `FormData`;
- show waiting (`useFormStatus`) and the result (`useActionState`);
- show the expected result at once (`useOptimistic`) and roll it back on an error.

## The model: an order at a window

An action is an order handed in at a window: the form passes data to a function and waits. While the function runs React keeps the form in a **pending** state and does not block the rest of the screen because the submission runs as a [transition](../12-concurrent-features/basics.en.md). Three helpers: `useFormStatus` is a “sending” display for a button inside the form; `useActionState` is “the result of the last order” (the state the function returns); `useOptimistic` is a temporary “expected picture” replaced by the real one when the order is fulfilled or rejected.

```mermaid
sequenceDiagram
  participant U as User
  participant F as form action
  participant S as Server
  U->>F: submit
  F->>F: pending = true, optimistic row shown
  F->>S: saveComment(text)
  alt success
    S-->>F: ok
    F->>F: state updated, optimistic row replaced
  else failure
    S-->>F: error
    F->>F: optimistic row removed, error shown
  end
```

## A function as the form action

```tsx
async function save(data: FormData) {
  await send(String(data.get('name')));
}

<form action={save}>
  <input name="name" />
  <button>Save</button>
</form>
// while save is running the input keeps "Ann"; after it finishes the input is empty
```

The function receives a `FormData` with the named fields. No `preventDefault` is needed. When it finishes without throwing, React resets uncontrolled fields.

## Showing progress

```tsx
function Submit() {
  const { pending, data } = useFormStatus();   // from 'react-dom'
  return <button disabled={pending}>{pending ? `Saving ${data?.get('name')}` : 'Save'}</button>;
}
<form action={save}><input name="name" /><Submit /></form>
```

`useFormStatus` returns `pending`, `data`, `method` and `action` of the **parent** form. Put it in a component rendered inside the form:

```tsx
function Form() {
  const { pending } = useFormStatus();   // always false: the form is not a parent
  return <form action={save}><button disabled={pending}>Save</button></form>;
}
```

## Several buttons

```tsx
<form action={publish}>
  <button>Publish</button>
  <button formAction={saveDraft}>Save draft</button>
</form>
```

A button's `formAction` replaces the form's `action` for that button.

## A scenario: a comment with an optimistic update

The comment form calls a “server” function that answers in 40 ms and rejects empty text. The goals: disable the button while sending, show the comment in the list at once and on failure remove it and show a message. The example runs without `act`, as in a browser; `FormData` comes from `jsdom` ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;   // run like in a browser, without act()
(globalThis as any).FormData = window.FormData;          // React builds FormData from the form: use the jsdom class
import { useActionState, useOptimistic, useState } from 'react';
import { useFormStatus } from 'react-dom';
import { createRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A fake server call: rejects empty text
async function saveComment(text: string): Promise<void> {
  await sleep(40);
  if (!text.trim()) throw new Error('comment is empty');
}

function SubmitButton() {
  const { pending, data } = useFormStatus();                 // status of the PARENT form
  return <button disabled={pending}>{pending ? `Sending "${data?.get('text')}"...` : 'Send'}</button>;
}

function Comments() {
  const [comments, setComments] = useState<string[]>([]);
  // Optimistic list: shows the new comment at once, reverts if the action fails
  const [shown, addOptimistic] = useOptimistic(comments, (list, text: string) => [...list, `${text} (sending)`]);

  const [error, formAction] = useActionState(async (_previous: string, data: FormData) => {
    const text = String(data.get('text'));
    addOptimistic(text);
    try {
      await saveComment(text);
      setComments((list) => [...list, text]);
      return '';
    } catch (e) {
      return (e as Error).message;                           // becomes the next value of `error`
    }
  }, '');

  return (
    <form action={formAction}>
      <input name="text" />
      <SubmitButton />
      <p role="alert">{error}</p>
      <ul>{shown.map((c, i) => <li key={i}>{c}</li>)}</ul>
    </form>
  );
}

const view = () => {
  const btn = document.querySelector('button')!;
  const items = [...document.querySelectorAll('li')].map((li) => li.textContent).join(' | ') || '-';
  return `button="${btn.textContent}" disabled=${btn.disabled} error="${document.querySelector('p')!.textContent}" list=[${items}]`;
};
const setText = (value: string) => { (document.querySelector('input') as HTMLInputElement).value = value; };
const submit = () => (document.querySelector('form') as HTMLFormElement).requestSubmit();

const root = createRoot(document.body.appendChild(document.createElement('div')));
root.render(<Comments />);
await sleep(10);
console.log('start:      ', view());
setText('nice shop'); submit();
await sleep(15);
console.log('sending:    ', view());
await sleep(80);
console.log('done:       ', view());
setText('   '); submit();
await sleep(15);
console.log('sending:    ', view());
await sleep(80);
console.log('failed:     ', view());
```

```text
start:       button="Send" disabled=false error="" list=[-]
sending:     button="Sending "nice shop"..." disabled=true error="" list=[nice shop (sending)]
done:        button="Send" disabled=false error="" list=[nice shop]
sending:     button="Sending "   "..." disabled=true error="" list=[nice shop |     (sending)]
failed:      button="Send" disabled=false error="comment is empty" list=[nice shop]
```

### Walkthrough

- `<form action={formAction}>` passes the form to a function: React collects `FormData` from fields with a `name` and calls it itself without `onSubmit` and `preventDefault`. While the async function runs the form is in a “pending” state (this is a transition).
- `useActionState(action, initial)` returns the value the function returned (`error`) and a function for `<form>`. In the example success returns `''` and an error returns text: it goes into `<p role="alert">`.
- `useFormStatus()` in `SubmitButton` shows `pending` and the form data: the button is disabled and says `Sending "nice shop"...`. It works only in a component **inside** `<form>`.
- `useOptimistic` shows the expected result before the server answers: the line `nice shop (sending)` appeared at once. After success `nice shop` (the real state) stayed in the list and after the error the optimistic line vanished: the list returned to `comments`. The output shows this on the second submission where only the first comment stayed in the list.
- Expected server errors (validation) are returned as a value and unexpected ones are thrown and caught by an error boundary ([module 12](../12-concurrent-features/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| submitting a form to a server with waiting and an error | `<form action>` + `useActionState` | `onSubmit` with three `useState` |
| show waiting in a button | `useFormStatus` in a child component of the form | a flag in the parent |
| an instant reaction (a like, a comment) | `useOptimistic` | waiting for the server answer |
| checking a field as the user types | a controlled field ([module 05](../05-forms/basics.en.md)) | an action (it fires on submit) |
| a form without JavaScript (progressive enhancement) | framework server actions ([module 14](../14-server-rendering/basics.en.md)) | a client `fetch` |
| a complex form with schema validation | a form library + an action | manual checks |

Comparison with analogues: `onSubmit` with `fetch` always works but requires keeping `isPending`, `error` and rollback by hand. Actions do the same in a standard way and work together with server components and progressive enhancement. Query libraries ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) provide mutations with optimistic updates and retries; for an app without a framework they are often more convenient. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the button show if `useFormStatus` is moved into the same component where `<form>` is?
2. What stays in the list if the server returns an error on submitting “ok”?
3. How do uncontrolled form fields behave after a successful submission?

<details>
<summary>Answers</summary>

1. Always `pending = false`: the hook reads the state of the **parent** form and the form in this component is not its parent; the button is not disabled. A child component is needed.
2. The optimistic line “ok (sending)” disappears and the real `comments` list does not change: what was before the submission stays; the error message appears in `error`.
3. React resets uncontrolled form fields after a successful action: the field is empty again. To keep the text use a controlled field or return the value from the action.

</details>

## Beginner mistakes

- ❌ Inputs without `name` → ✅ they are absent from `FormData`.
- ❌ `useFormStatus` next to the `<form>` tag → ✅ in a child of the form.
- ❌ Expecting the fields to keep their text → ✅ they are reset.

## Summary

- `<form action={fn}>` calls the function with `FormData` and keeps the form pending while it runs.
- `useFormStatus` in a component inside the form gives `pending` and data; `useActionState` returns the result of the action (an error, a message).
- `useOptimistic` shows the expected result at once and rolls back to the real state after the answer.
- Fields need a `name`: otherwise they are absent from `FormData`; uncontrolled fields reset after success.
- Expected errors are returned as a value and unexpected ones are thrown and caught by an error boundary.

**Next:** what changes when part of an interface is rendered on the server — in [module 14](../14-server-rendering/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: `useActionState`](https://react.dev/reference/react/useActionState)
- [React: `useOptimistic`](https://react.dev/reference/react/useOptimistic)
- [React: `useFormStatus`](https://react.dev/reference/react-dom/hooks/useFormStatus)
- [React: `<form>`](https://react.dev/reference/react-dom/components/form)
- [React: `useTransition`](https://react.dev/reference/react/useTransition)

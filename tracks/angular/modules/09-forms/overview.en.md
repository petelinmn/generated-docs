---
title: "09 · Forms"
lang: en
track: angular
kind: module
doc: overview
slug: 09-forms
part: 2
levels: [1, 2, 3, 4]
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 09 · Forms

🌐 [Русский](overview.ru.md) · **English**

> Angular has three approaches to forms. Signal Forms build a form on top of a model signal, reactive forms describe a tree of `FormControl` objects and template-driven forms (`ngModel`) are the shortest route for simple cases.

## In short

Typing is simulated with DOM events in jsdom; the examples ran on Angular 22.3.2.

## Key ideas

- In Signal Forms your signal is the source of truth.
- Rules are declared in a schema, not in attributes.
- Reactive forms are typed and explicit.
- A form's `value` skips disabled fields, `getRawValue` does not.
- Client validation does not replace server validation.

## Minimal example

```ts
import { Component, signal } from '@angular/core';
import { email, form, FormField, minLength, required } from '@angular/forms/signals';
import { render } from './harness';

@Component({
  selector: 'app-login',
  imports: [FormField],
  template: `
    <input data-id="email" [formField]="login.email" />
    <input data-id="password" type="password" [formField]="login.password" />
    @if (login.email().touched()) {
      @for (error of login.email().errors(); track error.kind) { <p>{{ error.message }}</p> }
    }
    <button [disabled]="login().invalid()">Sign in</button>
  `,
})
class Login {
  readonly model = signal({ email: '', password: '' });
  protected readonly login = form(this.model, (path) => {
    required(path.email, { message: 'Email is required' });
    email(path.email, { message: 'Not an email' });
    minLength(path.password, 8);
  });
}

const fixture = await render(Login);
const root = fixture.nativeElement as HTMLElement;
const button = root.querySelector('button')!;
const type = async (name: string, value: string) => {
  const input = root.querySelector<HTMLInputElement>(`[data-id=${name}]`)!;
  input.value = value;
  input.dispatchEvent(new Event('input'));
  input.dispatchEvent(new FocusEvent('blur'));
  await fixture.whenStable();
};
const show = () =>
  console.log([...root.querySelectorAll('p')].map((p) => p.textContent).join() || '-', 'disabled:', button.disabled);

show();
await type('email', 'ann');
show();
await type('email', 'ann@example.com');
await type('password', 'long-enough');
show();
console.log(JSON.stringify(fixture.componentInstance.model()));
```

```text
- disabled: true
Not an email disabled: true
- disabled: false
{"email":"ann@example.com","password":"long-enough"}
```

## When to use and when not

| Situation | Approach |
|---|---|
| A new signal-based application | Signal Forms |
| Existing code with `FormGroup` | reactive forms |
| A couple of fields without rules | `ngModel` |
| A form built from a runtime description | reactive forms |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Signal Forms and reactive forms |
| [2. Advanced theory](advanced.en.md) | arrays, async validation, submission |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 09-forms level 5` |
| 6. Tests | not created yet — `/learn angular 09-forms level 6` |

## Related materials

- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [Forms in React](../../../react/modules/05-forms/overview.en.md)

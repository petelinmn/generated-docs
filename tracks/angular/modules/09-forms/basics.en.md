---
title: "09 · Forms: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 09 · Forms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 08](../08-http/basics.en.md) data came from the server. Now the user enters data and it must be checked before sending. By the end of the module the reader can:

- choose between Signal Forms, reactive forms and template-driven forms;
- describe checks and show errors only after a field has been touched;
- write a custom validator and block the submission of an invalid form.

## The model: a form and an inspector

A form is a paper form: each field has a value and a **state**: whether it is filled in correctly (valid), whether the user touched it (touched), whether they changed it (dirty). A **validator** is an inspector: a function that looks at the value and returns an error or `null`. Angular offers three ways to describe the form: **Signal Forms** are a model on a signal and a form around it; **reactive forms** are a tree of `FormControl` and `FormGroup` objects created in the class; **template-driven forms** use `ngModel` binding in the markup. The first two describe the form in code, which makes checks and tests easier.

```mermaid
flowchart LR
  I["input events"] --> C["FormControl: value, status"]
  C --> V["validators"]
  V -->|"errors or null"| C
  C --> T["template: errors, touched"]
  C --> S["submit: getRawValue()"]
```

## Signal Forms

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

## The model and field state

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, required } from '@angular/forms/signals';

const model = signal({ name: '', address: { city: 'Riga' } });
const profile = TestBed.runInInjectionContext(() => form(model, (p) => required(p.name)));

console.log(profile().valid(), profile.name().errors().map((e) => e.kind).join());
console.log(profile.address.city().value());

profile.name().value.set('Ann'); // writes into the model
console.log(JSON.stringify(model()), profile().valid(), profile.name().dirty());

model.set({ name: '', address: { city: 'Oslo' } }); // and back
console.log(profile.address.city().value(), profile().valid());
```

```text
false required
Riga
{"name":"Ann","address":{"city":"Riga"}} true false
Oslo false
```

A field is a function: `profile.name()` gives its state with the `value`, `valid`, `errors`, `dirty`, `touched` signals. Writing from code does not make a field `dirty`: that marks a user edit.

## Reactive forms

```ts
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { render } from './harness';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="save()">
      <input data-id="email" formControlName="email" />
      <input data-id="password" formControlName="password" />
      <button>Sign in</button>
    </form>
  `,
})
class Login {
  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.minLength(8)],
  });

  protected save(): void {
    console.log(this.form.status, JSON.stringify(this.form.getRawValue()));
  }
}

const fixture = await render(Login);
const root = fixture.nativeElement as HTMLElement;
const type = async (name: string, value: string) => {
  const input = root.querySelector<HTMLInputElement>(`[data-id=${name}]`)!;
  input.value = value;
  input.dispatchEvent(new Event('input'));
  input.dispatchEvent(new FocusEvent('blur'));
  await fixture.whenStable();
};
const submit = () => root.querySelector('button')!.click();

submit();
await type('email', 'ann@example.com');
await type('password', 'long-enough');
submit();
```

```text
INVALID {"email":"","password":""}
VALID {"email":"ann@example.com","password":"long-enough"}
```

Submission is not blocked by itself: check `status` in the handler.

## Template-driven forms

```ts
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { render } from './harness';

@Component({
  selector: 'app-note',
  imports: [FormsModule],
  template: `
    <input data-id="title" required #ref="ngModel" [(ngModel)]="title" />
    <p>{{ title() }} {{ ref.valid }} {{ ref.touched }}</p>
  `,
})
class Note {
  readonly title = signal('');
}

const fixture = await render(Note);
const root = fixture.nativeElement as HTMLElement;
const type = async (name: string, value: string) => {
  const input = root.querySelector<HTMLInputElement>(`[data-id=${name}]`)!;
  input.value = value;
  input.dispatchEvent(new Event('input'));
  input.dispatchEvent(new FocusEvent('blur'));
  await fixture.whenStable();
};
console.log(root.querySelector('p')!.textContent);
await type('title', 'tea');
console.log(root.querySelector('p')!.textContent);
```

```text
 false false
tea true true
```

## Types

```ts
import { FormControl, FormGroup } from '@angular/forms';

const form = new FormGroup({
  age: new FormControl(0, { nonNullable: true }),
});

form.setValue({ age: 'ten' });
```

```text
main.ts:7:17 - error TS2322: Type 'string' is not assignable to type 'number'.

7 form.setValue({ age: 'ten' });
                  ~~~

  main.ts:4:3
    4   age: new FormControl(0, { nonNullable: true }),
        ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    The expected type comes from property 'age' which is declared here on type '{ age: number; }'
```

## A scenario: an order checkout form

The checkout form is reactive: a group of fields with `Validators` checks and a custom `promoCode` validator. Error messages are shown when a field has been touched; on submitting an invalid form `markAllAsTouched()` shows all the errors at once.

```ts
import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { render, html } from './harness';

// A custom validator: returns an error object or null
const promoCode = (control: AbstractControl): ValidationErrors | null =>
  !control.value || /^[A-Z]{4}-\d{2}$/.test(control.value) ? null : { promoCode: true };

@Component({
  selector: 'app-checkout',
  imports: [ReactiveFormsModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()">
      <input data-id="email" formControlName="email" />
      <input data-id="qty" type="number" formControlName="qty" />
      <input data-id="promo" formControlName="promo" />
      @if (form.controls.email.touched && form.controls.email.errors; as errors) {
        <p>email: {{ errors['required'] ? 'required' : 'not an email' }}</p>
      }
      @if (form.controls.qty.touched && form.controls.qty.errors; as errors) {
        <p>qty: {{ errors['min'] ? 'at least 1' : 'at most 10' }}</p>
      }
      @if (form.controls.promo.touched && form.controls.promo.errors) {
        <p>promo: format AAAA-00</p>
      }
      <button>Pay</button>
    </form>
  `,
})
class Checkout {
  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    qty: [1, [Validators.min(1), Validators.max(10)]],
    promo: ['', promoCode],
  });
  readonly sent = signal<string[]>([]);

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched(); // show every error at once
      return;
    }
    this.sent.update((s) => [...s, JSON.stringify(this.form.getRawValue())]);
  }
}

const fixture = await render(Checkout);
const root = fixture.nativeElement as HTMLElement;
const type = async (name: string, value: string) => {
  const input = root.querySelector<HTMLInputElement>(`[data-id=${name}]`)!;
  input.value = value;
  input.dispatchEvent(new Event('input'));
  input.dispatchEvent(new FocusEvent('blur'));
  await fixture.whenStable();
};
const messages = () => [...root.querySelectorAll('p')].map((p) => p.textContent).join(' | ') || '-';
const pay = async () => { root.querySelector('button')!.click(); await fixture.whenStable(); };

await pay();
console.log('1. empty submit:', messages(), '| sent:', fixture.componentInstance.sent().length);
await type('email', 'ann@example.com');
await type('qty', '11');
await type('promo', 'sale');
console.log('2. bad values:', messages());
await type('qty', '3');
await type('promo', 'SALE-10');
await pay();
console.log('3. fixed:', messages(), '| sent:', fixture.componentInstance.sent().join());

```

```text
1. empty submit: email: required | sent: 0
2. bad values: qty: at most 10 | promo: format AAAA-00
3. fixed: - | sent: {"email":"ann@example.com","qty":3,"promo":"SALE-10"}
```

### Walkthrough

- Point 1: the form is empty and `submit` sent nothing (`sent: 0`) while `markAllAsTouched()` showed the email error: `required` is the only error because `qty` is 1 by default and `promo` is optional.
- Point 2: quantity 11 breaks `max` and the promo code `sale` breaks the format; the messages appeared after leaving the field (`blur` makes a field `touched`).
- Point 3: after the fixes the form is valid, `submit` recorded the values (`getRawValue()`); the number `qty` arrived as a number and not a string because `input type="number"` connects numeric conversion.
- A custom validator is an ordinary function: the result `null` means “no errors” and an object is an error with a key by which the template picks the message.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a new form in a new application | Signal Forms | reactive forms, if compatibility with existing code is needed |
| a complex form with checks, dynamic fields, tests | reactive forms (`FormBuilder`) | template-driven forms |
| one or two simple fields (search, a note) | template-driven forms (`ngModel`) | a big structure of objects |
| data checked only on the server (name uniqueness) | an async validator or a server response | a browser-only check |
| protection from invalid data | always a server check | a client-only check: it is bypassed |

Comparison with analogues: Angular forms provide field state and checks out of the box; in [React](../../../react/modules/05-forms/basics.en.md) they are usually connected by libraries or built by hand through state. Typed forms (section “Types”) catch errors like `setValue({ age: 'ten' })` at build time. A client check is a convenience, not protection: the rules are duplicated on the server ([application security](../../../application-security/overview.en.md)).

## Try it yourself

1. What does the form show if `markAllAsTouched()` is removed from the scenario?
2. Why did the error message appear only after `blur`?
3. What does the `promoCode` validator return for an empty string?

<details>
<summary>Answers</summary>

1. On an empty submit nothing appears: the fields are not touched and errors are shown only for touched ones.
2. The template condition requires `touched`; leaving a field makes it `touched`. So the user does not see errors before the first attempt to fill in the field.
3. `null`: the validator lets an empty value pass (required-ness is checked by `Validators.required`).

</details>

## Summary

- A form consists of fields with a value and a state: `valid`, `touched`, `dirty`, `errors`.
- Signal Forms build a form around a signal model; reactive forms come from `FormBuilder`; template-driven forms from `ngModel`.
- A validator is a function returning `null` or an error object; the built-in ones are collected in `Validators`.
- Submission of an invalid form must be stopped by hand and `markAllAsTouched()` called.
- Browser checks are convenient but must be duplicated on the server.

**Next:** forms and requests work with streams of values and Angular has separate tools for them. How to connect RxJS and signals is in [module 10](../10-rxjs-in-angular/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [Forms in React](../../../react/modules/05-forms/overview.en.md)

## Sources

- [Forms overview](https://angular.dev/guide/forms)
- [Signal Forms](https://angular.dev/guide/forms/signals/overview)
- [Signal Forms validation](https://angular.dev/guide/forms/signals/validation)
- [Reactive forms](https://angular.dev/guide/forms/reactive-forms)
- [Typed forms](https://angular.dev/guide/forms/typed-forms)
- [Validation](https://angular.dev/guide/forms/form-validation)

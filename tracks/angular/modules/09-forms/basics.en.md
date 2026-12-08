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
updated: 2026-12-08
---

# 09 · Forms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Three kinds of forms.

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

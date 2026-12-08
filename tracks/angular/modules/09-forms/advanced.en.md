---
title: "09 · Forms: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 09 · Forms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Custom rules, async validation and submission.

## Custom rules

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, validate, validateTree } from '@angular/forms/signals';

const model = signal({ site: 'http://x.dev', password: 'secret', repeat: 'secre' });

const f = TestBed.runInInjectionContext(() =>
  form(model, (p) => {
    validate(p.site, ({ value }) =>
      value().startsWith('https://') ? null : { kind: 'https', message: 'Use https' },
    );
    validate(p.repeat, ({ value, valueOf }) => (value() === valueOf(p.password) ? null : { kind: 'mismatch' }));
    validateTree(p, ({ value, fieldTreeOf }) =>
      value().password === 'secret' ? { kind: 'weak', fieldTree: fieldTreeOf(p.password) } : null,
    );
  }),
);

const kinds = () => [f.site, f.password, f.repeat].map((field) => field().errors().map((e) => e.kind).join() || 'ok');
console.log(kinds().join(' | '));
model.set({ site: 'https://x.dev', password: 'long phrase', repeat: 'long phrase' });
console.log(kinds().join(' | '), f().valid());
```

```text
https | weak | mismatch
ok | ok | ok true
```

`validate` checks a field and may read siblings; `validateTree` can attach an error to another field.

## Visibility and arrays

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { applyEach, disabled, form, hidden, min, required } from '@angular/forms/signals';

const model = signal({
  delivery: 'pickup',
  address: '',
  coupon: '',
  lines: [{ qty: 0 }, { qty: 2 }],
});

const f = TestBed.runInInjectionContext(() =>
  form(model, (p) => {
    hidden(p.address, ({ valueOf }) => valueOf(p.delivery) === 'pickup');
    required(p.address);
    disabled(p.coupon, () => true);
    applyEach(p.lines, (line) => min(line.qty, 1));
  }),
);

console.log('address hidden:', f.address().hidden(), 'valid:', f.address().valid());
console.log('coupon disabled:', f.coupon().disabled());
console.log('lines:', [...f.lines].map((line) => line.qty().valid()).join());

model.update((m) => ({ ...m, delivery: 'courier' }));
console.log('address hidden:', f.address().hidden(), 'valid:', f.address().valid());
```

```text
address hidden: true valid: true
coupon disabled: true
lines: false,true
address hidden: false valid: false
```

A hidden field takes no part in validation.

## Async validation

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApplicationRef, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, minLength, validateHttp } from '@angular/forms/signals';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);

const model = signal({ login: 'an' });
const f = TestBed.runInInjectionContext(() =>
  form(model, (p) => {
    minLength(p.login, 3);
    validateHttp(p.login, {
      request: ({ value }) => `/api/free?login=${value()}`,
      onSuccess: (free: boolean) => (free ? null : { kind: 'taken' }),
      onError: () => ({ kind: 'offline' }),
    });
  }),
);

TestBed.tick();
backend.expectNone('/api/free?login=an'); // sync rules failed: no request
console.log(f.login().errors().map((e) => e.kind).join());

model.set({ login: 'ann' });
TestBed.tick();
console.log('pending:', f.login().pending(), 'valid:', f.login().valid(), 'invalid:', f.login().invalid());
backend.expectOne('/api/free?login=ann').flush(false);
await TestBed.inject(ApplicationRef).whenStable();
console.log('pending:', f.login().pending(), f.login().errors().map((e) => e.kind).join());
```

```text
minLength
pending: true valid: false invalid: false
pending: false taken
```

While checking, the field is neither `valid` nor `invalid`. Disable the submit button on `!valid()` if you must wait.

## Submission

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, required, submit } from '@angular/forms/signals';

const model = signal({ login: '' });
const f = TestBed.runInInjectionContext(() => form(model, (p) => required(p.login)));

const save = async () => {
  console.log('saving', model().login);
  // A server error can be attached to a field.
  return model().login === 'admin' ? { kind: 'taken', fieldTree: f.login, message: 'Already taken' } : undefined;
};

console.log('result:', await submit(f, save), 'touched:', f.login().touched());
model.set({ login: 'admin' });
console.log('result:', await submit(f, save), f.login().errors().map((e) => e.message).join());
model.set({ login: 'ann' });
console.log('result:', await submit(f, save), f().valid());
```

```text
result: false touched: true
saving admin
result: false Already taken
saving ann
result: true true
```

`submit` marks fields as touched, does not call the action for an invalid form and accepts errors from the response.

## value and getRawValue

```ts
import { FormControl, FormGroup } from '@angular/forms';

const form = new FormGroup({
  name: new FormControl('Ann'), // string | null
  role: new FormControl('admin', { nonNullable: true }),
});

form.controls.role.disable();
console.log(JSON.stringify(form.value), JSON.stringify(form.getRawValue()));

form.patchValue({ name: 'Bob' }); // partial update
console.log(JSON.stringify(form.getRawValue()));

try {
  form.setValue({ name: 'Cid' } as never); // setValue demands every control
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}

form.reset();
console.log(JSON.stringify(form.getRawValue()));
```

```text
{"name":"Ann"} {"name":"Ann","role":"admin"}
{"name":"Bob","role":"admin"}
NG01002
{"name":null,"role":"admin"}
```

After `reset()` a plain control becomes `null` while a `nonNullable` one returns to its initial value.

## Related materials

- [Expert theory](expert.en.md)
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

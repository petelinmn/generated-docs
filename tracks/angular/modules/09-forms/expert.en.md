---
title: "09 · Forms: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 09 · Forms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Arrays, events and reference.

## FormArray

```ts
import { FormArray, FormControl, Validators } from '@angular/forms';

const phones = new FormArray<FormControl<string>>([]);
const add = (value = '') => phones.push(new FormControl(value, { nonNullable: true, validators: Validators.required }));

console.log(phones.status, phones.length);
add('123');
add();
console.log(phones.status, JSON.stringify(phones.value));
phones.removeAt(1);
console.log(phones.status, JSON.stringify(phones.value));
```

```text
VALID 0
INVALID ["123",""]
VALID ["123"]
```

In an application without Zone.js `push` into a `FormArray` does not update the view by itself: connect changes to a signal or call `markForCheck`.

> ⚠️ Check: The view update after `push` comes from the documentation; it was not run here.

## Group validation

```ts
import { AbstractControl, FormControl, FormGroup, ValidationErrors } from '@angular/forms';

const samePassword = (group: AbstractControl): ValidationErrors | null => {
  const { password, repeat } = group.value as { password: string; repeat: string };
  return password === repeat ? null : { mismatch: true };
};

const form = new FormGroup(
  { password: new FormControl('a'), repeat: new FormControl('b') },
  { validators: samePassword },
);

console.log(form.status, JSON.stringify(form.errors));
form.controls.repeat.setValue('a');
console.log(form.status, JSON.stringify(form.errors));
```

```text
INVALID {"mismatch":true}
VALID null
```

## Control events

```ts
import { FormControl, Validators } from '@angular/forms';

const name = new FormControl('', { nonNullable: true, validators: Validators.required });

name.events.subscribe((event) => console.log(event.constructor.name));
name.valueChanges.subscribe((value) => console.log('value', value));

name.setValue('Ann');
name.markAsTouched();
name.setValue('Bob', { emitEvent: false }); // silent
console.log(name.value);
```

```text
ValueChangeEvent
StatusChangeEvent
value Ann
TouchedChangeEvent
Bob
```

## Signal Forms reference

| Rule | Purpose |
|---|---|
| `required`, `email`, `pattern` | presence and format |
| `min`, `max`, `minLength`, `maxLength` | limits |
| `validate`, `validateTree` | custom |
| `validateHttp`, `validateAsync` | asynchronous |
| `applyEach`, `applyWhen` | per array item and conditional |
| `disabled`, `hidden`, `readonly` | availability |
| `debounce` | delayed writing to the model |
| `validateStandardSchema` | Zod, Valibot and similar schemas |

An error is an object `{ kind, message? }`. Async rules run only after the sync ones pass. `required` treats `null`, `undefined`, `''`, `false` and `NaN` as empty, but not `0` or `[]`. The model is plain objects and arrays; classes, `Map` and `Set` are not supported.

> ⚠️ Check: `pattern`, `max`, `maxLength`, `validateAsync`, `applyWhen`, `readonly`, `debounce`, `validateStandardSchema` and the list of empty values come from the documentation and typings; they were not run here.

## Pitfalls

- `invalid()` is false while async validation runs, but so is `valid()`.
- Showing errors before `touched` annoys users on an empty form.
- `form.value` without disabled fields can lose data on submission.
- `setValue` with an incomplete object throws; `patchValue` silently ignores extras.
- `Validators.email` and `email` check the string shape, not that the address exists.
- Mixing `ngModel` and `formControlName` on one field is not allowed.
- The server must validate everything again.

> ⚠️ Check: Address checking and mixing directives were not run here.

## Interview questions

<details><summary>1. Which directive binds a field in Signal Forms?</summary>

`[formField]`.

→ [basics](basics.en.md#signal-forms)

</details>

<details><summary>2. Where does Signal Forms keep data?</summary>

In your signal.

→ [basics](basics.en.md#the-model-and-field-state)

</details>

<details><summary>3. What to import for `formGroup`?</summary>

`ReactiveFormsModule`.

→ [basics](basics.en.md#reactive-forms)

</details>

<details><summary>4. Which module provides `ngModel`?</summary>

`FormsModule`.

→ [basics](basics.en.md#template-driven-forms)

</details>

<details><summary>5. How to attach an error to another field?</summary>

`validateTree` with `fieldTree`.

→ [advanced](advanced.en.md#custom-rules)

</details>

<details><summary>6. When is the async request sent?</summary>

After the sync rules pass.

→ [advanced](advanced.en.md#async-validation)

</details>

<details><summary>7. What does `submit` return for an invalid form?</summary>

`false`.

→ [advanced](advanced.en.md#submission)

</details>

<details><summary>8. What does `nonNullable` give?</summary>

`reset` to the initial value.

→ [advanced](advanced.en.md#value-and-getrawvalue)

</details>

<details><summary>9. Where to check matching passwords in a reactive form?</summary>

A group validator.

→ [expert](expert.en.md#group-validation)

</details>

<details><summary>10. What does `emitEvent: false` do?</summary>

Skips notifications.

→ [expert](expert.en.md#control-events)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

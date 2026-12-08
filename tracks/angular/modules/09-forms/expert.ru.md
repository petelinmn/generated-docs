---
title: "09 · Формы: экспертная теория"
lang: ru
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

# 09 · Формы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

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

В приложении без Zone.js `push` в `FormArray` сам по себе не обновляет представление: свяжите изменения с сигналом или вызовите `markForCheck`.

> ⚠️ Проверить: 

## Проверка группы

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

## События контрола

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

## Справочник Signal Forms

| Правило | Назначение |
|---|---|
| `required`, `email`, `pattern` | заполненность и формат |
| `min`, `max`, `minLength`, `maxLength` | границы |
| `validate`, `validateTree` | свои |
| `validateHttp`, `validateAsync` | асинхронные |
| `applyEach`, `applyWhen` | к элементам массива и по условию |
| `disabled`, `hidden`, `readonly` | доступность |
| `debounce` | задержка записи в модель |
| `validateStandardSchema` | схемы Zod, Valibot и подобные |

Ошибка — объект `{ kind, message? }`. Асинхронные правила запускаются, только когда прошли синхронные. `required` считает пустыми `null`, `undefined`, `''`, `false` и `NaN`, но не `0` и не `[]`. Модель — обычные объекты и массивы; классы, `Map` и `Set` не поддерживаются.

> ⚠️ Проверить: 

## Подвохи

- `invalid()` ложно, пока идёт асинхронная проверка, — но и `valid()` ложно.
- Показывать ошибки до `touched` — раздражать пользователя на пустой форме.
- `form.value` без отключённых полей может потерять данные при отправке.
- `setValue` с неполным объектом бросает ошибку, `patchValue` молча пропускает лишнее.
- `Validators.email` и `email` проверяют только форму строки, не существование адреса.
- Смешивание `ngModel` и `formControlName` на одном поле запрещено.
- Сервер обязан проверять всё заново.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какая директива связывает поле в Signal Forms?</summary>

`[formField]`.

→ [основы](basics.ru.md#signal-forms)

</details>

<details><summary>2. Где хранятся данные Signal Forms?</summary>

В вашем сигнале.

→ [основы](basics.ru.md#модель-и-состояние-поля)

</details>

<details><summary>3. Что импортировать для `formGroup`?</summary>

`ReactiveFormsModule`.

→ [основы](basics.ru.md#реактивные-формы)

</details>

<details><summary>4. Какой модуль даёт `ngModel`?</summary>

`FormsModule`.

→ [основы](basics.ru.md#шаблонные-формы)

</details>

<details><summary>5. Как повесить ошибку на другое поле?</summary>

`validateTree` с `fieldTree`.

→ [продвинутая](advanced.ru.md#свои-правила)

</details>

<details><summary>6. Когда уходит асинхронный запрос?</summary>

После синхронных правил.

→ [продвинутая](advanced.ru.md#асинхронная-проверка)

</details>

<details><summary>7. Что вернёт `submit` невалидной формы?</summary>

`false`.

→ [продвинутая](advanced.ru.md#отправка)

</details>

<details><summary>8. Что даёт `nonNullable`?</summary>

`reset` к начальному значению.

→ [продвинутая](advanced.ru.md#value-и-getrawvalue)

</details>

<details><summary>9. Где проверять совпадение паролей в реактивной форме?</summary>

Валидатором группы.

→ [эксперт](expert.ru.md#проверка-группы)

</details>

<details><summary>10. Что делает `emitEvent: false`?</summary>

Не уведомляет подписчиков.

→ [эксперт](expert.ru.md#события-контрола)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [Формы в React](../../../react/modules/05-forms/overview.ru.md)

## Источники

- [Forms overview](https://angular.dev/guide/forms)
- [Signal Forms](https://angular.dev/guide/forms/signals/overview)
- [Signal Forms validation](https://angular.dev/guide/forms/signals/validation)
- [Reactive forms](https://angular.dev/guide/forms/reactive-forms)
- [Typed forms](https://angular.dev/guide/forms/typed-forms)
- [Validation](https://angular.dev/guide/forms/form-validation)

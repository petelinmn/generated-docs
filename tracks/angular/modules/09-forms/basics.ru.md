---
title: "09 · Формы: базовая теория"
lang: ru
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

# 09 · Формы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 08](../08-http/basics.ru.md) данные шли с сервера. Теперь данные вводит пользователь, и их нужно проверить до отправки. К концу модуля читатель умеет:

- выбирать между Signal Forms, реактивными формами и формами на шаблоне;
- описывать проверки и показывать ошибки только после того, как поле тронуто;
- писать собственный валидатор и блокировать отправку недопустимой формы.

## Модель: бланк и контролёр

Форма — бумажный бланк: у каждого поля есть значение и **состояние**: правильно ли оно заполнено (valid), трогал ли его пользователь (touched), менял ли (dirty). **Валидатор** (validator) — контролёр: функция, которая смотрит на значение и возвращает ошибку или `null`. Angular даёт три способа описать бланк: **Signal Forms** — модель на сигнале и форма вокруг неё; **реактивные формы** — дерево объектов `FormControl` и `FormGroup`, создаваемое в классе; **формы на шаблоне** — привязка `ngModel` в разметке. Первые два описывают форму в коде, и это упрощает проверки и тесты.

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

## Модель и состояние поля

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

Поле — функция: `profile.name()` даёт состояние с сигналами `value`, `valid`, `errors`, `dirty`, `touched`. Запись из кода не делает поле `dirty`: это признак правки пользователем.

## Реактивные формы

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

Отправка не блокируется сама: проверяйте `status` в обработчике.

## Шаблонные формы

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

## Типы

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

## Сценарий: форма оплаты заказа

Форма оплаты — реактивная: группа полей с проверками `Validators` и собственным валидатором `promoCode`. Сообщения об ошибках показываются, когда поле тронуто; при отправке недопустимой формы `markAllAsTouched()` показывает все ошибки сразу.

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

### Разбор

- Пункт 1: форма пуста, и `submit` не отправил данные (`sent: 0`), а `markAllAsTouched()` вывел ошибку почты: `required` — единственная ошибка, потому что `qty` по умолчанию 1, а `promo` необязателен.
- Пункт 2: количество 11 нарушает `max`, а промокод `sale` — формат; сообщения появились после ухода из поля (`blur` делает поле `touched`).
- Пункт 3: после исправлений форма валидна, `submit` записал значения (`getRawValue()`); число `qty` пришло как число, а не строка, потому что `input type="number"` подключает числовое преобразование.
- Собственный валидатор — обычная функция: пустой результат `null` означает «ошибок нет», объект — ошибка с ключом, по которому шаблон выбирает сообщение.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| новая форма в новом приложении | Signal Forms | реактивные формы, если нужна совместимость с готовым кодом |
| сложная форма с проверками, динамическими полями, тестами | реактивные формы (`FormBuilder`) | формы на шаблоне |
| одно-два простых поля (поиск, заметка) | формы на шаблоне (`ngModel`) | большая структура объектов |
| данные, проверяемые только на сервере (уникальность имени) | асинхронный валидатор или ответ сервера | проверка только в браузере |
| защита от недопустимых данных | проверка на сервере всегда | проверка только на клиенте: её обходят |

Сравнение с аналогами: Формы Angular сразу дают состояние полей и проверки; в [React](../../../react/modules/05-forms/basics.ru.md) их обычно подключают библиотеками или строят вручную через состояние. Типизированные формы (раздел «Типы») ловят ошибки типа `setValue({ age: 'ten' })` ещё при сборке. Проверка на клиенте — удобство, а не защита: правила дублируют на сервере ([безопасность приложений](../../../application-security/overview.ru.md)).

## Попробуйте сами

1. Что покажет форма, если в сценарии убрать `markAllAsTouched()`?
2. Почему сообщение об ошибке появилось только после `blur`?
3. Что вернёт валидатор `promoCode` для пустой строки?

<details>
<summary>Ответы</summary>

1. При пустой отправке ничего не появится: поля не тронуты, а ошибки показываются только у тронутых.
2. Условие в шаблоне требует `touched`; уход из поля делает его `touched`. Так пользователь не видит ошибок до первой попытки заполнить поле.
3. `null`: пустое значение валидатор пропускает (обязательность проверяет `Validators.required`).

</details>

## Итоги

- Форма состоит из полей со значением и состоянием: `valid`, `touched`, `dirty`, `errors`.
- Signal Forms строят форму вокруг сигнала-модели; реактивные формы — из `FormBuilder`; формы на шаблоне — из `ngModel`.
- Валидатор — функция, возвращающая `null` или объект ошибки; встроенные собраны в `Validators`.
- Отправку недопустимой формы нужно остановить самому и вызвать `markAllAsTouched()`.
- Проверки в браузере удобны, но обязательно дублируются на сервере.

**Дальше:** формы и запросы работают с потоками значений, а у Angular для них есть отдельные инструменты. Как связать RxJS и сигналы — в [модуле 10](../10-rxjs-in-angular/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

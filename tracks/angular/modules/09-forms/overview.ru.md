---
title: "09 · Формы"
lang: ru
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

# 09 · Формы

🌐 **Русский** · [English](overview.en.md)

> В Angular три подхода к формам. Signal Forms строят форму поверх сигнала с моделью, реактивные формы описывают дерево объектов `FormControl`, а шаблонные (`ngModel`) — самый короткий путь для простых случаев.

## Коротко

Ввод имитируется событиями DOM в jsdom; примеры выполнены на Angular 22.3.2.

## Ключевые идеи

- В Signal Forms источник истины — ваш сигнал.
- Правила объявляются схемой, а не атрибутами.
- Реактивные формы типизированы и явны.
- `value` формы пропускает отключённые поля, `getRawValue` — нет.
- Проверка на клиенте не заменяет проверку на сервере.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Новое приложение на сигналах | Signal Forms |
| Существующий код с `FormGroup` | реактивные формы |
| Пара полей без правил | `ngModel` |
| Форма из описания во время выполнения | реактивные формы |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Signal Forms и реактивные формы |
| [2. Продвинутая теория](advanced.ru.md) | массивы, асинхронная проверка, отправка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 09-forms level 5` |
| 6. Тесты | пока не создан — `/learn angular 09-forms level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [Формы в React](../../../react/modules/05-forms/overview.ru.md)

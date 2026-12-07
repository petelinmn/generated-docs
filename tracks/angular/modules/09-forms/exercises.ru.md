---
title: "Упражнения: 09 · Формы"
lang: ru
track: angular
kind: module
doc: exercises
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 09 · Формы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Форма регистрации

**Задача:** Signal Forms: имя обязательно, возраст не меньше 18.

**Ожидаемый результат:** `required,min`, затем `true`.

<details><summary>Подсказка</summary>

`required` и `min`.

</details>

<details><summary>Решение</summary>

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { form, min, required } from '@angular/forms/signals';

const model = signal({ name: '', age: 15 });
const f = TestBed.runInInjectionContext(() =>
  form(model, (p) => {
    required(p.name);
    min(p.age, 18);
  }),
);

console.log([...f.name().errors(), ...f.age().errors()].map((e) => e.kind).join());
model.set({ name: 'Ann', age: 30 });
console.log(f().valid());
```

```text
required,min
true
```

</details>

## 2. Диапазон дат

**Задача:** реактивная группа: `from` не позже `to`.

**Ожидаемый результат:** `INVALID`, затем `VALID`.

<details><summary>Подсказка</summary>

Валидатор группы.

</details>

<details><summary>Решение</summary>

```ts
import { AbstractControl, FormControl, FormGroup, ValidationErrors } from '@angular/forms';

const ordered = (group: AbstractControl): ValidationErrors | null => {
  const { from, to } = group.value as { from: string; to: string };
  return from <= to ? null : { order: true };
};

const range = new FormGroup(
  { from: new FormControl('2026-12-10'), to: new FormControl('2026-12-01') },
  { validators: ordered },
);

console.log(range.status);
range.controls.to.setValue('2026-12-20');
console.log(range.status);
```

```text
INVALID
VALID
```

</details>

## 3. Строки заказа

**Задача:** добавляйте строки в модель и проверяйте количество в каждой.

**Ожидаемый результат:** `true`, затем `false`.

<details><summary>Подсказка</summary>

`applyEach` и `update` модели.

</details>

<details><summary>Решение</summary>

```ts
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { applyEach, form, min } from '@angular/forms/signals';

const model = signal({ lines: [{ qty: 1 }] });
const f = TestBed.runInInjectionContext(() => form(model, (p) => applyEach(p.lines, (line) => min(line.qty, 1))));

console.log(f().valid());
model.update((m) => ({ lines: [...m.lines, { qty: 0 }] }));
console.log(f().valid());
```

```text
true
false
```

</details>

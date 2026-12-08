---
title: "Упражнения: 14 · Стили и анимации"
lang: ru
track: angular
kind: module
doc: exercises
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Упражнения: 14 · Стили и анимации

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Индикатор прогресса

**Задача:** ширина в процентах и класс `done` при 100.

**Ожидаемый результат:** `width: 100%` и класс `done`.

<details><summary>Подсказка</summary>

`[style.width.%]`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, input, inputBinding } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({
  selector: 'app-progress',
  template: `<div [style.width.%]="value()" [class.done]="value() === 100"></div>`,
})
class Progress {
  readonly value = input(0);
}

const fixture = TestBed.createComponent(Progress, { bindings: [inputBinding('value', () => 100)] });
await fixture.whenStable();
console.log(html(fixture));
```

```text
<div style="width: 100%;" class="done"></div>
```

</details>

## 2. Вариант кнопки

**Задача:** вход `variant` задаёт класс на элементе компонента.

**Ожидаемый результат:** `class="btn-primary"`.

<details><summary>Подсказка</summary>

`host` с `[class]`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, input } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-button',
  host: { '[class]': '"btn-" + variant()' },
  template: `<ng-content />`,
})
class Button {
  readonly variant = input<'primary' | 'ghost'>('primary');
}

@Component({ selector: 'app-page', imports: [Button], template: `<app-button>OK</app-button>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-button class="btn-primary">OK</app-button>
```

</details>

## 3. Настраиваемый цвет

**Задача:** компонент берёт цвет из CSS-переменной с запасным значением, родитель её задаёт.

**Ожидаемый результат:** `--chip-color: purple` на элементе.

<details><summary>Подсказка</summary>

`var(--chip-color, gray)`.

</details>

<details><summary>Решение</summary>

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-chip',
  styles: `:host { color: var(--chip-color, gray) }`,
  template: `<ng-content />`,
})
class Chip {}

@Component({ selector: 'app-page', imports: [Chip], template: `<app-chip style="--chip-color: purple">new</app-chip>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-chip style="--chip-color: purple;">new</app-chip>
```

</details>

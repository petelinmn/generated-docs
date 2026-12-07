---
title: "Упражнения: 01 · Основы и CLI"
lang: ru
track: angular
kind: module
doc: exercises
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 01 · Основы и CLI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Визитка

**Задача:** компонент с именем и должностью из сигналов.

**Ожидаемый результат:** `<h2>Ann</h2><p>Engineer</p>`.

<details><summary>Подсказка</summary>

Два сигнала и интерполяция.

</details>

<details><summary>Решение</summary>

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-card',
  template: `<h2>{{ name() }}</h2><p>{{ role() }}</p>`,
})
class Card {
  protected readonly name = signal('Ann');
  protected readonly role = signal('Engineer');
}

console.log(html(await render(Card)));
```

```text
<h2>Ann</h2><p>Engineer</p>
```

</details>

## 2. Счётчик

**Задача:** две кнопки меняют число; нажмите `+` дважды и `-` один раз.

**Ожидаемый результат:** `1`.

<details><summary>Подсказка</summary>

`count.update`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-counter',
  template: `
    <button class="dec" (click)="change(-1)">-</button>
    <output>{{ count() }}</output>
    <button class="inc" (click)="change(1)">+</button>
  `,
})
class Counter {
  protected readonly count = signal(0);

  protected change(delta: number): void {
    this.count.update((value) => value + delta);
  }
}

const fixture = await render(Counter);
const root = fixture.nativeElement as HTMLElement;
const click = (selector: string) => root.querySelector<HTMLButtonElement>(selector)!.click();

click('.inc');
click('.inc');
click('.dec');
await fixture.whenStable();
console.log(root.querySelector('output')!.textContent);
```

```text
1
```

</details>

## 3. Макет страницы

**Задача:** компоненты `app-header` и `app-footer` внутри корневого.

**Ожидаемый результат:** Два тега с текстом.

<details><summary>Подсказка</summary>

Оба добавьте в `imports`.

</details>

<details><summary>Решение</summary>

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-header', template: `<h1>Shop</h1>` })
class Header {}

@Component({ selector: 'app-footer', template: `<small>2026</small>` })
class Footer {}

@Component({
  selector: 'app-root',
  imports: [Header, Footer],
  template: `<app-header /><app-footer />`,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-header><h1>Shop</h1></app-header><app-footer><small>2026</small></app-footer>
```

</details>

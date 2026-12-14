---
title: "02 · Шаблоны: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Привязки, события, условия и списки.

## Интерполяция

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p>{{ price() * quantity() }} {{ currency }}</p>
    <p>[{{ missing }}] {{ text }}</p>
  `,
})
class App {
  protected readonly price = signal(5);
  protected readonly quantity = signal(3);
  protected readonly currency = 'EUR';
  protected readonly missing: string | null = null;
  protected readonly text = '<b>not bold</b>';
}

console.log(html(await render(App)));
```

```text
<p>15 EUR</p><p>[] &lt;b&gt;not bold&lt;/b&gt;</p>
```

`null` и `undefined` выводятся пустой строкой, а разметка в значении экранируется.

## Свойства и атрибуты

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <button [disabled]="busy()">Send</button>
    <div [attr.data-id]="id()" [attr.title]="title()">card</div>
    <img alt="Photo of {{ name }}" />
  `,
})
class App {
  protected readonly busy = signal(true);
  protected readonly id = signal(7);
  protected readonly title = signal<string | null>(null); // null removes the attribute
  protected readonly name = 'Ann';
}

console.log(html(await render(App)));
```

```text
<button disabled="">Send</button><div data-id="7">card</div><img alt="Photo of Ann">
```

## Классы и стили

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p class="item" [class.active]="active()" [style.width.px]="width()">a</p>
    <p [class]="classes()" [style]="{ color: 'red', 'font-weight': 'bold' }">b</p>
  `,
})
class App {
  protected readonly active = signal(true);
  protected readonly width = signal(120);
  protected readonly classes = signal(['card', 'wide']);
}

console.log(html(await render(App)));
```

```text
<p class="item active" style="width: 120px;">a</p><p style="color: red; font-weight: bold;" class="card wide">b</p>
```

## События

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <input (input)="onInput($event)" (keyup.enter)="submit()" (keyup.shift.enter)="submit(true)" />
    <button (click)="clicks = clicks + 1">+</button>
  `,
})
class App {
  protected clicks = 0;
  readonly log = signal<string[]>([]);

  protected onInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.log.update((log) => [...log, `input ${value}`]);
  }

  protected submit(shift = false): void {
    this.log.update((log) => [...log, shift ? 'shift+enter' : 'enter']);
  }
}

const fixture = await render(App);
const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;

input.value = 'tea';
input.dispatchEvent(new Event('input'));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'a' }));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'Enter' }));
input.dispatchEvent(new KeyboardEvent('keyup', { key: 'Enter', shiftKey: true }));
console.log(fixture.componentInstance.log().join(' | '));
```

```text
input tea | enter | shift+enter
```

`$event` — объект события. Фильтр `keyup.enter` не срабатывает на `shift+enter`: у того свой.

## Условия

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type User = { name: string; role: 'admin' | 'guest' };

@Component({
  selector: 'app-root',
  template: `
    @if (user(); as u) {
      <p>{{ u.name }}</p>
    } @else {
      <p>Sign in</p>
    }
  `,
})
class App {
  readonly user = signal<User | null>(null);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.user.set({ name: 'Ann', role: 'admin' });
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>Sign in</p>
<p>Ann</p>
```

## Списки

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <ul>
      @for (item of items(); track item.id; let i = $index, last = $last) {
        <li>{{ i + 1 }}/{{ $count }} {{ item.name }}{{ last ? '.' : ';' }}</li>
      } @empty {
        <li>Nothing here</li>
      }
    </ul>
  `,
})
class App {
  readonly items = signal([
    { id: 1, name: 'tea' },
    { id: 2, name: 'jam' },
  ]);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.items.set([]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<ul><li>1/2 tea;</li><li>2/2 jam.</li></ul>
<ul><li>Nothing here</li></ul>
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [JSX и компоненты в React](../../../react/modules/01-components-and-jsx/overview.ru.md)

## Источники

- [Binding](https://angular.dev/guide/templates/binding)
- [Event listeners](https://angular.dev/guide/templates/event-listeners)
- [Control flow](https://angular.dev/guide/templates/control-flow)
- [Variables](https://angular.dev/guide/templates/variables)
- [Expression syntax](https://angular.dev/guide/templates/expression-syntax)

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
updated: 2026-12-24
---

# 02 · Шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модуль [01](../01-basics-and-cli/basics.ru.md) показал компонент с шаблоном и `{{ }}`. Этот модуль разбирает язык шаблонов: как значения попадают в разметку, как реагировать на события, показывать и скрывать блоки и выводить списки. К концу модуля читатель умеет:

- связывать значения с текстом, свойствами, атрибутами, классами и стилями;
- обрабатывать события, включая `$event` и фильтры клавиш;
- выводить условия и списки блоками `@if` и `@for`.

## Модель: шаблон — функция от состояния

Шаблон — это описание, как выглядит страница при текущем состоянии. **Привязка** (binding) соединяет выражение из класса с местом в разметке: значение попадает в текст (`{{ }}`), свойство элемента (`[disabled]`) или атрибут (`[attr.title]`). Направление обратное — событие `(click)` вызывает метод класса. **Блоки потока управления** (control flow) `@if`, `@for`, `@switch` решают, какие куски разметки существуют. Состояние меняется — Angular пересчитывает затронутые привязки.

```mermaid
flowchart LR
  S["state: signals in the class"] -->|"{{ }}, [prop], [class]"| T["template DOM"]
  T -->|"(click), (input)"| H["handler method"]
  H -->|"signal.set / update"| S
```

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

## Сценарий: строки заказа

Строки заказа выводит блок `@for`, пустой список — `@empty`, а надпись про доставку выбирает `@if`/`@else`. Кнопка «Remove» убирает строку из сигнала.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type Line = { id: number; title: string; qty: number };

@Component({
  selector: 'app-order-lines',
  template: `
    <h2 [class.empty]="lines().length === 0">Order lines ({{ lines().length }})</h2>
    <ul>
      @for (line of lines(); track line.id; let last = $last) {
        <li>
          {{ line.title }} x{{ line.qty }}{{ last ? '.' : ';' }}
          <button (click)="remove(line.id)">Remove</button>
        </li>
      } @empty {
        <li>The cart is empty</li>
      }
    </ul>
    @if (lines().length > 2) {
      <p>Free shipping</p>
    } @else {
      <p>Add {{ 3 - lines().length }} more for free shipping</p>
    }
  `,
})
class OrderLines {
  readonly lines = signal<Line[]>([
    { id: 1, title: 'Tea', qty: 2 },
    { id: 2, title: 'Jam', qty: 1 },
    { id: 3, title: 'Honey', qty: 3 },
  ]);

  protected remove(id: number): void {
    this.lines.update((lines) => lines.filter((line) => line.id !== id));
  }
}

const fixture = await render(OrderLines);
const root = fixture.nativeElement as HTMLElement;
const show = () => console.log(html(fixture).replace(/\s+/g, ' ').trim());

show();
root.querySelector('button')!.click();      // remove "Tea"
await fixture.whenStable();
show();
root.querySelectorAll('button').forEach((button) => button.click()); // remove the rest
await fixture.whenStable();
show();

```

```text
<h2>Order lines (3)</h2><ul><li> Tea x2; <button>Remove</button></li><li> Jam x1; <button>Remove</button></li><li> Honey x3. <button>Remove</button></li></ul><p>Free shipping</p>
<h2>Order lines (2)</h2><ul><li> Jam x1; <button>Remove</button></li><li> Honey x3. <button>Remove</button></li></ul><p>Add 1 more for free shipping</p>
<h2 class="empty">Order lines (0)</h2><ul><li>The cart is empty</li></ul><p>Add 3 more for free shipping</p>
```

### Разбор

- Первая строка: три позиции, у последней точка вместо точки с запятой (`$last`), а условие `lines().length > 2` включило «Free shipping».
- После удаления «Tea» в списке две позиции: `@for` перерисовал список, заголовок показывает `(2)`, а ветка `@else` пишет `Add 1 more`.
- После удаления всех строк сработал `@empty`, а класс `empty` появился на заголовке: `[class.empty]` следует за выражением.
- `track line.id` обязателен: он говорит Angular, какая строка какая, поэтому при удалении строки остальные узлы переиспользуются.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вывести значение в текст | `{{ }}` | — |
| включить `disabled`, `hidden` | `[disabled]="..."` | строка `disabled="{{ x }}"`: значение станет строкой |
| переключить класс | `[class.active]="cond"` | склейка строки классов |
| показать блок по условию | `@if` / `@else` | `[hidden]`, если блок тяжёлый: он всё равно создаётся |
| вывести список | `@for` с `track` | `@for` без стабильного ключа |
| сложная логика отображения | метод или вычисляемое значение в классе ([модуль 03](../03-signals/basics.ru.md)) | длинные выражения в шаблоне |

Сравнение с аналогами: В [React](../../../react/modules/01-components-and-jsx/basics.ru.md) разметка — JSX: условия и списки пишут обычными `if` и `map`; в Angular для них есть отдельные блоки, и компилятор проверяет типы в шаблоне. Старые директивы `*ngIf` и `*ngFor` заменены блоками `@if` и `@for`; про директивы — [модуль 06](../06-directives-and-pipes/basics.ru.md).

## Попробуйте сами

1. Что покажет `<p>{{ missing }}</p>`, если `missing` равно `null`?
2. Почему у `@for` обязателен `track`?
3. Чем `[class.active]="cond"` отличается от `class="active"`?

<details>
<summary>Ответы</summary>

1. Пустую строку: `null` и `undefined` выводятся как пустой текст (см. раздел «Интерполяция»).
2. `track` сообщает Angular, какой элемент списка какой. По ключу фреймворк переиспользует DOM-узлы и не перерисовывает весь список при изменении.
3. `class="active"` фиксирует класс всегда, `[class.active]` добавляет и убирает его по значению выражения.

</details>

## Итоги

- `{{ }}` выводит значение, `[prop]` и `[attr.x]` связывают свойства и атрибуты, `[class.x]` и `[style.x]` — классы и стили.
- `(event)` вызывает метод; `$event` — объект события, `keyup.enter` — фильтр клавиши.
- `@if`/`@else` показывает блок по условию, `@switch` выбирает из вариантов.
- `@for` требует `track`, имеет `@empty` и переменные `$index`, `$last`, `$count`.
- Сигнал в шаблоне читают как функцию: `lines()`.

**Дальше:** состояние в примерах хранится в сигналах. Что такое `signal`, `computed` и `effect` и как они связаны с обновлением шаблона — в [модуле 03](../03-signals/basics.ru.md).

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

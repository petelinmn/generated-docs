---
title: "Упражнения: 12 · Обнаружение изменений"
lang: ru
track: angular
kind: module
doc: exercises
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Упражнения: 12 · Обнаружение изменений

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Часы

**Задача:** исправьте компонент: значение из таймера должно появиться на экране.

**Ожидаемый результат:** `tick`.

<details><summary>Подсказка</summary>

Сигнал вместо поля.

</details>

<details><summary>Решение</summary>

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-clock', template: `{{ text() }}` })
class Clock {
  protected readonly text = signal('');
  constructor() {
    setTimeout(() => this.text.set('tick'), 5);
  }
}

const fixture = await render(Clock);
await new Promise((resolve) => setTimeout(resolve, 20));
console.log(html(fixture));
```

```text
tick
```

</details>

## 2. Список задач

**Задача:** добавление элемента должно обновлять дочерний компонент.

**Ожидаемый результат:** `a,b`.

<details><summary>Подсказка</summary>

Новый массив.

</details>

<details><summary>Решение</summary>

```ts
import { Component, input, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-list', template: `{{ items().join() }}` })
class List {
  readonly items = input.required<readonly string[]>();
}

@Component({ selector: 'app-page', imports: [List], template: `<app-list [items]="items()" />` })
class Page {
  readonly items = signal<readonly string[]>(['a']);
  add(item: string): void {
    this.items.update((list) => [...list, item]);
  }
}

const fixture = await render(Page);
fixture.componentInstance.add('b');
await fixture.whenStable();
console.log((fixture.nativeElement as HTMLElement).textContent);
```

```text
a,b
```

</details>

## 3. Прокрутка к новому

**Задача:** после добавления сообщения выведите текст последнего элемента списка из DOM.

**Ожидаемый результат:** `second`.

<details><summary>Подсказка</summary>

`afterNextRender` с `injector`.

</details>

<details><summary>Решение</summary>

```ts
import { afterNextRender, Component, ElementRef, inject, Injector, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-chat', template: `@for (m of messages(); track $index) { <p>{{ m }}</p> }` })
class Chat {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  readonly messages = signal(['first']);

  send(message: string): void {
    this.messages.update((m) => [...m, message]);
    afterNextRender(
      () => console.log(this.host.nativeElement.querySelector('p:last-of-type')?.textContent),
      { injector: this.injector },
    );
  }
}

const fixture = await render(Chat);
fixture.componentInstance.send('second');
await fixture.whenStable();
```

```text
second
```

</details>

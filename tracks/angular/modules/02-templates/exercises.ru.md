---
title: "Упражнения: 02 · Шаблоны"
lang: ru
track: angular
kind: module
doc: exercises
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 02 · Шаблоны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Список задач

**Задача:** покажите задачи, выполненные пометьте классом `done`, под списком — число невыполненных.

**Ожидаемый результат:** Один `li.done` и `1 left`.

<details><summary>Подсказка</summary>

`[class.done]` и `@let`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-tasks',
  template: `
    <ul>
      @for (task of tasks(); track task.id) {
        <li [class.done]="task.done">{{ task.title }}</li>
      }
    </ul>
    @let left = open();
    <p>{{ left }} left</p>
  `,
})
class Tasks {
  protected readonly tasks = signal([
    { id: 1, title: 'tea', done: true },
    { id: 2, title: 'jam', done: false },
  ]);

  protected open(): number {
    return this.tasks().filter((t) => !t.done).length;
  }
}

console.log(html(await render(Tasks)));
```

```text
<ul><li class="done">tea</li><li>jam</li></ul><p>1 left</p>
```

</details>

## 2. Фильтр по вводу

**Задача:** поле ввода фильтрует список имён; введите `an`.

**Ожидаемый результат:** Остаются `Ann` и `Dan`.

<details><summary>Подсказка</summary>

Храните запрос в сигнале.

</details>

<details><summary>Решение</summary>

```ts
import { Component, computed, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-search',
  template: `
    <input (input)="query.set($any($event.target).value)" />
    @for (name of matches(); track name) {
      <p>{{ name }}</p>
    } @empty {
      <p>No matches</p>
    }
  `,
})
class Search {
  protected readonly query = signal('');
  private readonly names = ['Ann', 'Bob', 'Dan'];
  protected readonly matches = computed(() =>
    this.names.filter((n) => n.toLowerCase().includes(this.query().toLowerCase())),
  );
}

const fixture = await render(Search);
const root = fixture.nativeElement as HTMLElement;
const input = root.querySelector('input')!;
input.value = 'an';
input.dispatchEvent(new Event('input'));
await fixture.whenStable();
console.log([...root.querySelectorAll('p')].map((p) => p.textContent).join());
```

```text
Ann,Dan
```

</details>

## 3. Состояние загрузки

**Задача:** по объединению `loading | error | ready` покажите разный текст с проверкой полноты.

**Ожидаемый результат:** `Loading…`, затем `3 items`.

<details><summary>Подсказка</summary>

`@let` и `@default never(state);`.

</details>

<details><summary>Решение</summary>

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

type State = { kind: 'loading' } | { kind: 'error'; reason: string } | { kind: 'ready'; items: number };

@Component({
  selector: 'app-state',
  template: `
    @let current = state();
    @switch (current.kind) {
      @case ('loading') { <p>Loading…</p> }
      @case ('error') { <p>{{ current.reason }}</p> }
      @case ('ready') { <p>{{ current.items }} items</p> }
      @default never(current);
    }
  `,
})
class StateView {
  readonly state = signal<State>({ kind: 'loading' });
}

const fixture = await render(StateView);
console.log(html(fixture));
fixture.componentInstance.state.set({ kind: 'ready', items: 3 });
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>Loading…</p>
<p>3 items</p>
```

</details>

---
title: "19 · Application architecture"
lang: en
track: angular
kind: module
doc: overview
slug: 19-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 19 · Application architecture

🌐 [Русский](overview.ru.md) · **English**

> Architecture answers where new code goes and what may depend on what. In Angular the main tools are feature folders, dependency injection and lazy routes.

## In short

Based on the [official style guide](https://angular.dev/style-guide); the rest are common techniques, not framework requirements.

## Key ideas

- Group by feature, not by file type.
- Components present, logic lives separately.
- A feature depends on an abstraction, not on concrete HTTP.
- One `provide…` function per capability.
- Dependencies flow one way.

## Minimal example

```ts
import { Component, computed, inject, input, output, Service, signal } from '@angular/core';
import { render } from './harness';

type Task = { id: number; title: string; done: boolean };

@Service()
class Tasks {
  private readonly list = signal<readonly Task[]>([{ id: 1, title: 'write', done: false }]);
  readonly all = this.list.asReadonly();
  readonly left = computed(() => this.list().filter((t) => !t.done).length);
  complete(id: number): void {
    this.list.update((l) => l.map((t) => (t.id === id ? { ...t, done: true } : t)));
  }
}

// Presentational: inputs in, events out, no services.
@Component({
  selector: 'app-task-list',
  template: `@for (t of tasks(); track t.id) {
    <button (click)="done.emit(t.id)">{{ t.title }}{{ t.done ? ' ✓' : '' }}</button>
  }`,
})
class TaskList {
  readonly tasks = input.required<readonly Task[]>();
  readonly done = output<number>();
}

// Container: connects the view to the state.
@Component({
  selector: 'app-tasks-page',
  imports: [TaskList],
  template: `<p>left: {{ store.left() }}</p><app-task-list [tasks]="store.all()" (done)="store.complete($event)" />`,
})
class TasksPage {
  protected readonly store = inject(Tasks);
}

const fixture = await render(TasksPage);
const el = fixture.nativeElement as HTMLElement;
console.log(el.textContent!.trim());
el.querySelector('button')!.click();
await fixture.whenStable();
console.log(el.textContent!.trim());
```

```text
left: 1write
left: 0write ✓
```

## When to use and when not

| Size | Enough |
|---|---|
| a few screens | feature folders, services |
| dozens of screens | lazy sections, a data access layer, import rules |
| several apps and teams | libraries in one workspace |

Do not add layers that have no second implementation or reader.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | structure and separation of roles |
| [2. Advanced theory](advanced.en.md) | boundaries, providers, libraries |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 19-architecture level 5` |
| 6. Tests | not created yet — `/learn angular 19-architecture level 6` |

## Related materials

- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [11 · State management](../../modules/11-state-management/overview.en.md)
- [17 · Dynamic components and DI](../../modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

---
title: "19 · Application architecture: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 19 · Application architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Project structure and class roles.

## Feature folders

```text
src/app/
├── app.ts, app.config.ts, app.routes.ts
├── cart/
│   ├── cart-page.ts
│   ├── cart-store.ts
│   └── cart-store.spec.ts
├── orders/
└── shared/
```

A file is named after its main identifier with hyphens (`cart-store.ts`), and its test sits next to it. The style guide advises against `components` and `services` folders and `utils.ts` files.

## Presentation and wiring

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

## Rules for classes

| Style guide rule | Why |
|---|---|
| `inject()` over constructor parameters | readability and types |
| inputs, outputs, queries and dependencies at the top | the shape is visible |
| `protected` for template-only members | public means API |
| `readonly` for `input`, `output`, queries | they are not reassigned |
| name handlers by action: `save()`, not `onClick()` | the template reads well |
| `[class.x]` over `NgClass` | simpler and cheaper |

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [11 · State management](../../modules/11-state-management/overview.en.md)
- [17 · Dynamic components and DI](../../modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)

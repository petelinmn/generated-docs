---
title: "19 · Архитектура приложения: базовая теория"
lang: ru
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

# 19 · Архитектура приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Структура проекта и роли классов.

## Папки по функциональности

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

Файл называют по главному имени в нём через дефис (`cart-store.ts`), тест лежит рядом. Папки `components`, `services` и файлы `utils.ts` style guide советует не заводить.

## Отображение и связь с состоянием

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

## Правила для классов

| Правило style guide | Зачем |
|---|---|
| `inject()` вместо параметров конструктора | читаемость и типы |
| входы, выходы, запросы и зависимости — в начале класса | видно устройство |
| `protected` для того, что читает только шаблон | публичное — это API |
| `readonly` для `input`, `output`, запросов | их не переприсваивают |
| имя обработчика по действию: `save()`, а не `onClick()` | смысл в шаблоне |
| `[class.x]` вместо `NgClass` | проще и дешевле |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [11 · Управление состоянием](../../modules/11-state-management/overview.ru.md)
- [17 · Динамические компоненты и DI](../../modules/17-dynamic-components-and-advanced-di/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)

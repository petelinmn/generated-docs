---
title: "19 · Архитектура приложения"
lang: ru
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

# 19 · Архитектура приложения

🌐 **Русский** · [English](overview.en.md)

> Архитектура отвечает на вопрос, куда положить новый код и что от чего может зависеть. В Angular основные инструменты для этого — папки по функциональности, внедрение зависимостей и ленивые маршруты.

## Коротко

Опирается на [официальный style guide](https://angular.dev/style-guide); остальное — распространённые приёмы, а не требования фреймворка.

## Ключевые идеи

- Группируйте по функциональности, а не по типу файлов.
- Компоненты отображают, логика — отдельно.
- Функция зависит от абстракции, а не от конкретного HTTP.
- Одна функция `provide…` на возможность.
- Зависимости идут в одну сторону.

## Минимальный пример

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

## Когда использовать и когда нет

| Размер | Достаточно |
|---|---|
| несколько экранов | папки по функциям, сервисы |
| десятки экранов | ленивые разделы, слой доступа к данным, правила импортов |
| несколько приложений и команд | библиотеки в одном workspace |

Не вводите слои, у которых нет второй реализации или читателя.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структура и разделение ролей |
| [2. Продвинутая теория](advanced.ru.md) | границы, провайдеры, библиотеки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 19-architecture level 5` |
| 6. Тесты | пока не создан — `/learn angular 19-architecture level 6` |

## Связанные материалы

- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [11 · Управление состоянием](../../modules/11-state-management/overview.ru.md)
- [17 · Динамические компоненты и DI](../../modules/17-dynamic-components-and-advanced-di/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

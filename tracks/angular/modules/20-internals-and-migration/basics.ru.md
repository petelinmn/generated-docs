---
title: "20 · Внутреннее устройство и миграции: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-24
---

# 20 · Внутреннее устройство и миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Последний модуль базового курса касается двух вопросов. Первый: как устроено то, с чем работал читатель, — компилятор превращает шаблоны в код. Второй: как обновлять проект, когда выходят новые версии Angular и старые приёмы заменяются новыми. К концу модуля читатель умеет:

- объяснить, что делает компилятор с шаблоном (AOT) и почему ошибки находятся при сборке;
- обновить проект командой `ng update` и применить миграции;
- перевести компонент на `@if`, `@for`, `input()` и `output()` и знать, что миграция сделает не сама.

## Модель: чертёж и переезд

Шаблон в `@Component` — чертёж, а браузеру нужны команды «создай элемент», «поставь текст». **Компилятор** (Ivy/AOT, ahead-of-time) заранее, при сборке, превращает чертёж в функцию из таких инструкций: она создаёт DOM один раз, а потом при каждом изменении обновляет только изменившиеся привязки. Поэтому ошибки шаблона находятся ещё до запуска (`NG8001`, `TS2339` в [модуле 01](../01-basics-and-cli/basics.ru.md)), а код в браузере небольшой. **Миграция** (migration) — переезд на новые приёмы: `ng update` обновляет пакеты, а схематики (`ng generate @angular/core:<имя>`) переписывают код автоматически, но то, что нельзя переписать без риска, оставляют вам.

```mermaid
flowchart LR
  T["template (blueprint)"] --> C["compiler at build time"]
  C --> F["function of Ivy instructions"]
  F --> D["DOM created once, bindings updated"]
  U["ng update + schematics"] --> N["new APIs: @if, @for, input(), output()"]
```

## Обновление версии

```bash
ng update                        # what can be updated
ng update @angular/core @angular/cli
```

`ng update` меняет версии в `package.json` и запускает миграции, поставляемые с пакетами. Переходите по одной мажорной версии, начиная с чистого рабочего дерева, и после каждой прогоняйте сборку и тесты.

> ⚠️ Проверить: 

## Было

```ts
import { NgClass, NgForOf, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Cart } from '../cart';

@Component({
  selector: 'app-legacy',
  imports: [NgIf, NgForOf, NgClass],
  template: `
    <p *ngIf="title; else none" [ngClass]="{ big: large }">{{ title }}</p>
    <ng-template #none><p>untitled</p></ng-template>
    <button *ngFor="let item of items" (click)="picked.emit(item)">{{ item }}</button>
  `,
})
export class Legacy {
  @Input() title = '';
  @Input() large = false;
  @Input() items: string[] = [];
  @Output() picked = new EventEmitter<string>();

  constructor(private readonly cart: Cart) {}
}
```

## Стало

Последовательно запущены `control-flow`, `ngclass-to-class`, `signal-input-migration`, `output-migration`, `inject-migration` и `cleanup-unused-imports`, каждая командой `ng generate @angular/core:<имя>`:

```ts
import { Component, Input, input, output, inject } from '@angular/core';
import { Cart } from '../cart';

@Component({
  selector: 'app-legacy',
  template: `
    @if (title) {
      <p [class.big]="large()">{{ title }}</p>
    } @else {
      <p>untitled</p>
    }
    @for (item of items(); track item) {
      <button (click)="picked.emit(item)">{{ item }}</button>
    }
  `,
})
export class Legacy {
  private readonly cart = inject(Cart);

  @Input() title = '';
  readonly large = input(false);
  readonly items = input<string[]>([]);
  readonly picked = output<string>();
}
```

## Что осталось руками

Вход `title` не перенесён, остался и лишний импорт `Input`. С флагом `--insert-todos` миграция объясняет причину:

```ts
  // TODO: Skipped for migration because:
  //  This input is used in a control flow expression (e.g. `@if` or `*ngIf`)
  //  and migrating would break narrowing currently.
  @Input() title = '';
```

Сигнальный вход читается вызовом, и TypeScript не сужает тип между двумя вызовами. Решение — `@if (title(); as value)`.

## Сценарий: старый и новый компонент рядом

Один и тот же компонент записан в старом стиле (`*ngIf`, `*ngFor`, `@Input`, `@Output`) и в новом (`@if`, `@for`, `input()`, `output()`). Родитель выводит оба с одинаковыми данными, и выводы сравниваются. В конце показано, во что компилятор превращает шаблон.

```ts
import { NgClass, NgForOf, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output, input, output, signal } from '@angular/core';
import { render, html } from './harness';

// Before: the old style (directives, decorators)
@Component({
  selector: 'app-legacy',
  imports: [NgIf, NgForOf, NgClass],
  template: `
    <p *ngIf="title; else none" [ngClass]="{ big: large }">{{ title }}</p>
    <ng-template #none><p>untitled</p></ng-template>
    <button *ngFor="let item of items" (click)="picked.emit(item)">{{ item }}</button>
  `,
})
class Legacy {
  @Input() title = '';
  @Input() large = false;
  @Input() items: string[] = [];
  @Output() picked = new EventEmitter<string>();
}

// After: control flow, signal inputs, output()
@Component({
  selector: 'app-modern',
  template: `
    @if (title(); as value) {
      <p [class.big]="large()">{{ value }}</p>
    } @else {
      <p>untitled</p>
    }
    @for (item of items(); track item) {
      <button (click)="picked.emit(item)">{{ item }}</button>
    }
  `,
})
class Modern {
  readonly title = input('');
  readonly large = input(false);
  readonly items = input<string[]>([]);
  readonly picked = output<string>();
}

@Component({
  selector: 'app-compare',
  imports: [Legacy, Modern],
  template: `
    <app-legacy [title]="title()" [large]="true" [items]="['tea', 'jam']" (picked)="log.push('legacy ' + $event)" />
    <app-modern [title]="title()" [large]="true" [items]="['tea', 'jam']" (picked)="log.push('modern ' + $event)" />
  `,
})
class Compare {
  readonly title = signal('Order');
  readonly log: string[] = [];
}

const fixture = await render(Compare);
const root = fixture.nativeElement as HTMLElement;
const strip = (s: string) => s.replace(/<!--[\s\S]*?-->/g, '').replace(/<\/?app-(legacy|modern)>/g, '').replace(/\s+/g, ' ').trim();
const [legacy, modern] = Array.from(root.children);
console.log('legacy:', strip(legacy.outerHTML));
console.log('modern:', strip(modern.outerHTML));

legacy.querySelector('button')!.click();
modern.querySelector('button')!.click();
fixture.componentInstance.title.set('');
await fixture.whenStable();
console.log('events:', fixture.componentInstance.log.join(', '));
console.log('empty title, legacy:', strip(legacy.outerHTML).split('<button')[0]);
console.log('empty title, modern:', strip(modern.outerHTML).split('<button')[0]);

// The compiler turned the template into a function of instructions
const compiled = String((Modern as any).ɵcmp.template).replace(/\s+/g, ' ');
console.log('compiled template starts with:', compiled.slice(0, 130));

```

```text
legacy: <p class="big">Order</p><button>tea</button><button>jam</button>
modern: <p class="big">Order</p><button>tea</button><button>jam</button>
events: legacy tea, modern tea
empty title, legacy: <p>untitled</p>
empty title, modern: <p>untitled</p>
compiled template starts with: function Modern_Template(rf, ctx) { if (rf & 1) { i0.ɵɵconditionalCreate(0, Modern_Conditional_0_Template, 2, 3, "p", 0)(1, Modern
```

### Разбор

- Оба варианта дали одинаковую разметку и одинаковые события: миграция меняет форму кода, но не поведение.
- При пустом заголовке оба показали `untitled`: условие `*ngIf="title"` и `@if (title(); as value)` одинаково считают пустую строку ложью.
- Запись `@if (title(); as value)` — приём для сигнального входа: значение сохраняется в `value`, и TypeScript выводит тип после проверки (в разделе «Что остаётся сделать вручную» объясняется, почему миграция сама этот вход не заменила).
- Шаблон не интерпретируется в браузере: компилятор превратил его в функцию из вызовов инструкций (например, `ɵɵconditionalCreate`), которая создаёт DOM и обновляет только изменившиеся привязки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| подтянуть версию Angular | `ng update` по одной мажорной версии | прыжок через несколько версий |
| перевести шаблоны на `@if`/`@for` | миграция `control-flow` | ручная правка сотен файлов |
| перевести входы и выходы на новый API | миграции `signal-input-migration`, `output-migration` | оставить как есть, если нет причин: старый API работает |
| понять ошибку в сгенерированном коде | чтение шаблона и инструкций, отладка в браузере | попытки обойти ошибку, не понимая причину |
| проверить, что миграция ничего не сломала | сборка и тесты после каждого шага ([модуль 13](../13-testing/basics.ru.md)) | миграция сразу всех пакетов без проверки |

Сравнение с аналогами: В [React](../../../react/overview.ru.md) JSX превращается в вызовы функций при сборке, а изменения находятся сравнением виртуального дерева во время работы; Angular заранее генерирует код, который знает, какие именно места обновлять. Для Blazor и Angular общий принцип — компоненты, но [Blazor](../../../blazor/overview.ru.md) выполняется на .NET.

## Попробуйте сами

1. Что изменится в выводе сценария, если вместо `@if (title(); as value)` написать `@if (title())` и использовать `{{ title() }}`?
2. Почему нельзя «перепрыгнуть» с версии 19 сразу на 22?
3. Что делает схематика `cleanup-unused-imports` и зачем её запускают последней?

<details>
<summary>Ответы</summary>

1. Вывод останется тем же: значение читается из сигнала повторно. Приём `as value` нужен для сужения типа и для того, чтобы читать сигнал один раз.
2. Миграции пакета рассчитаны на переход с предыдущей мажорной версии: они знают, что изменилось именно в этой паре версий. Прыжок через версии пропускает промежуточные миграции.
3. Удаляет из `imports` компонентов директивы и каналы, которые перестали использоваться после остальных миграций (например, `NgIf`), поэтому запускается в конце.

</details>

## Итоги

- Компилятор превращает шаблон в функцию инструкций при сборке: ошибки находятся до запуска.
- `ng update` обновляет пакеты и запускает миграции; версии меняют по одной мажорной.
- Схематики `@angular/core` переводят код на `@if`/`@for`, сигнальные входы, `output()`, `inject()`.
- Часть кода миграция оставляет, например вход, на котором держится сужение типа; такие места правят вручную.
- После каждого шага запускают сборку и тесты.

**Дальше:** на этом базовый курс по Angular закончен: следующий уровень — [продвинутая теория](advanced.ru.md) этого модуля и других; [проект и задачи код-ревью трека](../../overview.ru.md) закрепляют материал.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)

## Источники

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)

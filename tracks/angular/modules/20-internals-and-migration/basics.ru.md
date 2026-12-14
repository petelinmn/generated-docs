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
updated: 2026-12-08
---

# 20 · Внутреннее устройство и миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Обновления и миграции.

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

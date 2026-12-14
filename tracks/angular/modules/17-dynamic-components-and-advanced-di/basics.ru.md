---
title: "17 · Динамические компоненты и продвинутое DI: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Динамические компоненты и продвинутое DI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Компоненты и разметка как значения.

## NgComponentOutlet

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, input, signal, Type } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-text', template: `<p>{{ value() }}</p>` })
class TextWidget {
  readonly value = input.required<string>();
}

@Component({ selector: 'app-bold', template: `<b>{{ value() }}</b>` })
class BoldWidget {
  readonly value = input.required<string>();
}

@Component({
  selector: 'app-host',
  imports: [NgComponentOutlet],
  template: `<ng-container *ngComponentOutlet="widget(); inputs: { value: 'hello' }" />`,
})
class Host {
  readonly widget = signal<Type<unknown>>(TextWidget);
}

const fixture = await render(Host);
console.log(html(fixture));
fixture.componentInstance.widget.set(BoldWidget);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-text><p>hello</p></app-text>
<app-bold><b>hello</b></app-bold>
```

## Создание из кода

```ts
import {
  Component, ComponentRef, input, inputBinding, output, outputBinding, signal, viewChild, ViewContainerRef,
} from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-toast', template: `<button (click)="closed.emit()">{{ text() }}</button>` })
class Toast {
  readonly text = input.required<string>();
  readonly closed = output<void>();
}

@Component({ selector: 'app-area', template: `<ng-container #slot />` })
class Area {
  private readonly slot = viewChild.required('slot', { read: ViewContainerRef });
  readonly message = signal('saved');

  show(): void {
    const ref: ComponentRef<Toast> = this.slot().createComponent(Toast, {
      bindings: [
        inputBinding('text', this.message), // stays reactive
        outputBinding('closed', () => ref.destroy()),
      ],
    });
  }
}

const fixture = await render(Area);
fixture.componentInstance.show();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.message.set('saved twice');
await fixture.whenStable();
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(JSON.stringify(html(fixture)));
```

```text
<app-toast><button>saved</button></app-toast>
<app-toast><button>saved twice</button></app-toast>
""
```

Компонент вставляется рядом с элементом-якорем и уничтожается вызовом `destroy`.

## Шаблон от вызывающего

```ts
import { NgTemplateOutlet } from '@angular/common';
import { Component, contentChild, input, TemplateRef } from '@angular/core';
import { render, html } from './harness';

type Row = { $implicit: string; index: number };

@Component({
  selector: 'app-list',
  imports: [NgTemplateOutlet],
  template: `@for (item of items(); track item) {
    <ng-container *ngTemplateOutlet="row(); context: { $implicit: item, index: $index }" />
  }`,
})
class List {
  readonly items = input.required<string[]>();
  protected readonly row = contentChild.required<TemplateRef<Row>>(TemplateRef);
}

@Component({
  selector: 'app-page',
  imports: [List],
  template: `<app-list [items]="['tea', 'jam']">
    <ng-template let-name let-i="index"><p>{{ i + 1 }}. {{ name }}</p></ng-template>
  </app-list>`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<app-list><p>1. tea</p><p>2. jam</p></app-list>
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)
- [Внедрение зависимостей в проектировании](../../../software-design/modules/07-dependency-injection/overview.ru.md)

## Источники

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)

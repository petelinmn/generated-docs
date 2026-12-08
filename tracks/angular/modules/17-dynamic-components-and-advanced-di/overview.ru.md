---
title: "17 · Динамические компоненты и продвинутое DI"
lang: ru
track: angular
kind: module
doc: overview
slug: 17-dynamic-components-and-advanced-di
part: 3
levels: [1, 2, 3, 4]
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Динамические компоненты и продвинутое DI

🌐 **Русский** · [English](overview.en.md)

> Не всегда известно заранее, какой компонент показать: виджеты дашборда, всплывающие окна, плагины. Angular умеет создавать компоненты из кода, а внедрение зависимостей — передавать им всё нужное.

## Коротко

Продолжает [внедрение зависимостей](../05-dependency-injection/overview.ru.md). Примеры выполнены на Angular 22.3.2.

## Ключевые идеи

- Сначала `@if` и `@switch`; динамика — когда набор неизвестен.
- `NgComponentOutlet` — декларативно.
- `createComponent` — из кода, с привязками.
- Шаблон можно передать как значение.
- Инжектор определяет, что получит созданный компонент.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| несколько известных вариантов | `@switch` |
| класс компонента приходит из данных | `NgComponentOutlet` |
| создать по действию и управлять временем жизни | `ViewContainerRef.createComponent` |
| вывести вне дерева компонента | `createComponent` и `attachView` |
| разметку задаёт вызывающий | `ng-template` и `NgTemplateOutlet` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | компонент, выбранный во время работы |
| [2. Продвинутая теория](advanced.ru.md) | создание из кода, инжекторы, расширяемость |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 17-dynamic-components-and-advanced-di level 5` |
| 6. Тесты | пока не создан — `/learn angular 17-dynamic-components-and-advanced-di level 6` |

## Связанные материалы

- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [15 · Производительность](../../modules/15-performance/overview.ru.md)
- [Композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)
- [Внедрение зависимостей в проектировании](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Angular: архитектура](../19-architecture/overview.ru.md)

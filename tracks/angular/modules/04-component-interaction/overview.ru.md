---
title: "04 · Взаимодействие компонентов"
lang: ru
track: angular
kind: module
doc: overview
slug: 04-component-interaction
part: 1
levels: [1, 2, 3, 4]
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Взаимодействие компонентов

🌐 **Русский** · [English](overview.en.md)

> Данные идут вниз через входы (`input`), события — вверх через выходы (`output`). Разметку родителя компонент принимает через `ng-content`, а к элементам своего шаблона обращается запросами.

## Коротко

Порядок хуков, проекция и запросы проверены запуском на Angular 22.3.2.

## Ключевые идеи

- `input` и `input.required` — сигналы только для чтения.
- `output` — событие компонента, оно не всплывает по DOM.
- `model` — вход с обратной связью, `[(x)]`.
- `ng-content` проецирует разметку родителя.
- Запросы `viewChild` и `contentChildren` тоже сигналы.

## Минимальный пример

```ts
import { Component, model, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-rating',
  template: `<button (click)="stars.set(stars() + 1)">{{ stars() }} stars</button>`,
})
class Rating {
  readonly stars = model(0);
}

@Component({
  selector: 'app-root',
  imports: [Rating],
  template: `<app-rating [(stars)]="value" (starsChange)="log($event)" /> parent: {{ value() }}`,
})
class App {
  readonly value = signal(3);
  protected log(v: number): void {
    console.log('starsChange', v);
  }
}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));

fixture.componentInstance.value.set(10); // parent to child
await fixture.whenStable();
console.log(html(fixture));
```

```text
starsChange 4
<app-rating><button>4 stars</button></app-rating> parent: 4
<app-rating><button>10 stars</button></app-rating> parent: 10
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Передать данные вниз | `input` |
| Сообщить родителю | `output` |
| Редактируемое значение | `model` |
| Обёртка с произвольным содержимым | `ng-content` |
| Фокус, измерения элемента | `viewChild` и `afterNextRender` |
| Связь далёких компонентов | сервис |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | input, output, проекция контента |
| [2. Продвинутая теория](advanced.ru.md) | model, запросы, жизненный цикл |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 04-component-interaction level 5` |
| 6. Тесты | пока не создан — `/learn angular 04-component-interaction level 6` |

## Связанные материалы

- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [Пропсы и композиция в React](../../../react/modules/02-props-and-composition/overview.ru.md)
- [Angular: внедрение зависимостей](../05-dependency-injection/overview.ru.md)
- [Angular: директивы и пайпы](../06-directives-and-pipes/overview.ru.md)
- [Angular: маршрутизация](../07-routing/overview.ru.md)
- [Angular: обнаружение изменений](../12-change-detection/overview.ru.md)
- [Angular: стили и анимации](../14-styling-and-animations/overview.ru.md)

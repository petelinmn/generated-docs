---
title: "02 · Шаблоны"
lang: ru
track: angular
kind: module
doc: overview
slug: 02-templates
part: 1
levels: [1, 2, 3, 4]
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Шаблоны

🌐 **Русский** · [English](overview.en.md)

> Шаблон Angular — это HTML с привязками: свойства в квадратных скобках, события в круглых, а ветвления и циклы записываются блоками `@if`, `@for`, `@switch`. Компилятор проверяет типы прямо в шаблоне.

## Коротко

Все примеры и сообщения об ошибках получены компиляцией `ngc` 22.3.2 и запуском в jsdom.

## Ключевые идеи

- `{{ }}` выводит текст, HTML не исполняется.
- `[x]` — свойство, `[attr.x]` — атрибут, `(x)` — событие.
- `@for` требует `track`.
- `@let` объявляет локальную переменную шаблона.
- Выражения шаблона — подмножество JavaScript без глобальных объектов.

## Минимальный пример

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <ul>
      @for (item of items(); track item.id; let i = $index, last = $last) {
        <li>{{ i + 1 }}/{{ $count }} {{ item.name }}{{ last ? '.' : ';' }}</li>
      } @empty {
        <li>Nothing here</li>
      }
    </ul>
  `,
})
class App {
  readonly items = signal([
    { id: 1, name: 'tea' },
    { id: 2, name: 'jam' },
  ]);
}

const fixture = await render(App);
console.log(html(fixture));

fixture.componentInstance.items.set([]);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<ul><li>1/2 tea;</li><li>2/2 jam.</li></ul>
<ul><li>Nothing here</li></ul>
```

## Когда использовать и когда нет

| Задача | Синтаксис |
|---|---|
| Вывести значение | `{{ value() }}` |
| Задать свойство элемента | `[disabled]="busy()"` |
| Атрибут без свойства (ARIA, SVG) | `[attr.aria-label]` |
| Переключить класс | `[class.active]` |
| Список | `@for … track` |
| Несколько вариантов одного значения | `@switch` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | привязки, события, @if и @for |
| [2. Продвинутая теория](advanced.ru.md) | @switch, @let, переменные шаблона |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 02-templates level 5` |
| 6. Тесты | пока не создан — `/learn angular 02-templates level 6` |

## Связанные материалы

- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [JSX и компоненты в React](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [Angular: сигналы](../03-signals/overview.ru.md)
- [Angular: взаимодействие компонентов](../04-component-interaction/overview.ru.md)
- [Angular: стили и анимации](../14-styling-and-animations/overview.ru.md)
- [Angular: безопасность](../18-security/overview.ru.md)

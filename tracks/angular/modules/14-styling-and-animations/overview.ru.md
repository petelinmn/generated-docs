---
title: "14 · Стили и анимации"
lang: ru
track: angular
kind: module
doc: overview
slug: 14-styling-and-animations
part: 2
levels: [1, 2, 3, 4]
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Стили и анимации

🌐 **Русский** · [English](overview.en.md)

> Стили компонента по умолчанию действуют только на его шаблон. Классы и стили меняют привязками, а появление и исчезновение элементов анимируют обычным CSS через `animate.enter` и `animate.leave`.

## Коротко

Примеры выполнены на Angular 22.3.2 в jsdom. jsdom не рисует страницу, поэтому проверялись разметка, классы и сгенерированный CSS, но не внешний вид.

## Ключевые идеи

- Стили компонента изолированы (`Emulated`).
- `:host` — сам элемент компонента.
- `[class.x]` и `[style.y]` — основные привязки.
- `animate.enter` и `animate.leave` вешают CSS-классы.
- `::ng-deep` лучше не использовать.

## Минимальный пример

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-bar',
  template: `<div class="bar"
    [class.active]="active()"
    [class]="extra()"
    [style.width.%]="percent()"
    [style.--accent]="color()"></div>`,
})
class Bar {
  readonly active = signal(true);
  readonly extra = signal(['round', 'wide']);
  readonly percent = signal(40);
  readonly color = signal('teal');
}

const fixture = await render(Bar);
console.log(html(fixture));
fixture.componentInstance.active.set(false);
fixture.componentInstance.percent.set(90);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<div class="bar round wide active" style="width: 40%; --accent: teal;"></div>
<div class="bar round wide" style="width: 90%; --accent: teal;"></div>
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| переключить состояние | `[class.x]` |
| числовое значение из кода | `[style.width.px]` |
| тема, настраиваемая снаружи | CSS-переменные |
| стиль самого элемента компонента | `:host` |
| общая типографика и сброс | глобальный файл стилей |
| анимация появления и ухода | `animate.enter`, `animate.leave` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стили компонента, классы |
| [2. Продвинутая теория](advanced.ru.md) | инкапсуляция, приоритеты, анимации |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 14-styling-and-animations level 5` |
| 6. Тесты | пока не создан — `/learn angular 14-styling-and-animations level 6` |

## Связанные материалы

- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [Браузер: DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

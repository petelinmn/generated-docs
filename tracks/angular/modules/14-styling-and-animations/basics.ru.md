---
title: "14 · Стили и анимации: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Стили и анимации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Стили компонента, классы и значения.

## Где писать стили

| Место | Действие |
|---|---|
| `styles` в `@Component` | строка CSS, только для этого компонента |
| `styleUrl` | файл рядом с компонентом |
| `styles.css` проекта | глобально |

Проект, созданный CLI, уже содержит `styles.css` и файл стилей у корневого компонента.

## Привязки классов и стилей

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

## Элемент компонента

```ts
import { Component, computed, input } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-badge',
  styles: `:host { display: inline-block } :host(.danger) { color: red }`,
  host: {
    class: 'badge',
    '[class.danger]': 'danger()',
    '[style.--size.px]': 'size()',
  },
  template: `<ng-content />`,
})
class Badge {
  readonly level = input(0);
  protected readonly danger = computed(() => this.level() > 2);
  protected readonly size = computed(() => 12 + this.level());
}

@Component({ selector: 'app-page', imports: [Badge], template: `<app-badge [level]="3" class="top">3</app-badge>` })
class Page {}

console.log(html(await render(Page)));
```

```text
<app-badge class="badge top danger" style="--size: 15px;">3</app-badge>
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [Браузер: DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)

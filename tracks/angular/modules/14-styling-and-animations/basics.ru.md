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
updated: 2026-12-24
---

# 14 · Стили и анимации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 13](../13-testing/basics.ru.md) приложение проверялось, а здесь оно получает внешний вид. К концу модуля читатель умеет:

- выбрать, где хранить стили: в компоненте, в файле рядом или глобально;
- переключать классы и стили привязками и передавать значения в CSS через переменные;
- стилизовать сам тег компонента через `:host` и `host`.

## Модель: стили со своей комнатой

**Инкапсуляция стилей** (style encapsulation) — свойство компонента: его CSS не выходит за его разметку. Angular помечает элементы компонента атрибутом и переписывает селекторы так, чтобы они требовали эту метку. Поэтому класс `.chip` в одном компоненте не окрашивает `.chip` в другом, и не нужно придумывать уникальные имена классов. Общий вид страницы (шрифты, цвета) задаётся глобальными стилями в `styles.css`, а детали — стилями компонентов. Переменные CSS (`--accent`) проходят через границу компонентов и служат каналом для настройки.

```mermaid
flowchart TD
  G["styles.css: global, fonts and variables"] --> P["page"]
  P --> C["StatusChip: styles scoped by _ngcontent mark"]
  P --> N["Banner: encapsulation None, global effect"]
  G -.->|"--css-variables"| C
```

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

## Сценарий: чип статуса заказа

Компонент `StatusChip` показывает статус заказа: класс `paid` включается привязкой, размер точки задаётся переменной CSS через `[style.--dot-size.px]`, а класс `compact` на самом теге компонента — через `host`. Компонент `Banner` отключает инкапсуляцию, чтобы показать разницу.

```ts
import { Component, ViewEncapsulation, input } from '@angular/core';
import { render } from './harness';

// Default encapsulation: the styles belong to this component only
@Component({
  selector: 'app-status-chip',
  styles: `
    :host { display: inline-block }
    .chip { color: #555 }
    .chip.paid { color: green }
  `,
  host: { '[class.compact]': 'compact()' },
  template: `<span class="chip" [class.paid]="status() === 'paid'" [style.--dot-size.px]="compact() ? 6 : 10">{{ status() }}</span>`,
})
class StatusChip {
  readonly status = input('new');
  readonly compact = input(false);
}

// No encapsulation: the style leaks to the whole page
@Component({
  selector: 'app-banner',
  encapsulation: ViewEncapsulation.None,
  styles: `.note { color: blue }`,
  template: `<i class="note">sale</i>`,
})
class Banner {}

@Component({
  selector: 'app-page',
  imports: [StatusChip, Banner],
  template: `
    <app-status-chip status="paid" [compact]="true" />
    <span class="chip">outside</span>
    <app-banner />
  `,
})
class Page {}

const fixture = await render(Page);
const clean = (text: string) => text.replace(/a-c\d+/g, 'a-c1').replace(/<!--[\s\S]*?-->/g, '').replace(/\s+/g, ' ');

console.log(clean((fixture.nativeElement as HTMLElement).innerHTML).trim());
for (const style of Array.from(document.head.querySelectorAll('style'))) console.log(clean(style.textContent ?? '').trim());

```

```text
<app-status-chip status="paid" _nghost-a-c1="" class="compact"><span _ngcontent-a-c1="" class="chip paid" style="--dot-size: 6px;">paid</span></app-status-chip><span class="chip">outside</span><app-banner><i class="note">sale</i></app-banner>
[_nghost-a-c1] { display: inline-block } .chip[_ngcontent-a-c1] { color: #555 } .chip.paid[_ngcontent-a-c1] { color: green }
.note { color: blue }
```

### Разбор

- Элемент внутри `StatusChip` получил атрибут `_ngcontent-a-c1`, а сам тег — `_nghost-a-c1`: это метки компонента, по которым применяется стиль.
- Правило `.chip` в стилях компонента превратилось в `.chip[_ngcontent-a-c1]`, а `:host` — в `[_nghost-a-c1]`: стиль действует только внутри компонента. Элемент `<span class="chip">outside</span>` на странице без метки не окрашен.
- Класс `compact` и переменная `--dot-size: 6px` вычислены из входов; `host` привязывает их к тегу `<app-status-chip>`.
- У `Banner` инкапсуляция отключена: правило `.note { color: blue }` осталось без меток и действует на любой элемент `.note` страницы. Так делают только для общих стилей.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| внешний вид одного компонента | `styles` / `styleUrl` с инкапсуляцией | глобальные стили с длинными именами |
| тема, шрифты, сброс стилей | глобальный `styles.css` и переменные CSS | дублирование в каждом компоненте |
| вид зависит от состояния | `[class.x]`, `[style.x]` | склейка строки `class` вручную |
| стиль самого тега компонента | `:host`, `host: { '[class.x]': ... }` | класс на обёртке внутри шаблона |
| стили, которые должны действовать глубоко внутри чужого компонента | переменные CSS | `ViewEncapsulation.None` и перекрытие чужих классов |

Сравнение с аналогами: В [React](../../../react/overview.ru.md) изоляцию стилей получают через CSS-модули или CSS-in-JS; в Angular она встроена в компонент. Принципы работы с DOM и событиями — в [JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.ru.md). Анимации входа и выхода элементов описаны в [документации](https://angular.dev/guide/animations); проверка запуском в Node.js (jsdom) здесь невозможна, поскольку вычисленные стили и переходы живут в браузере.

## Попробуйте сами

1. Почему `<span class="chip">outside</span>` на странице остался без цвета?
2. Что изменится, если у `StatusChip` указать `encapsulation: ViewEncapsulation.None`?
3. Как передать компоненту цвет акцента, не меняя его кода?

<details>
<summary>Ответы</summary>

1. Селектор `.chip` переписан в `.chip[_ngcontent-a-c1]`, а у элемента страницы такой метки нет.
2. Метки пропадут, и `.chip { color: #555 }` начнёт действовать на любые `.chip` на странице, в том числе на `outside`.
3. Переменной CSS на теге: `<app-status-chip style="--accent: teal">`, а внутри компонента стиль читает `var(--accent)`. Переменные проходят через границу инкапсуляции.

</details>

## Итоги

- Стили компонента: `styles` (строка) или `styleUrl` (файл); глобальные — в `styles.css`.
- Стили компонента изолированы метками `_ngcontent` и `_nghost`.
- `[class.x]`, `[class]`, `[style.x]` переключают вид по состоянию; переменные CSS задаются через `[style.--name]`.
- `:host` и `host` стилизуют сам тег компонента.
- Анимации и проверка в реальном браузере выходят за рамки Node.js: пишутся и проверяются в приложении.

**Дальше:** приложение выглядит прилично, и дальше важно, чтобы оно было быстрым: ленивая загрузка, `@defer` и размер сборки — в [модуле 15](../15-performance/basics.ru.md).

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

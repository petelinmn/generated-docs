---
title: "06 · Директивы и пайпы: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Директивы и пайпы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Типизированный контекст

```ts
import { Component, Directive, inject, input, OnInit, TemplateRef, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

type RepeatContext = { $implicit: number; total: number };

@Directive({ selector: '[appRepeat]' })
class Repeat implements OnInit {
  readonly appRepeat = input.required<number>();
  private readonly template = inject<TemplateRef<RepeatContext>>(TemplateRef);
  private readonly container = inject(ViewContainerRef);

  // Types the let- variables in templates.
  static ngTemplateContextGuard(_directive: Repeat, context: unknown): context is RepeatContext {
    return true;
  }

  ngOnInit(): void {
    const total = this.appRepeat();
    for (let i = 1; i <= total; i++) {
      this.container.createEmbeddedView(this.template, { $implicit: i, total });
    }
  }
}

@Component({
  selector: 'app-root',
  imports: [Repeat],
  template: `<i *appRepeat="3; let n; let t = total">{{ n }}/{{ t }} </i>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<i>1/3 </i><i>2/3 </i><i>3/3 </i>
```

## hostDirectives

```ts
import { Component, Directive, input, output } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: '[appTooltip]',
  host: { '[attr.title]': 'text()', '(click)': 'opened.emit()' },
})
class Tooltip {
  readonly text = input('');
  readonly opened = output<void>();

  constructor() {
    console.log('tooltip directive');
  }
}

@Component({
  selector: 'app-help',
  hostDirectives: [{ directive: Tooltip, inputs: ['text: hint'], outputs: ['opened'] }],
  template: `?`,
})
class Help {
  constructor() {
    console.log('help component');
  }
}

@Component({
  selector: 'app-root',
  imports: [Help],
  template: `<app-help hint="Shortcuts" (opened)="log()" />`,
})
class App {
  protected log(): void {
    console.log('opened');
  }
}

const fixture = await render(App);
console.log(html(fixture).replace(' hint="Shortcuts"', ''));
(fixture.nativeElement as HTMLElement).querySelector('app-help')!.dispatchEvent(new MouseEvent('click'));
```

```text
tooltip directive
help component
<app-help title="Shortcuts">?</app-help>
opened
```

Входы и выходы директивы не видны снаружи, пока не перечислены. Конструктор директивы выполняется раньше компонента.

## exportAs

```ts
import { Component, Directive, signal } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appToggle]', exportAs: 'toggle' })
class Toggle {
  readonly open = signal(false);
  flip(): void {
    this.open.update((v) => !v);
  }
}

@Component({
  selector: 'app-root',
  imports: [Toggle],
  template: `
    <section appToggle #panel="toggle">
      <button (click)="panel.flip()">Details</button>
      @if (panel.open()) { <p>More text</p> }
    </section>
  `,
})
class App {}

const fixture = await render(App);
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture).replace(' apptoggle=""', ''));
```

```text
<section><button>Details</button><p>More text</p></section>
```

## Конфликт привязок

```ts
import { Component, Directive } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appCard]', host: { class: 'from-directive', '[style.color]': "'red'" } })
class Card {}

@Component({
  selector: 'app-root',
  imports: [Card],
  template: `<div appCard class="static" [style.color]="'blue'">x</div>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<div appcard="" class="from-directive static" style="color: blue;">x</div>
```

Классы объединяются, а при споре за стиль побеждает привязка из шаблона.

## Справочник

| Пайп | Назначение |
|---|---|
| `uppercase`, `lowercase`, `titlecase` | регистр |
| `number`, `percent`, `currency` | числа |
| `date` | даты |
| `json` | отладка |
| `slice`, `keyvalue` | массивы и объекты |
| `async` | промис или `Observable` |
| `i18nPlural`, `i18nSelect` | выбор формы текста |

Вне шаблонов вместо пайпов используют функции `formatDate`, `formatNumber`, `formatCurrency`, `formatPercent`.

Директивы `NgIf`, `NgForOf`, `NgSwitch` помечены в типах Angular как устаревшие с версии 20.0: используйте `@if`, `@for`, `@switch`. У `NgClass` и `NgStyle` такой пометки нет, но привязки `[class]` и `[style]` обычно достаточны. Декораторы `@HostBinding` и `@HostListener` оставлены для совместимости; рекомендуется `host`.

> ⚠️ Проверить: 

## Подвохи

- Чистый пайп не замечает мутацию массива или объекта.
- Нечистый пайп с тяжёлой работой тормозит каждую проверку.
- `a ? b : c | pipe` применяет пайп только к `c`.
- `keyvalue` сортирует ключи, а не сохраняет порядок вставки.
- Формат даты и чисел зависит от локали приложения.
- На одном элементе допускается только одна структурная директива с `*`.
- Прямое изменение DOM через `ElementRef` мешает серверному рендерингу и может открыть XSS.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что задаёт `host`?</summary>

Привязки и обработчики элемента.

→ [основы](basics.ru.md#атрибутная-директива)

</details>

<details><summary>2. Чем разделяются параметры пайпа?</summary>

Двоеточиями.

→ [основы](basics.ru.md#встроенные-пайпы)

</details>

<details><summary>3. Нужно ли импортировать `uppercase`?</summary>

Да.

→ [основы](basics.ru.md#пайп-нужно-импортировать)

</details>

<details><summary>4. Когда вызывается чистый пайп?</summary>

При новом значении или ссылке.

→ [продвинутая](advanced.ru.md#чистый-пайп)

</details>

<details><summary>5. Что сильнее: пайп или `?:`?</summary>

Пайп.

→ [продвинутая](advanced.ru.md#приоритет-пайпа)

</details>

<details><summary>6. Кто отписывается у `async`?</summary>

Сам пайп.

→ [продвинутая](advanced.ru.md#async)

</details>

<details><summary>7. Что внедряет структурная директива?</summary>

`TemplateRef` и `ViewContainerRef`.

→ [продвинутая](advanced.ru.md#структурная-директива)

</details>

<details><summary>8. Зачем `ngTemplateContextGuard`?</summary>

Типизировать переменные `let`.

→ [эксперт](expert.ru.md#типизированный-контекст)

</details>

<details><summary>9. Видны ли входы host-директивы по умолчанию?</summary>

Нет.

→ [эксперт](expert.ru.md#hostdirectives)

</details>

<details><summary>10. Кто побеждает в споре за стиль?</summary>

Привязка шаблона.

→ [эксперт](expert.ru.md#конфликт-привязок)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [Строки, числа и даты в JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md)

## Источники

- [Directives](https://angular.dev/guide/directives)
- [Attribute directives](https://angular.dev/guide/directives/attribute-directives)
- [Structural directives](https://angular.dev/guide/directives/structural-directives)
- [Directive composition](https://angular.dev/guide/directives/directive-composition-api)
- [Pipes](https://angular.dev/guide/templates/pipes)
- [Host elements](https://angular.dev/guide/components/host-elements)

---
title: "06 · Директивы и пайпы: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Директивы и пайпы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Атрибутные директивы и пайпы.

## Атрибутная директива

```ts
import { Component, Directive, input } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: '[appHighlight]',
  host: {
    class: 'highlight',
    '[style.background-color]': 'appHighlight()',
  },
})
class Highlight {
  readonly appHighlight = input('yellow');
}

@Component({
  selector: 'app-root',
  imports: [Highlight],
  template: `<p [appHighlight]="'pink'">a</p><p appHighlight="orange">b</p>`,
})
class App {}

console.log(html(await render(App)));
```

```text
<p class="highlight" style="background-color: pink;">a</p><p apphighlight="orange" class="highlight" style="background-color: orange;">b</p>
```

`host` задаёт классы, стили, атрибуты и обработчики элемента.

## События хоста

```ts
import { Component, Directive, signal } from '@angular/core';
import { render, html } from './harness';

@Directive({
  selector: 'button[appOnce]',
  host: {
    '(click)': 'used.set(true)',
    '[disabled]': 'used()',
    '[attr.aria-pressed]': 'used()',
  },
})
class Once {
  protected readonly used = signal(false);
}

@Component({ selector: 'app-root', imports: [Once], template: `<button appOnce>Pay</button>` })
class App {}

const fixture = await render(App);
console.log(html(fixture));
(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<button apponce="" aria-pressed="false">Pay</button>
<button apponce="" aria-pressed="true" disabled="">Pay</button>
```

## Встроенные пайпы

```ts
import {
  CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe,
} from '@angular/common';
import { Component } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, JsonPipe, KeyValuePipe, PercentPipe, SlicePipe, TitleCasePipe, UpperCasePipe],
  template: `
    <p>{{ 'hello world' | uppercase }}</p>
    <p>{{ 'hello world' | titlecase }}</p>
    <p>{{ 1234.5 | currency }} | {{ 1234.5 | currency: 'EUR' : 'symbol' : '1.0-0' }}</p>
    <p>{{ 3.14159 | number: '1.2-2' }} | {{ 0.256 | percent: '1.1-1' }}</p>
    <p>{{ day | date }} | {{ day | date: 'yyyy-MM-dd HH:mm' : 'UTC' }}</p>
    <p>{{ list | slice: 1 : 3 }} | {{ data | json }}</p>
    <p>@for (entry of data | keyvalue; track entry.key) { {{ entry.key }}={{ entry.value }}; }</p>
  `,
})
class App {
  protected readonly day = new Date(Date.UTC(2026, 11, 7, 12, 30));
  protected readonly list = [1, 2, 3, 4];
  protected readonly data = { b: 2, a: 1 };
}

const fixture = await render(App);
for (const p of (fixture.nativeElement as HTMLElement).querySelectorAll('p')) console.log(p.textContent!.trim());
```

```text
HELLO WORLD
Hello World
$1,234.50 | €1,235
3.14 | 25.6%
Dec 7, 2026 | 2026-12-07 12:30
2,3 | {
  "b": 2,
  "a": 1
}
a=1;  b=2;
```

Параметры пайпа отделяются двоеточиями.

## Свой пайп

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'truncate' })
class TruncatePipe implements PipeTransform {
  transform(value: string, max = 10): string {
    return value.length > max ? `${value.slice(0, max)}…` : value;
  }
}

@Component({
  selector: 'app-root',
  imports: [TruncatePipe],
  template: `<p>{{ title() | truncate }}</p><p>{{ title() | truncate: 3 }}</p>`,
})
class App {
  protected readonly title = signal('Dependency injection');
}

console.log(html(await render(App)));
```

```text
<p>Dependency…</p><p>Dep…</p>
```

## Пайп нужно импортировать

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ 'a' | uppercase }}`,
})
export class App {}
```

```text
main.ts:5:23 - error NG8004: No pipe found with name 'uppercase'.
To fix this, import the "UpperCasePipe" class from "@angular/common" and add it to the "imports" array of the component.

5   template: `{{ 'a' | uppercase }}`,
                        ~~~~~~~~~
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

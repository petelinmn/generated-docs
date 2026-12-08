---
title: "14 · Стили и анимации: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 14 · Стили и анимации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Как работает изоляция

```ts
import { Component } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-card',
  styles: `
    :host { display: block }
    p { color: red }
    :host(.big) p { font-size: 2em }
    ::ng-deep em { color: blue }
  `,
  template: `<p>text</p>`,
})
class Card {}

const fixture = await render(Card);
console.log((fixture.nativeElement as HTMLElement).innerHTML);
console.log(document.querySelector('style')!.textContent!.trim());
```

```text
<p _ngcontent-a-c677091856="">text</p>
[_nghost-a-c677091856] { display: block }
    p[_ngcontent-a-c677091856] { color: red }
    .big[_nghost-a-c677091856]   p[_ngcontent-a-c677091856] { font-size: 2em }
      em { color: blue }
```

Angular добавляет элементам атрибуты и дописывает их в селекторы. Правило под `::ng-deep` осталось без атрибута: оно действует на всю страницу.

## Режимы инкапсуляции

```ts
import { Component, ViewEncapsulation } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-open', encapsulation: ViewEncapsulation.None, styles: `p { margin: 0 }`, template: `<p>a</p>` })
class Open {}

@Component({ selector: 'app-shadow', encapsulation: ViewEncapsulation.ShadowDom, styles: `p { color: green }`, template: `<p>b</p>` })
class Shadow {}

@Component({ selector: 'app-page', imports: [Open, Shadow], template: `<app-open /><app-shadow />` })
class Page {}

const fixture = await render(Page);
const el = fixture.nativeElement as HTMLElement;
const styles = (root: ParentNode) => [...root.querySelectorAll('style')].map((s) => s.textContent);

console.log('document:', styles(document));
console.log('shadow root:', styles(el.querySelector('app-shadow')!.shadowRoot!));
console.log('light DOM of app-shadow:', JSON.stringify(el.querySelector('app-shadow')!.innerHTML));
```

```text
document: [ 'p { margin: 0 }' ]
shadow root: [ 'p { margin: 0 }', 'p { color: green }' ]
light DOM of app-shadow: ""
```

| Режим | Поведение |
|---|---|
| `Emulated` | по умолчанию: изоляция атрибутами; глобальные стили действуют |
| `ShadowDom` | настоящий Shadow DOM; меняются распространение событий и работа `slot` |
| `ExperimentalIsolatedShadowDom` | Shadow DOM только со своими стилями |
| `None` | стили компонента глобальны |

В этом запуске в shadow root попали и глобальные стили соседнего компонента.

> ⚠️ Проверить: 

## Приоритет привязок

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-demo',
  template: `
    <i class="a b" [class.a]="false">1</i>
    <i style="color: red" [style]="{ color: 'green' }">2</i>
    <i [style]="{ color: 'green' }" [style.color]="'blue'">3</i>
    <i style="color: red" [style.color]="null">4</i>
    <i style="color: red" [style.color]="undefined">5</i>
  `,
})
class Demo {}

console.log(html(await render(Demo)).replaceAll('</i>', '</i>\n').trim());
```

```text
<i class="b">1</i>
<i style="color: green;">2</i>
<i style="color: blue;">3</i>
<i style="">4</i>
<i style="color: red;">5</i>
```

`null` убирает значение, даже заданное статически, а `undefined` уступает ему.

## Привязка в host против шаблона

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-box', host: { '[style.color]': '"red"' }, template: `` })
class Box {}

@Component({
  selector: 'app-page',
  imports: [Box],
  template: `<app-box style="color: green" /><app-box />`,
})
class Page {}

console.log(html(await render(Page)));
```

```text
<app-box style="color: green;"></app-box><app-box style="color: red;"></app-box>
```

Тот, кто использует компонент, переопределяет его значения по умолчанию.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [06 · Директивы и pipes](../../modules/06-directives-and-pipes/overview.ru.md)
- [Браузер: DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)

## Источники

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)

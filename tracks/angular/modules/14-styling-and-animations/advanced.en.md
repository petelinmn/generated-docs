---
title: "14 · Styling and animations: advanced"
lang: en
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

# 14 · Styling and animations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Encapsulation and precedence.

## How scoping works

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

Angular adds attributes to elements and appends them to selectors. The rule under `::ng-deep` got no attribute: it applies to the whole page.

## Encapsulation modes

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

| Mode | Behaviour |
|---|---|
| `Emulated` | the default: scoping by attributes; global styles apply |
| `ShadowDom` | a real Shadow DOM; event propagation and `slot` behaviour change |
| `ExperimentalIsolatedShadowDom` | Shadow DOM with only its own styles |
| `None` | component styles are global |

In this run the shadow root also received the global styles of a sibling component.

> ⚠️ Check: `ExperimentalIsolatedShadowDom` is described from the documentation; it was not run here.

## Binding precedence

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

`null` removes the value, even a static one, while `undefined` yields to it.

## A host binding against the template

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

Whoever uses the component overrides its defaults.

## Related materials

- [Expert theory](expert.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [Component styling](https://angular.dev/guide/components/styling)
- [Class and style bindings](https://angular.dev/guide/templates/binding)
- [Enter and leave animations](https://angular.dev/guide/animations)
- [prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion)

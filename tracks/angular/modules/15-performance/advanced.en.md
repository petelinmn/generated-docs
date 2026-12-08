---
title: "15 · Performance: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Defer triggers and cheap updates.

## Triggers

| Trigger | When |
|---|---|
| `on idle` (default) | the browser is idle |
| `on viewport` | the element is visible |
| `on interaction` | a click or a key press |
| `on hover` | hover or focus |
| `on immediate` | right after rendering |
| `on timer(500ms)` | after a delay |
| `when condition` | the condition becomes true |
| `prefetch on …` | load the code early without showing it |

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

@Component({ selector: 'app-chart', template: `chart` })
class Chart {}

@Component({
  selector: 'app-page',
  imports: [Chart],
  template: `
    @defer (when ready()) { <app-chart /> }
    @placeholder { <p>placeholder</p> }
  `,
})
class Page {
  readonly ready = signal(false);
}

const fixture = await render(Page);
const text = () => (fixture.nativeElement as HTMLElement).textContent!.trim();
const step = async (ready: boolean) => {
  fixture.componentInstance.ready.set(ready);
  await fixture.whenStable();
  await new Promise((resolve) => setTimeout(resolve, 20));
  console.log(ready, '->', text());
};

await step(false);
await step(true);
await step(false); // `when` is one-way
```

```text
false -> placeholder
true -> chart
false -> chart
```

Dependencies are split off only if they are standalone and not used outside `@defer` in the same file.

## track in lists

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

type User = { id: number; name: string };
const load = (): User[] => [{ id: 1, name: 'Ann' }, { id: 2, name: 'Bob' }]; // new objects every time

@Component({
  selector: 'app-lists',
  template: `
    <ul id="by-id">@for (u of users(); track u.id) { <li>{{ u.name }}</li> }</ul>
    <ul id="by-ref">@for (u of users(); track u) { <li>{{ u.name }}</li> }</ul>
  `,
})
class Lists {
  readonly users = signal(load());
}

const fixture = await render(Lists);
const el = fixture.nativeElement as HTMLElement;
const items = (id: string) => [...el.querySelectorAll(`#${id} li`)];
const before = { id: items('by-id'), ref: items('by-ref') };

fixture.componentInstance.users.set(load());
await fixture.whenStable();

const kept = (list: Element[], now: Element[]) => list.filter((li) => now.includes(li)).length;
console.log('track u.id keeps', kept(before.id, items('by-id')), 'of 2 nodes');
console.log('track u keeps', kept(before.ref, items('by-ref')), 'of 2 nodes');
```

```text
track u.id keeps 2 of 2 nodes
track u keeps 0 of 2 nodes
NG0956: The configured tracking expression (track by identity) caused re-creation of the entire collection of size 2. This is an expensive operation requiring destruction and subsequent creation of DOM nodes, directives, components etc. Please review the "track expression" and make sure that it uniquely identifies items in a collection. Find more at https://v22.angular.dev/errors/NG0956
```

Angular itself warned about the second list with code NG0956.

## Computations in a template

```ts
import { Component, computed, signal } from '@angular/core';
import { render } from './harness';

let byMethod = 0;
let byComputed = 0;

@Component({ selector: 'app-sum', template: `{{ slow() }} {{ fast() }} {{ other() }}` })
class Sum {
  readonly numbers = signal([1, 2, 3]);
  readonly other = signal(0);
  protected slow() {
    byMethod++;
    return this.numbers().reduce((a, b) => a + b);
  }
  protected readonly fast = computed(() => {
    byComputed++;
    return this.numbers().reduce((a, b) => a + b);
  });
}

const fixture = await render(Sum);
byMethod = byComputed = 0;
for (let i = 1; i <= 5; i++) {
  fixture.componentInstance.other.set(i); // unrelated to the sum
  await fixture.whenStable();
}
console.log('method:', byMethod, 'computed:', byComputed);
```

```text
method: 5 computed: 0
```

A method runs on every check of the view (twice in development mode for an `Eager` component), `computed` only when its dependencies change.

## Frequent events

```ts
import { afterEveryRender, afterNextRender, Component, DestroyRef, ElementRef, inject, signal, Type } from '@angular/core';
import { render } from './harness';

let renders = 0;

@Component({ selector: 'app-template', template: `<div (scroll)="y = $any($event.target).scrollTop"></div>` })
class ViaTemplate {
  y = 0;
  constructor() {
    afterEveryRender(() => renders++);
  }
}

@Component({ selector: 'app-manual', template: `<div></div>{{ scrolled() }}` })
class Manual {
  readonly scrolled = signal(false);
  constructor() {
    const host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
    const destroy = inject(DestroyRef);
    afterEveryRender(() => renders++);
    afterNextRender(() => {
      const box = host.querySelector('div')!;
      const onScroll = () => this.scrolled.set(box.scrollTop > 100);
      box.addEventListener('scroll', onScroll, { passive: true });
      destroy.onDestroy(() => box.removeEventListener('scroll', onScroll));
    });
  }
}

for (const type of [ViaTemplate, Manual] as Type<unknown>[]) {
  const fixture = await render(type);
  const box = (fixture.nativeElement as HTMLElement).querySelector('div')!;
  renders = 0;
  for (let i = 0; i < 5; i++) {
    box.dispatchEvent(new Event('scroll'));
    await new Promise((resolve) => setTimeout(resolve, 30));
  }
  console.log(type.name, 'renders:', renders);
  fixture.destroy();
}
```

```text
ViaTemplate renders: 5
Manual renders: 0
```

A template listener triggers a check on every event. A manual listener updates a signal, and a check is needed only when the value changes; in this run the threshold was never crossed.

## Related materials

- [Expert theory](expert.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)
- [JavaScript performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [Deferred loading](https://angular.dev/guide/templates/defer)
- [Image optimization](https://angular.dev/guide/image-optimization)
- [Chrome DevTools profiling](https://angular.dev/best-practices/profiling-with-chrome-devtools)
- [Preloading strategies](https://angular.dev/api/router/PreloadAllModules)
- [Build budgets](https://angular.dev/reference/configs/workspace-config)

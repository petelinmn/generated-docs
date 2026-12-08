---
title: "15 · Производительность: продвинутая теория"
lang: ru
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

# 15 · Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Триггеры

| Триггер | Когда |
|---|---|
| `on idle` (по умолчанию) | браузер свободен |
| `on viewport` | элемент виден |
| `on interaction` | клик или клавиша |
| `on hover` | наведение или фокус |
| `on immediate` | сразу после отрисовки |
| `on timer(500ms)` | через время |
| `when условие` | условие стало истинным |
| `prefetch on …` | заранее загрузить код, не показывая |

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

Зависимости выносятся, только если они standalone и не используются в этом файле вне `@defer`.

## track в списках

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

На второй список Angular сам предупредил кодом NG0956.

## Вычисления в шаблоне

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

Метод выполняется при каждой проверке представления (в `Eager`-компоненте в режиме разработки — дважды), `computed` — только при изменении зависимостей.

## Частые события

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

Слушатель в шаблоне вызывает проверку на каждое событие. Ручной слушатель обновляет сигнал, и проверка нужна, только когда значение меняется — в этом запуске порог не был пройден ни разу.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)
- [Производительность и память в JavaScript](../../../javascript/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [Deferred loading](https://angular.dev/guide/templates/defer)
- [Image optimization](https://angular.dev/guide/image-optimization)
- [Chrome DevTools profiling](https://angular.dev/best-practices/profiling-with-chrome-devtools)
- [Preloading strategies](https://angular.dev/api/router/PreloadAllModules)
- [Build budgets](https://angular.dev/reference/configs/workspace-config)

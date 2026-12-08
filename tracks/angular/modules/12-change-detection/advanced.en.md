---
title: "12 · Change detection: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Change detection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). What exactly is checked and when.

## Only the reader is refreshed

```ts
import { Component, signal } from '@angular/core';
import { render } from './harness';

const seen = new Set<string>(); // dev mode may evaluate a template more than once
const mark = (name: string) => (seen.add(name), '');
const counter = signal(0);

@Component({ selector: 'app-reader', template: `{{ mark('reader') }}{{ counter() }}` })
class Reader {
  protected readonly mark = mark;
  protected readonly counter = counter;
}

@Component({ selector: 'app-other', template: `{{ mark('other') }}` })
class Other {
  protected readonly mark = mark;
}

@Component({
  selector: 'app-root',
  imports: [Reader, Other],
  template: `{{ mark('root') }}<app-reader /><app-other />`,
})
class Root {
  protected readonly mark = mark;
}

const fixture = await render(Root);
console.log('first:', [...seen].join());
seen.clear();
counter.set(1);
await fixture.whenStable();
console.log('after set:', [...seen].join());
```

```text
first: root,reader,other
after set: reader
```

## OnPush and Eager

```ts
import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { render, html } from './harness';

const settings = { theme: 'light' };

@Component({ selector: 'app-push', template: `push={{ settings.theme }};` })
class Push {
  protected readonly settings = settings;
}

@Component({
  selector: 'app-eager',
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `eager={{ settings.theme }};`,
})
class Eager {
  protected readonly settings = settings;
}

@Component({
  selector: 'app-root',
  imports: [Push, Eager],
  template: `<app-push /><app-eager />{{ tick() }}`,
})
class Root {
  readonly tick = signal(0);
}

const fixture = await render(Root);
settings.theme = 'dark';
fixture.componentInstance.tick.set(1); // the parent is checked
await fixture.whenStable();
console.log((fixture.nativeElement as HTMLElement).textContent);
```

```text
push=light;eager=dark;1
```

`Eager` is checked together with its parent, `OnPush` only for a reason of its own.

## Changes are batched

```ts
import { Component, computed, signal } from '@angular/core';
import { render, html } from './harness';

let runs = 0;

@Component({ selector: 'app-name', template: `{{ full() }}` })
class Name {
  readonly first = signal('Ada');
  readonly last = signal('Byron');
  readonly full = computed(() => (runs++, `${this.first()} ${this.last()}`));
}

const fixture = await render(Name);
runs = 0;
fixture.componentInstance.first.set('Grace');
fixture.componentInstance.last.set('Hopper');
console.log('before check:', html(fixture), runs);
await fixture.whenStable();
console.log('after check:', html(fixture), runs);
```

```text
before check: Ada Byron 0
after check: Grace Hopper 1
```

## markForCheck

```ts
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-demo', template: `{{ status }}` })
class Demo {
  private readonly cdr = inject(ChangeDetectorRef);
  status = 'waiting';

  // For code that cannot use signals, e.g. a callback of an old library.
  finish(): void {
    this.status = 'done';
    this.cdr.markForCheck();
  }
}

const fixture = await render(Demo);
fixture.componentInstance.finish();
await fixture.whenStable();
console.log(html(fixture));
```

```text
done
```

## The DOM after rendering

```ts
import { afterNextRender, Component, ElementRef, inject, Injector, signal, viewChild } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-log',
  template: `<ul #list>@for (m of messages(); track $index) { <li>{{ m }}</li> }</ul>`,
})
class Log {
  private readonly injector = inject(Injector);
  private readonly list = viewChild.required<ElementRef<HTMLUListElement>>('list');
  readonly messages = signal<string[]>([]);

  add(message: string): void {
    this.messages.update((m) => [...m, message]);
    console.log('right away:', this.list().nativeElement.children.length);
    afterNextRender(
      () => console.log('after render:', this.list().nativeElement.children.length),
      { injector: this.injector },
    );
  }
}

const fixture = await render(Log);
fixture.componentInstance.add('hi');
await fixture.whenStable();
```

```text
right away: 0
after render: 1
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [10 · RxJS in Angular](../../modules/10-rxjs-in-angular/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)

## Sources

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)

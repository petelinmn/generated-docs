---
title: "12 · Обнаружение изменений: продвинутая теория"
lang: ru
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

# 12 · Обнаружение изменений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Обновляется только читающий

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

## OnPush и Eager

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

`Eager` проверяется вместе с родителем, `OnPush` — только по своей причине.

## Изменения объединяются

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

## DOM после отрисовки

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

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [04 · Взаимодействие компонентов](../../modules/04-component-interaction/overview.ru.md)
- [10 · RxJS в Angular](../../modules/10-rxjs-in-angular/overview.ru.md)
- [Производительность React](../../../react/modules/11-performance/overview.ru.md)

## Источники

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)

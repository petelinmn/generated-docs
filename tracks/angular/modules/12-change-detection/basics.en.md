---
title: "12 · Change detection: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Change detection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What makes a template update.

## Notification, not observation

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-demo', template: `{{ plain }} / {{ reactive() }}` })
class Demo {
  plain = 'old';
  readonly reactive = signal('old');
}

const fixture = await render(Demo);
const demo = fixture.componentInstance;

demo.plain = 'new'; // nothing tells Angular about it
await fixture.whenStable();
console.log(html(fixture));

demo.reactive.set('new'); // schedules a check of this view
await fixture.whenStable();
console.log(html(fixture));
```

```text
old / old
new / new
```

## Event listeners

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-demo',
  template: `<button (click)="now()">{{ a }}</button> <button (click)="later()">{{ b }}</button>`,
})
class Demo {
  a = 'a0';
  b = 'b0';
  now() {
    this.a = 'a1'; // the listener itself marks the view
  }
  later() {
    setTimeout(() => (this.b = 'b1'), 5); // changes after the check
  }
}

const fixture = await render(Demo);
const [first, second] = (fixture.nativeElement as HTMLElement).querySelectorAll('button');
const wait = () => new Promise((resolve) => setTimeout(resolve, 20));

first.click();
await wait();
console.log(html(fixture));
second.click();
await wait();
console.log(html(fixture), '| field:', fixture.componentInstance.b);
```

```text
<button>a1</button><button>b0</button>
<button>a1</button><button>b0</button> | field: b1
```

Field `b` changed, but the screen shows the old value.

## Inputs are compared by reference

```ts
import { Component, input, signal } from '@angular/core';
import { render, html } from './harness';

type User = { name: string };

@Component({ selector: 'app-card', template: `<p>{{ user().name }}</p>` })
class Card {
  readonly user = input.required<User>();
}

@Component({ selector: 'app-page', imports: [Card], template: `<app-card [user]="user()" />` })
class Page {
  readonly user = signal<User>({ name: 'Ann' });
}

const fixture = await render(Page);
const page = fixture.componentInstance;

page.user().name = 'Bob'; // same object, nothing is notified
await fixture.whenStable();
console.log(html(fixture));

page.user.update((u) => ({ ...u, name: 'Cid' })); // a new reference
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-card><p>Ann</p></app-card>
<app-card><p>Cid</p></app-card>
```

## AsyncPipe

```ts
import { AsyncPipe } from '@angular/common';
import { Component } from '@angular/core';
import { Subject } from 'rxjs';
import { render, html } from './harness';

@Component({ selector: 'app-feed', imports: [AsyncPipe], template: `[{{ news$ | async }}]` })
class Feed {
  readonly news$ = new Subject<string>();
}

const fixture = await render(Feed);
console.log(html(fixture));
fixture.componentInstance.news$.next('release'); // the pipe calls markForCheck
await fixture.whenStable();
console.log(html(fixture));
```

```text
[]
[release]
```

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [10 · RxJS in Angular](../../modules/10-rxjs-in-angular/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)

## Sources

- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [afterNextRender](https://angular.dev/api/core/afterNextRender)
- [PendingTasks](https://angular.dev/api/core/PendingTasks)

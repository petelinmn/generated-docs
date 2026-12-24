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
updated: 2026-12-24
---

# 12 · Change detection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 03](../03-signals/basics.en.md) signals told the template about changes and in [module 11](../11-state-management/basics.en.md) state lived in stores. Here it is covered how Angular decides that a template must be redrawn. By the end of the module the reader can:

- explain why a write to a plain field does not update the screen while a write to a signal does;
- find cases where a change happened outside tracking (a timer, an object mutation);
- choose a source of changes: a signal, an input, `async`.

## The model: a doorbell instead of an observer

**Change detection** is the process in which Angular compares the template with the state and updates the page. Angular does not watch every field: it waits for a **notification**. The sources of notifications: reading and writing a signal the template has read; a new value of an input (compared by reference); an event the template itself listens to (`(click)`); the `async` pipe. If a change happened outside these sources (a class field from a timer, an object mutation) nobody rang and the screen is stale.

```mermaid
flowchart LR
  A["signal.set"] -->|"notify"| C["view marked dirty"]
  B["input: new reference"] -->|"notify"| C
  E["(click) in template"] -->|"notify"| C
  P["async pipe: markForCheck"] -->|"notify"| C
  X["plain field, setTimeout"] -. "silence" .-> C
  C --> R["re-evaluate this template only"]
```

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

## A scenario: an order board and re-rendering

The order board has three parts: the status and the total are components with signals while `Board` keeps a plain field `note`. The `mark` function is called from the templates and records which templates were evaluated again after each change.

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

const evaluated: string[] = [];
const mark = (name: string) => { evaluated.push(name); return name; };
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

@Component({ selector: 'app-status', template: `<i>{{ mark('status') }}: {{ status() }}</i>` })
class Status {
  readonly status = signal('new');
  protected readonly mark = mark;
}

@Component({ selector: 'app-total', template: `<b>{{ mark('total') }}: {{ total() }}</b>` })
class Total {
  readonly total = signal(100);
  protected readonly mark = mark;
}

@Component({
  selector: 'app-board',
  imports: [Status, Total],
  template: `<app-status /><app-total /> <u>{{ mark('board') }}: {{ note }}</u>`,
})
class Board {
  note = 'draft';                         // a plain field, not a signal
  protected readonly mark = mark;
}

const fixture = await render(Board);
const [status, total] = [fixture.debugElement.children[0].componentInstance as Status, fixture.debugElement.children[1].componentInstance as Total];
const step = async (label: string, change: () => void) => {
  evaluated.length = 0;
  change();
  await fixture.whenStable();
  await sleep(10);
  console.log(`${label}: re-evaluated [${evaluated.join(', ')}]`);
};

console.log('first render: evaluated [' + evaluated.join(', ') + ']');
await step('1. status.set("paid")', () => status.status.set('paid'));
await step('2. total.set(120)     ', () => total.total.set(120));
await step('3. board.note = "x"   ', () => { fixture.componentInstance.note = 'x'; });
await step('4. same value again   ', () => status.status.set('paid'));
console.log(html(fixture));

```

```text
first render: evaluated [board, status, total]
1. status.set("paid"): re-evaluated [status]
2. total.set(120)     : re-evaluated [total]
3. board.note = "x"   : re-evaluated []
4. same value again   : re-evaluated []
<app-status><i>status: paid</i></app-status><app-total><b>total: 120</b></app-total><u>board: draft</u>
```

### Walkthrough

- On the first render all three templates are evaluated.
- Step 1: a change of the status signal marks only the `Status` component; the others are not touched.
- Step 2: the same for `Total`.
- Step 3: a write to a plain field does not notify Angular: the `Board` template was not evaluated and the screen still shows `draft` although the field is already `x`.
- Step 4: writing the same value to a signal causes no update: there is no change.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a value that changes and is displayed | `signal` | a plain field: the screen will not update |
| data from the parent | an input, a new object reference | mutating an object in place |
| data from a stream | `async` or `toSignal` ([module 10](../10-rxjs-in-angular/basics.en.md)) | a field written by `subscribe` |
| a change from a timer or a third-party library | writing to a signal | writing to a field |
| a suspicion of extra redraws | profiling (see [performance](../15-performance/basics.en.md)) | blind optimisation |

Comparison with analogues: In [React](../../../react/modules/11-performance/basics.en.md) a redraw is started by `setState` itself and the whole branch runs again; Angular redraws only the templates that read the changed signals. The old way worked through `zone.js`, which intercepted all timers and events and ran a check of the whole tree; in new projects Angular works without it (zoneless) and the update depends only on signals and the listed notifications.

## Try it yourself

1. What does the screen show after step 3 of the scenario if `fixture.detectChanges()` is called right after it?
2. Why did the mutation `user().name = 'Bob'` not update the card in the section “Inputs are compared by reference”?
3. What changes if `note` in `Board` is made a signal?

<details>
<summary>Answers</summary>

1. Still `board: draft`: the `Board` template is not marked as needing a check and a forced call does not re-evaluate it (checked by running). The field must be replaced with a signal.
2. The object reference did not change so the input received no notification. Updating through `update((u) => ({ ...u, name }))` creates a new object and the input signal is notified.
3. Step 3 will list `board` among the re-evaluated templates and the screen will show `x`.

</details>

## Summary

- Angular does not watch fields: notifications update the screen.
- Sources of notifications: signals, inputs with a new reference, template events and `async`.
- A write to a plain field, including from a timer, does not update the screen.
- Objects are replaced with new ones and not mutated in place.
- Only the templates that read the changed signal are affected.

**Next:** the application updates correctly but how to check that it works? Testing components and dependencies is in [module 13](../13-testing/basics.en.md).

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

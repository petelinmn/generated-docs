---
title: "06 · Directives and pipes: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Directives and pipes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Purity, precedence and structural directives.

## A pure pipe

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'total' })
class TotalPipe implements PipeTransform {
  transform(values: number[]): number {
    console.log('transform');
    return values.reduce((a, b) => a + b, 0);
  }
}

@Component({
  selector: 'app-root',
  imports: [TotalPipe],
  template: `{{ values | total }} / {{ tick() }}`,
})
class App {
  readonly values = [1, 2];
  readonly tick = signal(0);
}

const fixture = await render(App);
const step = async (label: string) => {
  fixture.componentInstance.tick.update((t) => t + 1);
  await fixture.whenStable();
  console.log(label, html(fixture));
};

fixture.componentInstance.values.push(3); // same array: the pipe is not called
await step('after push:');
```

```text
transform
after push: 3 / 1
```

The array changed but the reference did not, so the pipe was not called and the old sum stays.

## An impure pipe

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'totalImpure', pure: false })
class TotalImpurePipe implements PipeTransform {
  transform(values: number[]): number {
    console.log('transform');
    return values.reduce((a, b) => a + b, 0);
  }
}

@Component({
  selector: 'app-root',
  imports: [TotalImpurePipe],
  template: `{{ values | totalImpure }} / {{ tick() }}`,
})
class App {
  readonly values = [1, 2];
  readonly tick = signal(0);
}

const fixture = await render(App);
fixture.componentInstance.values.push(3);
fixture.componentInstance.tick.set(1);
await fixture.whenStable();
console.log(html(fixture));
```

```text
transform
transform
6 / 1
```

An impure pipe runs on every check. Prefer replacing the array or computing in `computed`.

## Pipe precedence

```ts
import { UpperCasePipe } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  imports: [UpperCasePipe],
  template: `
    <p>{{ 'ab' + 'cd' | uppercase }}</p>
    <p>{{ admin ? 'admin' : 'guest' | uppercase }}</p>
    <p>{{ (admin ? 'admin' : 'guest') | uppercase }}</p>
  `,
})
class App {
  protected readonly admin: boolean = true;
}

console.log(html(await render(App)));
```

```text
<p>ABCD</p><p>admin</p><p>ADMIN</p>
```

A pipe binds weaker than addition but stronger than the ternary operator.

## async

```ts
import { AsyncPipe } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';
import { BehaviorSubject } from 'rxjs';

const count$ = new BehaviorSubject(1);

@Component({
  selector: 'app-root',
  imports: [AsyncPipe],
  template: `{{ count$ | async }}`,
})
class App {
  protected readonly count$ = count$;
}

const fixture = await render(App);
console.log(html(fixture), count$.observed);
count$.next(2);
await fixture.whenStable();
console.log(html(fixture));
fixture.destroy();
console.log('subscribed after destroy:', count$.observed);
```

```text
1 true
2
subscribed after destroy: false
```

`async` subscribes and unsubscribes by itself.

## A structural directive

```ts
import { Component, Directive, effect, inject, input, Service, signal, TemplateRef, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

type Role = 'admin' | 'guest';

@Service()
class Session {
  readonly role = signal<Role>('guest');
}

@Directive({ selector: '[appHasRole]' })
class HasRole {
  readonly appHasRole = input.required<Role>();
  private readonly template = inject(TemplateRef);
  private readonly container = inject(ViewContainerRef);

  constructor() {
    const current = inject(Session).role;
    effect(() => {
      this.container.clear();
      if (current() === this.appHasRole()) {
        this.container.createEmbeddedView(this.template);
      }
    });
  }
}

@Component({
  selector: 'app-root',
  imports: [HasRole],
  template: `<p *appHasRole="'admin'">Delete everything</p><p>Visible to all</p>`,
})
class App {
  readonly session = inject(Session);
}

const fixture = await render(App);
console.log(html(fixture));
fixture.componentInstance.session.role.set('admin');
await fixture.whenStable();
console.log(html(fixture));
```

```text
<p>Visible to all</p>
<p>Delete everything</p><p>Visible to all</p>
```

This only shapes the UI: data protection must be on the server.

## A template from the parent

```ts
import { NgTemplateOutlet } from '@angular/common';
import { Component, contentChild, input, TemplateRef } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-list',
  imports: [NgTemplateOutlet],
  template: `
    @for (item of items(); track item) {
      <ng-container *ngTemplateOutlet="row(); context: { $implicit: item }" />
    }
  `,
})
class List {
  readonly items = input.required<string[]>();
  protected readonly row = contentChild.required(TemplateRef);
}

@Component({
  selector: 'app-root',
  imports: [List],
  template: `
    <app-list [items]="['tea', 'jam']">
      <ng-template let-item><li>{{ item }}</li></ng-template>
    </app-list>
  `,
})
class App {}

console.log(html(await render(App)));
```

```text
<app-list><li>tea</li><li>jam</li></app-list>
```

## Related materials

- [Expert theory](expert.en.md)
- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [Strings, numbers and dates in JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [Directives](https://angular.dev/guide/directives)
- [Attribute directives](https://angular.dev/guide/directives/attribute-directives)
- [Structural directives](https://angular.dev/guide/directives/structural-directives)
- [Directive composition](https://angular.dev/guide/directives/directive-composition-api)
- [Pipes](https://angular.dev/guide/templates/pipes)
- [Host elements](https://angular.dev/guide/components/host-elements)

---
title: "17 · Dynamic components and advanced DI: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Dynamic components and advanced DI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Outside the tree, custom injectors and extensibility.

## A component outside the tree

```ts
import {
  ApplicationRef, Component, createComponent, EnvironmentInjector, inject, input, inputBinding, Service,
} from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-overlay', template: `overlay: {{ title() }}` })
class Overlay {
  readonly title = input('');
}

@Service()
class Overlays {
  private readonly app = inject(ApplicationRef);
  private readonly injector = inject(EnvironmentInjector);

  open(title: string): () => void {
    const host = document.body.appendChild(document.createElement('div'));
    const ref = createComponent(Overlay, {
      environmentInjector: this.injector,
      hostElement: host,
      bindings: [inputBinding('title', () => title)],
    });
    this.app.attachView(ref.hostView); // without this it is never checked
    return () => {
      ref.destroy();
      host.remove();
    };
  }
}

const close = TestBed.inject(Overlays).open('help');
await TestBed.inject(ApplicationRef).whenStable();
console.log(document.body.textContent);
close();
console.log(JSON.stringify(document.body.textContent));
```

```text
overlay: help
""
```

## Directives on a created component

```ts
import { Component, Directive, ElementRef, inject, input, inputBinding, viewChild, ViewContainerRef } from '@angular/core';
import { render, html } from './harness';

@Directive({ selector: '[appHighlight]', host: { '[style.color]': 'color()' } })
class Highlight {
  readonly color = input('black');
}

@Component({ selector: 'app-note', template: `note` })
class Note {}

@Component({ selector: 'app-area', template: `<ng-container #slot />` })
class Area {
  private readonly slot = viewChild.required('slot', { read: ViewContainerRef });
  show(): void {
    this.slot().createComponent(Note, {
      directives: [{ type: Highlight, bindings: [inputBinding('color', () => 'teal')] }],
    });
  }
}

const fixture = await render(Area);
fixture.componentInstance.show();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-note style="color: teal;">note</app-note>
```

## A custom injector per instance

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, inject, InjectionToken, Injector } from '@angular/core';
import { render, html } from './harness';

const ROW = new InjectionToken<{ id: number }>('row');

@Component({ selector: 'app-cell', template: `row {{ row.id }};` })
class Cell {
  protected readonly row = inject(ROW);
}

@Component({
  selector: 'app-table',
  imports: [NgComponentOutlet],
  template: `@for (injector of injectors; track injector) {
    <ng-container *ngComponentOutlet="cell; injector: injector" />
  }`,
})
class Table {
  protected readonly cell = Cell;
  private readonly parent = inject(Injector);
  protected readonly injectors = [1, 2].map((id) =>
    Injector.create({ providers: [{ provide: ROW, useValue: { id } }], parent: this.parent }),
  );
}

console.log(html(await render(Table)));
```

```text
<app-cell>row 1;</app-cell><app-cell>row 2;</app-cell>
```

## A registry via a multi provider

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, inject, InjectionToken, Provider, Type } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

interface Widget {
  order: number;
  component: Type<unknown>;
}
const WIDGETS = new InjectionToken<Widget[]>('widgets');

const provideWidget = (order: number, component: Type<unknown>): Provider => ({
  provide: WIDGETS,
  useValue: { order, component },
  multi: true,
});

@Component({ selector: 'app-sales', template: `sales;` })
class Sales {}
@Component({ selector: 'app-news', template: `news;` })
class News {}

@Component({
  selector: 'app-dashboard',
  imports: [NgComponentOutlet],
  template: `@for (w of widgets; track w) { <ng-container *ngComponentOutlet="w.component" /> }`,
})
class Dashboard {
  // The dashboard knows the contract, not the widgets.
  protected readonly widgets = inject(WIDGETS).toSorted((a, b) => a.order - b.order);
}

TestBed.configureTestingModule({ providers: [provideWidget(2, News), provideWidget(1, Sales)] });
const fixture = TestBed.createComponent(Dashboard);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-sales>sales;</app-sales><app-news>news;</app-news>
```

## Related materials

- [Expert theory](expert.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Composition in React](../../../react/modules/02-props-and-composition/overview.en.md)
- [Dependency injection in design](../../../software-design/modules/07-dependency-injection/overview.en.md)

## Sources

- [Programmatic rendering](https://angular.dev/guide/components/programmatic-rendering)
- [ng-template](https://angular.dev/guide/templates/ng-template)
- [Hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [createComponent](https://angular.dev/api/core/createComponent)

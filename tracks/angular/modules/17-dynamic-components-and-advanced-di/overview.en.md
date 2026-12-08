---
title: "17 · Dynamic components and advanced DI"
lang: en
track: angular
kind: module
doc: overview
slug: 17-dynamic-components-and-advanced-di
part: 3
levels: [1, 2, 3, 4]
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 17 · Dynamic components and advanced DI

🌐 [Русский](overview.ru.md) · **English**

> The component to show is not always known in advance: dashboard widgets, popups, plugins. Angular can create components from code, and dependency injection hands them everything they need.

## In short

Continues [dependency injection](../05-dependency-injection/overview.en.md). The examples ran on Angular 22.3.2.

## Key ideas

- Try `@if` and `@switch` first; go dynamic when the set is unknown.
- `NgComponentOutlet` is declarative.
- `createComponent` works from code, with bindings.
- A template can be passed as a value.
- The injector decides what the created component receives.

## Minimal example

```ts
import { NgComponentOutlet } from '@angular/common';
import { Component, input, signal, Type } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-text', template: `<p>{{ value() }}</p>` })
class TextWidget {
  readonly value = input.required<string>();
}

@Component({ selector: 'app-bold', template: `<b>{{ value() }}</b>` })
class BoldWidget {
  readonly value = input.required<string>();
}

@Component({
  selector: 'app-host',
  imports: [NgComponentOutlet],
  template: `<ng-container *ngComponentOutlet="widget(); inputs: { value: 'hello' }" />`,
})
class Host {
  readonly widget = signal<Type<unknown>>(TextWidget);
}

const fixture = await render(Host);
console.log(html(fixture));
fixture.componentInstance.widget.set(BoldWidget);
await fixture.whenStable();
console.log(html(fixture));
```

```text
<app-text><p>hello</p></app-text>
<app-bold><b>hello</b></app-bold>
```

## When to use and when not

| Task | Tool |
|---|---|
| a few known variants | `@switch` |
| the component class comes from data | `NgComponentOutlet` |
| create on an action and control the lifetime | `ViewContainerRef.createComponent` |
| render outside the component tree | `createComponent` plus `attachView` |
| the caller supplies the markup | `ng-template` and `NgTemplateOutlet` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a component chosen at run time |
| [2. Advanced theory](advanced.en.md) | creation from code, injectors, extensibility |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 17-dynamic-components-and-advanced-di level 5` |
| 6. Tests | not created yet — `/learn angular 17-dynamic-components-and-advanced-di level 6` |

## Related materials

- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [06 · Directives and pipes](../../modules/06-directives-and-pipes/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Composition in React](../../../react/modules/02-props-and-composition/overview.en.md)
- [Dependency injection in design](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Angular architecture](../19-architecture/overview.en.md)

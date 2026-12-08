---
title: "01 · Basics and the CLI"
lang: en
track: angular
kind: module
doc: overview
slug: 01-basics-and-cli
part: 1
levels: [1, 2, 3, 4]
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Basics and the CLI

🌐 [Русский](overview.ru.md) · **English**

> An Angular application is a tree of components. A component is a class with the `@Component` decorator: the template says what to show and the class holds state and handlers. The Angular CLI creates and builds the project.

## In short

The project files, generator output, build and tests come from a real Angular CLI 22.3.0; component examples ran in jsdom.

## Key ideas

- The application starts with `bootstrapApplication` and a root component.
- Components are standalone: template dependencies are listed in `imports`.
- Signals are a convenient home for template state.
- The compiler checks templates.
- The CLI creates, serves, tests and builds the project.

## Minimal example

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-hello',
  template: `
    <h1>Hello, {{ name() }}!</h1>
    <button (click)="rename()">Rename</button>
  `,
})
class Hello {
  protected readonly name = signal('Angular');

  protected rename(): void {
    this.name.set('world');
  }
}

const fixture = await render(Hello);
console.log(html(fixture));

(fixture.nativeElement as HTMLElement).querySelector('button')!.click();
await fixture.whenStable();
console.log(html(fixture));
```

```text
<h1>Hello, Angular!</h1><button>Rename</button>
<h1>Hello, world!</h1><button>Rename</button>
```

## When to use and when not

| Task | Angular |
|---|---|
| A large long-lived application, many developers | a good fit |
| Routing, forms, HTTP and tests out of the box | a good fit |
| One small widget on someone else's page | more than needed |
| A static content site | a site generator is better |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | project, component, commands |
| [2. Advanced theory](advanced.en.md) | build, configurations, bootstrapping |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 01-basics-and-cli level 5` |
| 6. Tests | not created yet — `/learn angular 01-basics-and-cli level 6` |

## Related materials

- [The TypeScript track](../../../typescript/modules/07-classes/overview.en.md)
- [The React track](../../../react/modules/01-components-and-jsx/overview.en.md)
- [Angular templates](../02-templates/overview.en.md)
- [Angular internals and migration](../20-internals-and-migration/overview.en.md)

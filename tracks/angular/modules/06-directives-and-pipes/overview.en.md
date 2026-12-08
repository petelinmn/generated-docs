---
title: "06 · Directives and pipes"
lang: en
track: angular
kind: module
doc: overview
slug: 06-directives-and-pipes
part: 1
levels: [1, 2, 3, 4]
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Directives and pipes

🌐 [Русский](overview.ru.md) · **English**

> A directive adds behaviour to an existing element and a pipe transforms a value right in the template. Both move repetition out of components.

## In short

Built-in and custom directives and pipes ran on Angular 22.3.2 with the default `en-US` locale.

## Key ideas

- An attribute directive changes its host through `host`.
- A pipe is a transformation function for templates.
- Pipes are pure by default: they react to a new reference.
- `*x` is shorthand for `ng-template` with a structural directive.
- `hostDirectives` compose behaviour without inheritance.

## Minimal example

```ts
import { Component, Pipe, PipeTransform, signal } from '@angular/core';
import { render, html } from './harness';

@Pipe({ name: 'truncate' })
class TruncatePipe implements PipeTransform {
  transform(value: string, max = 10): string {
    return value.length > max ? `${value.slice(0, max)}…` : value;
  }
}

@Component({
  selector: 'app-root',
  imports: [TruncatePipe],
  template: `<p>{{ title() | truncate }}</p><p>{{ title() | truncate: 3 }}</p>`,
})
class App {
  protected readonly title = signal('Dependency injection');
}

console.log(html(await render(App)));
```

```text
<p>Dependency…</p><p>Dep…</p>
```

## When to use and when not

| Task | Tool |
|---|---|
| Repeated element behaviour | an attribute directive |
| Formatting dates, money, text | a pipe |
| A custom display condition | a structural directive |
| The parent supplies the row template | `ng-template` and `ngTemplateOutlet` |
| Behaviour built into your component | `hostDirectives` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | attribute directives, built-in pipes |
| [2. Advanced theory](advanced.en.md) | structural directives, hostDirectives, pipe purity |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 06-directives-and-pipes level 5` |
| 6. Tests | not created yet — `/learn angular 06-directives-and-pipes level 6` |

## Related materials

- [04 · Component interaction](../../modules/04-component-interaction/overview.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [Strings, numbers and dates in JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md)
- [Angular styling and animations](../14-styling-and-animations/overview.en.md)
- [Angular dynamic components and DI](../17-dynamic-components-and-advanced-di/overview.en.md)

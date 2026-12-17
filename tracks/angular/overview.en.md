---
title: "Angular"
lang: en
track: angular
kind: track
doc: overview
slug: angular
tags: [angular, typescript, components, signals, spa]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
default_level: 4
status: draft
updated: 2026-12-07
---

# Angular

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Angular is a TypeScript framework for web applications. Out of the box it has components and templates, signal-based reactivity, dependency injection, routing, forms, an HTTP client, server rendering and build and test tooling. It is strong in large long-lived applications where common rules matter; for a small widget it is more than needed.

**Prerequisites:** [TypeScript](../typescript/overview.en.md), HTML and CSS. For the stream-related modules, [RxJS](../rxjs/overview.en.md). Compare the approach with [React](../react/overview.en.md).

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Node.js | `^22.22.3 \|\| ^24.15.0 \|\| ^26.0.0` |
| TypeScript | 6.0 |
| New project | `npx @angular/cli@22 new my-app`, then `npm start` |
| Tests | Vitest through `ng test` |
| Module code | levels 1–4 without `code/`: examples inside the documents |

> The materials cover Angular 22: components are standalone, changes are tracked without Zone.js (zoneless) and the default strategy is OnPush. Older projects may behave differently.

### How the examples were checked

Each example is a self-contained module: compiled by `ngc` with `strictTemplates` and run in Node.js with a DOM from `jsdom`, and the output shown is real. This is not a browser: layout, styles and animations are not checked this way. The examples use a small helper file, `harness.ts`:

```ts
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

export async function render<T>(component: Type<T>): Promise<ComponentFixture<T>> {
  const fixture = TestBed.createComponent(component);
  await fixture.whenStable(); // waits for change detection and pending work
  return fixture;
}

// The rendered DOM without Angular's comments and style-scoping attributes.
export function html(fixture: ComponentFixture<unknown>): string {
  return (fixture.nativeElement as HTMLElement).innerHTML
    .replace(/<!--[\s\S]*?-->/g, '')
    .replace(/ _ng(content|host)-[\w-]+(="")?/g, '');
}
```

To repeat an example in an Angular CLI project, put `harness.ts` next to it and move the code into a `*.spec.ts` file.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Basics and the CLI](modules/01-basics-and-cli/overview.en.md) — project layout, standalone components, bootstrapping
- [02 · Templates](modules/02-templates/overview.en.md) — bindings, events, `@if`, `@for`, `@switch`, template variables
- [03 · Signals](modules/03-signals/overview.en.md) — `signal`, `computed`, `effect`, `linkedSignal`
- [04 · Component interaction](modules/04-component-interaction/overview.en.md) — `input`, `output`, `model`, content projection, queries, lifecycle
- [05 · Dependency injection](modules/05-dependency-injection/overview.en.md) — services, `inject`, providers, tokens, the injector hierarchy
- [06 · Directives and pipes](modules/06-directives-and-pipes/overview.en.md) — attribute and structural directives, `host`, built-in and custom pipes
- [07 · Routing](modules/07-routing/overview.en.md) — routes, parameters, guards, resolvers, lazy loading

### Part 2. Advanced topics

- [08 · HTTP](modules/08-http/overview.en.md) — `HttpClient`, interceptors, `httpResource`, testing requests
- [09 · Forms](modules/09-forms/overview.en.md) — reactive and template-driven forms, Signal Forms, validation
- [10 · RxJS in Angular](modules/10-rxjs-in-angular/overview.en.md) — `async`, `toSignal`, `toObservable`, `takeUntilDestroyed`, `resource`
- [11 · State management](modules/11-state-management/overview.en.md) — services with signals, NgRx SignalStore, where state lives
- [12 · Change detection](modules/12-change-detection/overview.en.md) — zoneless, OnPush by default, when a template updates
- [13 · Testing](modules/13-testing/overview.en.md) — `TestBed`, Vitest, replacing dependencies, component harnesses
- [14 · Styling and animations](modules/14-styling-and-animations/overview.en.md) — style encapsulation, `host`, class bindings, `animate.enter` and `animate.leave`

### Part 3. Expert topics

- [15 · Performance](modules/15-performance/overview.en.md) — `@defer`, lazy routes, `track`, bundle size, profiling
- [16 · SSR and hydration](modules/16-ssr-and-hydration/overview.en.md) — server rendering, hydration, route render modes
- [17 · Dynamic components and advanced DI](modules/17-dynamic-components-and-advanced-di/overview.en.md) — `createComponent`, `ng-template`, multi providers, `inject` options
- [18 · Security](modules/18-security/overview.en.md) — XSS and sanitization, trusted values, CSRF, CSP
- [19 · Architecture](modules/19-architecture/overview.en.md) — feature structure, libraries, boundaries, large applications
- [20 · Internals and migration](modules/20-internals-and-migration/overview.en.md) — the compiler, Ivy instructions, `ng update`, moving to new APIs

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [RxJS](../rxjs/overview.en.md) — the streams behind `HttpClient`, forms and the router
- [TypeScript](../typescript/overview.en.md) — the framework's language
- [React](../react/overview.en.md) — another approach to the same problems
- [JavaScript](../javascript/overview.en.md) — what it all compiles to
- [C#](../csharp/overview.en.md) — a common back end for Angular applications
- [Blazor](../blazor/overview.en.md) — a component framework for .NET

## Sources

- [Angular documentation](https://angular.dev/overview)
- [Versions and compatibility](https://angular.dev/reference/versions)
- [Roadmap](https://angular.dev/roadmap)
- [CHANGELOG](https://github.com/angular/angular/blob/main/CHANGELOG.md)

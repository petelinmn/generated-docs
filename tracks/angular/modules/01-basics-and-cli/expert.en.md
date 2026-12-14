---
title: "01 · Basics and the CLI: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Basics and the CLI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Configurations, lifecycle and reference.

## Build configurations

In `angular.json` the `build` target has `production` (default) and `development` configurations; `serve` uses `development` by default. A new project's budgets: a warning when the initial bundle exceeds 500 kB and an error above 1 MB; 4 and 8 kB for the styles of one component.

| Part of `angular.json` | Value in a new project |
|---|---|
| `build.builder` | `@angular/build:application` |
| `serve.builder` | `@angular/build:dev-server` |
| `test.builder` | `@angular/build:unit-test` |
| `production.outputHashing` | `all` |
| `development.optimization` | `false` |

## Creation and destruction

```ts
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { render } from './harness';

@Component({
  selector: 'app-clock',
  template: `{{ label() }}`,
})
class Clock {
  protected readonly label = signal('ready');

  constructor() {
    console.log('constructor');
    inject(DestroyRef).onDestroy(() => console.log('destroyed'));
  }

  ngOnInit(): void {
    console.log('init');
  }
}

const fixture = await render(Clock);
console.log('rendered');
fixture.destroy();
```

```text
constructor
init
rendered
destroyed
```

## ng new options

| Option | Default | Meaning |
|---|---|---|
| `--standalone` | `true` | no `NgModule` |
| `--strict` | `true` | strict checks and budgets |
| `--test-runner` | `vitest` | or `karma` |
| `--file-name-style-guide` | `2025` | `app.ts` instead of `app.component.ts` |
| `--prefix` | `app` | selector prefix |
| `--style` | — | `css`, `scss`, `sass`, `less`, `tailwind` |
| `--ssr` | — | server rendering |
| `--skip-tests` | `false` | do not create `.spec.ts` |
| `--minimal` | `false` | no testing setup |

A dash means the reference page states no default.

## Older projects

Before version 19 `standalone` defaulted to `false` and components were declared in an `NgModule`. Such projects contain `app.component.ts`, classes with a `Component` suffix, `AppModule` and `platformBrowserDynamic().bootstrapModule(AppModule)`. All of that keeps working; new code uses standalone components. `ng update` and the built-in migrations help with the move; see module 20 in the [roadmap](../../overview.en.md).

> ⚠️ Check: The behaviour of `NgModule` projects on version 22 was not run here.

## Pitfalls

- A tag without its component imported is a compile error, not a silently empty element.
- A plain class field changed from a timer will not update the template: use signals.
- `ng serve` is a development server, not for production.
- The `@angular/*` packages must share a major version.
- Every Angular version supports its own range of Node.js and TypeScript.
- Touching `document` directly breaks server rendering.

> ⚠️ Check: These points are covered in later modules; they were not run separately here.

## Interview questions

<details><summary>1. What is the default `ng serve` port?</summary>

4200\.

→ [basics](basics.en.md#creating-a-project)

</details>

<details><summary>2. Where is the entry point?</summary>

`src/main.ts`.

→ [basics](basics.en.md#project-layout)

</details>

<details><summary>3. What does `selector` define?</summary>

The component's tag name.

→ [basics](basics.en.md#a-first-component)

</details>

<details><summary>4. What is needed to use a component in a template?</summary>

Add it to `imports`.

→ [basics](basics.en.md#a-component-inside-a-component)

</details>

<details><summary>5. When is a template typo found?</summary>

At compile time.

→ [basics](basics.en.md#the-compiler-checks-templates)

</details>

<details><summary>6. What does `bootstrapApplication` take?</summary>

The root component and a config.

→ [advanced](advanced.en.md#bootstrapping)

</details>

<details><summary>7. How to preview a generator?</summary>

`--dry-run`.

→ [advanced](advanced.en.md#generators)

</details>

<details><summary>8. What runs the tests?</summary>

Vitest through `ng test`.

→ [advanced](advanced.en.md#tests-and-build)

</details>

<details><summary>9. Which configuration does `ng build` use?</summary>

`production`.

→ [expert](expert.en.md#build-configurations)

</details>

<details><summary>10. Since which version is standalone the default?</summary>

19\.

→ [expert](expert.en.md#ng-new-options)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [The TypeScript track](../../../typescript/modules/07-classes/overview.en.md)
- [The React track](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Installation](https://angular.dev/installation)
- [ng new](https://angular.dev/cli/new)
- [File structure](https://angular.dev/reference/configs/file-structure)
- [Components](https://angular.dev/guide/components)
- [Selectors](https://angular.dev/guide/components/selectors)
- [Style guide](https://angular.dev/style-guide)

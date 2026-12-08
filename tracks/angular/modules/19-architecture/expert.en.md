---
title: "19 · Application architecture: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 19 · Application architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Dependency rules, libraries and trade-offs.

## Checking the dependency direction

```ts
// Features may use shared code, but not each other.
const files: Record<string, string> = {
  'features/cart/cart.ts': `import { money } from '../../shared/money';`,
  'features/orders/orders.ts': `import { Cart } from '../cart/cart';`,
  'shared/money.ts': ``,
};

const area = (path: string) => /^features\/[^/]+|^shared/.exec(path)![0];
const target = (from: string, spec: string) => new URL(spec, `file:///${from}`).pathname.slice(1);

for (const [file, source] of Object.entries(files)) {
  for (const [, spec] of source.matchAll(/from '(\.[^']+)'/g)) {
    const to = area(target(file, spec));
    if (to !== area(file) && to !== 'shared') console.log(`${file} must not import ${to}`);
  }
}
```

```text
features/orders/orders.ts must not import features/cart
```

This is a teaching version: in a project linter rules or a monorepo tool do the same and run in CI.

## Libraries

```bash
ng generate library ui-kit
ng build ui-kit
```

| What | Rule |
|---|---|
| public API | what `public-api.ts` exports |
| `@angular/*` dependencies | `peerDependencies`, to avoid a second copy of Angular |
| use from an application | by package name, from the built `dist`, not sources |
| publishing | `npm publish` from `dist/ui-kit` |

A library pays off when several applications need the code.

> ⚠️ Check: Creating, building and publishing a library come from the documentation; they were not run here.

## Trade-offs

| Decision | Gain | Price |
|---|---|---|
| a data abstraction | replacement and tests | an extra class per source |
| a facade over a store | simpler components | a layer repeating methods |
| a `shared` folder | less repetition | easily becomes a dumping ground |
| a global store | everything in one place | everything coupled to everything |
| early libraries | hard boundaries | builds and versions before they are needed |
| micro-frontends | independent team releases | loading and shared dependency complexity |

> ⚠️ Check: The trade-off table is design considerations, not testable behaviour.

## Pitfalls

- A component hundreds of lines long with HTTP, calculations and markup.
- Circular imports between sections.
- Re-exporting everything through `index.ts` drags extra code into the bundle.
- A root service needed by one section is not released when you leave it.
- Component inheritance instead of composition and directives.
- An abstraction with one implementation "for the future".
- Business rules in a template.

> ⚠️ Check: These are typical design problems; there are no separate runs for them.

## Interview questions

<details><summary>1. How to group files?</summary>

By feature.

→ [basics](basics.en.md#feature-folders)

</details>

<details><summary>2. What does a presentational component do?</summary>

Shows inputs and reports events.

→ [basics](basics.en.md#presentation-and-wiring)

</details>

<details><summary>3. Which modifier for a template-only member?</summary>

`protected`.

→ [basics](basics.en.md#rules-for-classes)

</details>

<details><summary>4. Why is an abstract class handier than an interface?</summary>

It exists at run time and serves as a token.

→ [advanced](advanced.en.md#depending-on-an-abstraction)

</details>

<details><summary>5. What does `makeEnvironmentProviders` give?</summary>

It forbids use in a component.

→ [advanced](advanced.en.md#a-provide-function)

</details>

<details><summary>6. How to catch unhandled errors?</summary>

With your own `ErrorHandler`.

→ [advanced](advanced.en.md#central-error-handling)

</details>

<details><summary>7. Where to check import rules?</summary>

In CI.

→ [expert](expert.en.md#checking-the-dependency-direction)

</details>

<details><summary>8. Where does `@angular/core` go in a library?</summary>

In `peerDependencies`.

→ [expert](expert.en.md#libraries)

</details>

<details><summary>9. The price of an abstraction without a second implementation?</summary>

Extra code without benefit.

→ [expert](expert.en.md#trade-offs)

</details>

<details><summary>10. Is a root service released on leaving a section?</summary>

No.

→ [expert](expert.en.md#pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Dependency injection](../../modules/05-dependency-injection/overview.en.md)
- [11 · State management](../../modules/11-state-management/overview.en.md)
- [17 · Dynamic components and DI](../../modules/17-dynamic-components-and-advanced-di/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)

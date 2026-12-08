---
title: "20 · Internals and migration: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 20 · Internals and migration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version 22 migrations, the schematic list and how compilation works.

## What updating to 22 changes

| Migration in `@angular/core` | What it does to keep behaviour |
|---|---|
| `change-detection-eager` | adds `ChangeDetectionStrategy.Eager` to components |
| `http-xhr-backend` | adds `withXhr` where XHR is used |
| `strict-templates-default` | writes `strictTemplates: false` if unset |
| `incremental-hydration` | adds `withNoIncrementalHydration()` |
| `safe-optional-chaining` | wraps `?.` in templates to keep the old `null` |
| `can-match-snapshot-required` | adds the third argument to `canMatch` calls |

After the update, remove these shims gradually.

> ⚠️ Check: The list comes from `migrations.json` of `@angular/core` 22.3; these migrations themselves were not run here.

## On-demand schematics

| Schematic `@angular/core:…` | Moves to |
|---|---|
| `standalone` | standalone components |
| `control-flow` | `@if`, `@for`, `@switch` |
| `inject` | `inject()` |
| `signal-inputs`, `signal-queries`, `outputs`, `signals` | signal APIs |
| `route-lazy-loading` | lazy routes |
| `ngclass-to-class`, `ngstyle-to-style` | plain bindings |
| `common-to-standalone` | separate imports instead of `CommonModule` |
| `self-closing-tags` | self-closing tags |
| `cleanup-unused-imports` | removing unused imports |
| `service` | `@Service` instead of `@Injectable` |

## Compilation

| Term | Meaning |
|---|---|
| AOT | templates compile at build time; the default |
| JIT | compilation in the browser; not needed in production |
| Ivy | the current compiler and runtime: instructions instead of an intermediate tree |
| partial compilation | the library format, finished in the application |
| template type checking | `strictTemplates` |
| `ɵ` in a name | internal API, not for your code |

> ⚠️ Check: The library format and JIT are described from the documentation; they were not checked here. Instruction names are an internal detail and change between versions.

## Pitfalls

- Jumping several major versions skips migrations.
- A migration rewrites files: run on a clean tree and read the diff.
- Some cases are skipped silently unless `--insert-todos` is given.
- Unused imports may remain after a migration.
- Code relying on `ɵ` names breaks on updates.
- Third-party libraries cap the version.
- A signal read after `await` inside `computed` or `effect` is not tracked.

> ⚠️ Check: The points on several versions, third-party libraries and reading after `await` were not run here.

## Interview questions

<details><summary>1. How to move across several versions?</summary>

One major at a time.

→ [basics](basics.en.md#updating-the-version)

</details>

<details><summary>2. What does `control-flow` do?</summary>

Replaces `*ngIf` and `*ngFor` with blocks.

→ [basics](basics.en.md#after)

</details>

<details><summary>3. Why might an input stay unmigrated?</summary>

Type narrowing would break.

→ [basics](basics.en.md#what-is-left-to-do-by-hand)

</details>

<details><summary>4. What do `rf & 1` and `rf & 2` mean?</summary>

Create and update.

→ [advanced](advanced.en.md#what-the-compiler-does)

</details>

<details><summary>5. When does `computed` run?</summary>

When read, if dependencies changed.

→ [advanced](advanced.en.md#a-lazy-graph)

</details>

<details><summary>6. What if a `computed` result did not change?</summary>

Dependents do not recompute.

→ [advanced](advanced.en.md#an-equal-value-stops-the-wave)

</details>

<details><summary>7. Does an effect see every intermediate value?</summary>

No.

→ [advanced](advanced.en.md#no-intermediate-states)

</details>

<details><summary>8. Why does a migration add `Eager`?</summary>

To keep the old behaviour.

→ [expert](expert.en.md#what-updating-to-22-changes)

</details>

<details><summary>9. What is AOT?</summary>

Compilation at build time.

→ [expert](expert.en.md#compilation)

</details>

<details><summary>10. May you use `ɵ` APIs?</summary>

You should not.

→ [expert](expert.en.md#compilation)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Basics and CLI](../../modules/01-basics-and-cli/overview.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)

## Sources

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)

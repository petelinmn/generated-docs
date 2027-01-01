---
title: "Vue"
lang: en
track: vue
kind: track
doc: overview
slug: vue
tags: [vue, javascript, typescript, frontend, reactivity]
versions: "Vue 3.5, Vite, Pinia, Vue Router"
default_level: 4
status: draft
updated: 2026-12-31
---

# Vue

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Vue is a user interface framework for [JavaScript](../javascript/overview.en.md) and [TypeScript](../typescript/overview.en.md): templates, components and reactive state. The track uses the Composition API and single-file components. Version 3.6 with Vapor Mode is still a release candidate at the end of 2026.

**Prerequisites:** JavaScript and TypeScript basics, HTML and CSS.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the storefront and cart of an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Runtime | Node.js LTS |
| Project | `npm create vue@latest`, Vite |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The first application](modules/01-first-app/overview.en.md) — a project, a single-file component, a template
- [02 · Reactivity](modules/02-reactivity/overview.en.md) — `ref`, `reactive`, `computed`, watchers
- [03 · Templates](modules/03-templates/overview.en.md) — directives, lists and `key`, events, classes and styles
- [04 · Components](modules/04-components/overview.en.md) — props, events, slots, `v-model`
- [05 · Lifecycle and composables](modules/05-lifecycle-and-composables/overview.en.md) — hooks, template refs, reusing logic

### Part 2. Advanced topics

- [06 · Forms](modules/06-forms/overview.en.md) — binding, input validation, custom fields
- [07 · Routing](modules/07-routing/overview.en.md) — Vue Router, parameters, guards, lazy loading
- [08 · Shared state](modules/08-state/overview.en.md) — `provide` and `inject`, Pinia
- [09 · Server data](modules/09-data-and-async/overview.en.md) — requests, loading and error states, cancellation
- [10 · TypeScript](modules/10-typescript/overview.en.md) — typing props and events, generic components
- [11 · Testing](modules/11-testing/overview.en.md) — Vitest, Vue Test Utils, end-to-end tests

### Part 3. Expert topics

- [12 · Reactivity internals](modules/12-reactivity-internals/overview.en.md) — proxies, dependency tracking, the scheduler
- [13 · Rendering and performance](modules/13-rendering-and-performance/overview.en.md) — the virtual DOM, the template compiler, Vapor Mode
- [14 · SSR and Nuxt](modules/14-ssr-and-nuxt/overview.en.md) — server-side rendering, hydration, Nuxt
- [15 · Architecture and security](modules/15-architecture-and-security/overview.en.md) — structure of a large application, XSS, delivery

## Related tracks

- [JavaScript](../javascript/overview.en.md)
- [TypeScript](../typescript/overview.en.md)
- [React](../react/overview.en.md)
- [Angular](../angular/overview.en.md)

## Sources

- [Vue: Introduction](https://vuejs.org/guide/introduction.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)

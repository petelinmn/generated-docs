---
title: "Glossary: Vue"
lang: en
track: vue
kind: track
doc: glossary
slug: vue
tags: [vue, glossary]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# Glossary: Vue

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Single-file component

<!-- match: single-file component, single-file components, SFC -->

A `.vue` file where the logic, the template and the styles of a component lie together. [More](modules/01-first-app/basics.en.md)

## Template

<!-- match: `<template>` -->

HTML with bindings to data; Vue compiles it to a function. [More](modules/01-first-app/basics.en.md)

## Vite

<!-- match: Vite -->

A tool that runs a development server and builds the project. [More](modules/01-first-app/basics.en.md)

## Composition API

<!-- match: Composition API, `<script setup>` -->

A way to write components with functions and variables grouped by tasks. [More](modules/01-first-app/expert.en.md)

## Options API

<!-- match: Options API -->

The earlier way to describe a component as an object with the fields `data`, `methods`, `computed`. [More](modules/01-first-app/expert.en.md)

## HMR

<!-- match: HMR -->

Replacing a changed module on an open page without a reload. [More](modules/01-first-app/advanced.en.md)

## Reactivity

<!-- match: reactivity, reactive -->

The ability of data to report a change to those who read it. [More](modules/02-reactivity/basics.en.md)

## ref

<!-- match: `ref` -->

A reactive cell for any value; in the code it is accessed through `.value`. [More](modules/02-reactivity/basics.en.md)

## computed

<!-- match: `computed` -->

A formula: it is recomputed when the sources change and keeps the result. [More](modules/02-reactivity/basics.en.md)

## watch

<!-- match: `watch`, `watchEffect` -->

A watcher: it performs an action when the data has changed. [More](modules/02-reactivity/basics.en.md)

## nextTick

<!-- match: `nextTick` -->

Waiting for the nearest update of the page. [More](modules/02-reactivity/advanced.en.md)

## shallowRef

<!-- match: `shallowRef` -->

A `ref` that watches only the replacement of the value and not its contents. [More](modules/02-reactivity/expert.en.md)

## Directive

<!-- match: directive, directives -->

An attribute with the prefix `v-` that controls an element by data. [More](modules/03-templates/basics.en.md)

## key

<!-- match: `key`, `:key` -->

A stable name of a list element by which Vue recognizes it after changes. [More](modules/03-templates/basics.en.md)

## Event modifier

<!-- match: modifier, modifiers -->

A suffix such as `.prevent` or `.enter` that refines the handling of an event. [More](modules/03-templates/basics.en.md)

## v-memo

<!-- match: `v-memo` -->

Skipping the update of a part of a template while the given values are the same. [More](modules/03-templates/expert.en.md)

## Props

<!-- match: props, `defineProps` -->

Parameters of a component passed by the parent; they are read-only. [More](modules/04-components/basics.en.md)

## Component event

<!-- match: `defineEmits`, `emit` -->

A message from a child component to the parent about what happened. [More](modules/04-components/basics.en.md)

## Slot

<!-- match: slot, slots, `<slot>` -->

A place in a component where the parent inserts its markup. [More](modules/04-components/basics.en.md)

## v-model

<!-- match: `v-model`, `defineModel` -->

A two-way link of a value of the parent with a field or a component. [More](modules/04-components/basics.en.md)

## KeepAlive

<!-- match: `KeepAlive`, `<KeepAlive>` -->

A built-in component that keeps the state of hidden components. [More](modules/04-components/expert.en.md)

## Teleport

<!-- match: `Teleport`, `<Teleport>` -->

A built-in component that puts markup in another place of the page. [More](modules/04-components/expert.en.md)

## Lifecycle

<!-- match: lifecycle -->

The stages of a component from creation to removal. [More](modules/05-lifecycle-and-composables/basics.en.md)

## onMounted

<!-- match: `onMounted`, `onUnmounted` -->

Hooks: code after a component appears on the page and after it is removed. [More](modules/05-lifecycle-and-composables/basics.en.md)

## Composable

<!-- match: composable, composables -->

A `use…` function that joins state and hooks for reuse. [More](modules/05-lifecycle-and-composables/basics.en.md)

## useTemplateRef

<!-- match: `useTemplateRef` -->

Access to an element or a component from the template. [More](modules/05-lifecycle-and-composables/basics.en.md)

## onErrorCaptured

<!-- match: `onErrorCaptured` -->

A hook that receives errors of descendants; the basis of an error boundary. [More](modules/05-lifecycle-and-composables/expert.en.md)

## Zod

<!-- match: Zod -->

A schema library: it describes the shape of data, checks it and infers a TypeScript type. [More](modules/06-forms/advanced.en.md)

## Validation

<!-- match: validation -->

Checking that the input follows the rules; it is required on the server. [More](modules/06-forms/basics.en.md)

## useId

<!-- match: `useId` -->

A unique identifier for linking elements, the same on the server and in the browser. [More](modules/06-forms/expert.en.md)

## Vue Router

<!-- match: Vue Router, ~router -->

The official library that matches a page address and a component. [More](modules/07-routing/basics.en.md)

## SPA

<!-- match: SPA, single-page application -->

An application that changes screens without loading a new page from the server. [More](modules/07-routing/basics.en.md)

## RouterView

<!-- match: `RouterView` -->

The place in a template where the component of the current route is rendered. [More](modules/07-routing/basics.en.md)

## RouterLink

<!-- match: `RouterLink` -->

A link that changes the address without reloading the page. [More](modules/07-routing/basics.en.md)

## Navigation guard

<!-- match: guard, guards -->

A function that decides before a navigation: allow, stop or redirect. [More](modules/07-routing/advanced.en.md)

## Pinia

<!-- match: Pinia -->

The official library of shared state stores for Vue. [More](modules/08-state/basics.en.md)

## provide and inject

<!-- match: `provide`, `inject`, `InjectionKey` -->

Passing a value from an ancestor to any descendant without props. [More](modules/08-state/basics.en.md)

## storeToRefs

<!-- match: `storeToRefs` -->

Takes the state out of a store as `ref` values, keeping the link. [More](modules/08-state/basics.en.md)

## Optimistic update

<!-- match: optimistic update -->

Showing a result before the server answers, with a rollback on a failure. [More](modules/08-state/advanced.en.md)

## TanStack Query

<!-- match: TanStack Query, `useQuery`, `useMutation` -->

A request cache library: it joins identical requests, watches the freshness, retries on a failure. [More](modules/09-data-and-async/advanced.en.md)

## AbortController

<!-- match: `AbortController` -->

A browser object for cancelling a request. [More](modules/09-data-and-async/advanced.en.md)

## Suspense

<!-- match: `Suspense` -->

A component that shows fallback content until asynchronous descendants are ready. [More](modules/09-data-and-async/expert.en.md)

## staleTime

<!-- match: `staleTime` -->

How long the data in the cache is considered fresh. [More](modules/09-data-and-async/advanced.en.md)

## Race of answers

<!-- match: race of answers -->

A late answer to an old request overwrites the result of a new one. [More](modules/09-data-and-async/advanced.en.md)

## vue-tsc

<!-- match: `vue-tsc` -->

A type check for `.vue` files, templates included; a wrapper over `tsc`. [More](modules/10-typescript/basics.en.md)

## Generic component

<!-- match: generic component, generic components -->

A component with a type parameter inferred from the props. [More](modules/10-typescript/advanced.en.md)

## defineSlots

<!-- match: `defineSlots` -->

Describes the types of the data a component passes to slots. [More](modules/10-typescript/advanced.en.md)

## MaybeRefOrGetter

<!-- match: `MaybeRefOrGetter` -->

A parameter type: a value, a `ref` or a function; it is read through `toValue`. [More](modules/10-typescript/advanced.en.md)

## Vue Test Utils

<!-- match: Vue Test Utils -->

The official library for testing Vue components. [More](modules/11-testing/basics.en.md)

## jsdom

<!-- match: jsdom -->

A page without a browser: the DOM and events in Node.js, without layout. [More](modules/11-testing/basics.en.md)

## flushPromises

<!-- match: `flushPromises` -->

Waits for the ready promises and the DOM update in a test. [More](modules/11-testing/advanced.en.md)

## Component stub

<!-- match: stub, stubs -->

An empty replacement of a child component in a test. [More](modules/11-testing/expert.en.md)

## effectScope

<!-- match: `effectScope` -->

A group of reactive effects that can be stopped at once. [More](modules/11-testing/advanced.en.md)

## Effect

<!-- match: ~effect, ~effects -->

A function that Vue repeats when the data it read changes. [More](modules/12-reactivity-internals/basics.en.md)

## Proxy

<!-- match: `Proxy`, ~proxy -->

A wrapper object that intercepts reads and writes of properties. [More](modules/12-reactivity-internals/basics.en.md)

## markRaw

<!-- match: `markRaw` -->

Forbids Vue to wrap an object. [More](modules/12-reactivity-internals/expert.en.md)

## customRef

<!-- match: `customRef` -->

A `ref` with its own rules of subscription and notification. [More](modules/12-reactivity-internals/expert.en.md)

## Update queue

<!-- match: update queue -->

A list of deferred work that runs once in a microtask. [More](modules/12-reactivity-internals/advanced.en.md)

## Virtual DOM

<!-- match: virtual DOM -->

A tree of light objects describing the page; it is compared with the former one. [More](modules/13-rendering-and-performance/basics.en.md)

## defineAsyncComponent

<!-- match: `defineAsyncComponent` -->

A component whose code is loaded at the first display. [More](modules/13-rendering-and-performance/advanced.en.md)

## Virtual list

<!-- match: virtual list -->

A long list in which only the visible rows are created. [More](modules/13-rendering-and-performance/advanced.en.md)

## Vapor Mode

<!-- match: Vapor Mode -->

Compiling Vue templates without a virtual DOM. [More](modules/13-rendering-and-performance/expert.en.md)

## XSS

<!-- match: XSS -->

Running a foreign script on a page on behalf of a visitor. [More](modules/15-architecture-and-security/basics.en.md)

## v-html

<!-- match: `v-html` -->

Inserts a string as HTML without cleaning; dangerous for user data. [More](modules/15-architecture-and-security/basics.en.md)

## DOMPurify

<!-- match: DOMPurify, `DOMPurify` -->

A library that removes dangerous things from HTML. [More](modules/15-architecture-and-security/advanced.en.md)

## CSP

<!-- match: CSP, Content-Security-Policy -->

A header that lists the allowed sources of scripts and resources. [More](modules/15-architecture-and-security/expert.en.md)

## Error boundary

<!-- match: error boundary, `onErrorCaptured` -->

A component that catches a failure inside and shows a replacement. [More](modules/15-architecture-and-security/advanced.en.md)

## SSR

<!-- match: SSR -->

Server-side rendering: the HTML of a page is created on the server on request. [More](modules/14-ssr-and-nuxt/basics.en.md)

## SSG

<!-- match: SSG -->

The HTML of all pages is created in advance, at build time. [More](modules/14-ssr-and-nuxt/basics.en.md)

## Hydration

<!-- match: hydration -->

Attaching an application to the HTML sent by the server. [More](modules/14-ssr-and-nuxt/basics.en.md)

## Nuxt

<!-- match: Nuxt -->

A framework based on Vue: routes from files, server rendering, API handlers. [More](modules/14-ssr-and-nuxt/basics.en.md)

## Hydration mismatch

<!-- match: hydration mismatch -->

The first render in the browser differs from the HTML of the server. [More](modules/14-ssr-and-nuxt/advanced.en.md)

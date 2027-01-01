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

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

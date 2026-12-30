---
title: "Glossary: React"
lang: en
track: react
kind: track
doc: glossary
slug: react
tags: [react, glossary]
versions: "React 19.3"
status: draft
updated: 2026-12-09
---

# Glossary: React

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Component

<!-- match: ~component, ~components -->

A function that returns a description of part of the UI (JSX); its name starts with a capital letter. [More](modules/01-components-and-jsx/basics.en.md)

## JSX

<!-- match: =JSX -->

HTML-like syntax inside JavaScript; compiled into function calls. [More](modules/01-components-and-jsx/basics.en.md)

## Props

<!-- match: props, `props` -->

A component's inputs passed by its parent; read-only. [More](modules/02-props-and-composition/basics.en.md)

## children

<!-- match: `children`, composition -->

A special prop with the content nested inside a component; the basis of composition. [More](modules/02-props-and-composition/basics.en.md)

## State

<!-- match: ~state, `usestate` -->

Data a component remembers between renders; changing it triggers a re-render. [More](modules/03-state-and-events/basics.en.md)

## Render

<!-- match: ~render, ~renders, ~re-render, ~re-renders -->

Calling a component function to get new JSX; it is not the same as updating the DOM. [More](modules/03-state-and-events/basics.en.md)

## Hook

<!-- match: hook, hooks -->

A `useX` function that lets a component use state and other React features; called only at the top level. [More](modules/09-custom-hooks/basics.en.md)

## Key

<!-- match: `key`, key prop -->

A stable list item identifier by which React matches old and new items. [More](modules/04-lists-and-keys/basics.en.md)

## Controlled component

<!-- match: controlled component, controlled components, controlled input -->

A form field whose value lives in React state. [More](modules/05-forms/basics.en.md)

## Effect

<!-- match: effect, effects, `useeffect` -->

Code that synchronises a component with an external system; it runs after render. [More](modules/06-effects/basics.en.md)

## Dependencies

<!-- match: dependency array, dependencies -->

The list of values whose change re-runs an effect or recomputes a memoised value. [More](modules/06-effects/basics.en.md)

## Ref

<!-- match: ref, refs, `useref` -->

A mutable value that survives renders but does not trigger them; often a reference to a DOM node. [More](modules/07-refs-and-dom/basics.en.md)

## Context

<!-- match: =Context, `usecontext`, `createcontext`, context provider -->

A way to pass a value deep into the tree without threading props through every level. [More](modules/08-context-and-reducers/basics.en.md)

## Reducer

<!-- match: reducer, reducers, `usereducer` -->

A pure function `(state, action) → newState`. [More](modules/08-context-and-reducers/basics.en.md)

## Memoization

<!-- match: memoization, `usememo`, `usecallback`, `memo` -->

Caching a result so it is not recomputed or re-rendered when inputs have not changed. [More](modules/11-performance/basics.en.md)

## Reconciliation

<!-- match: reconciliation, virtual dom -->

Comparing the new and old element trees so that only the necessary changes reach the DOM. [More](modules/11-performance/basics.en.md)

## Concurrent rendering

<!-- match: concurrent rendering, `usetransition`, `usedeferredvalue`, transition -->

Rendering can be interrupted for a more urgent update; transitions mark non-urgent updates. [More](modules/12-concurrent-features/basics.en.md)

## Suspense

<!-- match: suspense -->

A boundary that shows a fallback UI while its children are loading. [More](modules/12-concurrent-features/basics.en.md)

## Error boundary

<!-- match: error boundary, error boundaries -->

A component that catches render errors in its subtree and shows a fallback. [More](modules/12-concurrent-features/basics.en.md)

## Action

<!-- match: `useactionstate`, `useformstatus`, `useoptimistic`, form action, server action, server actions -->

A function a form calls on submit; React tracks its state and lets you show an optimistic result. [More](modules/13-actions/basics.en.md)

## Server components

<!-- match: server components, server component, rsc -->

Components that run only on the server and add nothing to the client JavaScript. [More](modules/14-server-rendering/basics.en.md)

## Hydration

<!-- match: hydration, `hydrateroot` -->

Attaching event handlers to server-rendered HTML. [More](modules/14-server-rendering/basics.en.md)

## Strict Mode

<!-- match: strict mode, `strictmode` -->

A development mode that runs renders and effects twice to expose side effects. [More](modules/06-effects/basics.en.md)

## Testing Library

<!-- match: testing library, react testing library, `userevent` -->

A set of tools for tests that interact with the UI the way a user does. [More](modules/10-testing/basics.en.md)

## Portal

<!-- match: portal, portals, `createportal` -->

Rendering a child into a different DOM node, such as `body`. [More](modules/07-refs-and-dom/basics.en.md)

## CSS Modules

<!-- match: css modules, css module -->

CSS files whose class names are local to the module importing them. [More](modules/10a-styling/basics.en.md)

## Accessibility tree

<!-- match: accessibility tree -->

The roles, names and states of elements that assistive technologies read. [More](modules/10b-accessibility/basics.en.md)

## XSS

<!-- match: =XSS -->

Running somebody else’s script on a site’s page. [More](modules/15-security/basics.en.md)

## Error boundary

<!-- match: error boundary, error boundaries -->

A component that catches render errors of its descendants and shows a fallback. [More](modules/16-architecture/basics.en.md)

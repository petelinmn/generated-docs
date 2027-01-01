---
title: "15 · Architecture and security"
lang: en
track: vue
kind: module
doc: overview
slug: 15-architecture-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Architecture and security

🌐 [Русский](overview.ru.md) · **English**

> Divide an application by the areas of the shop and not by kinds of files. Trust nothing that came from outside.

## In brief

The module is about a large application: how to lay the code out, handle failures, keep a foreign script out and deploy the build.

## Key ideas

- The folder of an area contains everything of its own and opens only `index.ts` to the outside.
- Rules are in ordinary functions, without Vue.
- `{{ }}` escapes text; `v-html`, link addresses and templates made of data do not.
- Everything that got into the build is visible to everybody: there can be no secrets there.
- The server checks the rights.

## Minimal example

```vue
<script setup lang="ts">
const review = '<img src=x onerror="alert(1)"> Good tea'
</script>

<template><p>{{ review }}</p></template>
```

```text
<p>&lt;img src=x onerror="alert(1)"&gt; Good tea</p>
```

## When to use it and when not

| Application | Structure |
|---|---|
| a few screens | `components`, `composables`, `pages` |
| dozens of screens, a team | folders by area |
| several teams and products | separate packages in one repository |
| independent release of parts | micro frontends, only on a clear need |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | folders by area, layers, what Vue escapes and what it does not |
| [2. Advanced](advanced.en.md) | working with an API, errors, `v-html` and links, the build and deployment |
| [3. Expert](expert.en.md) | module boundaries, CSP, tokens, upgrades, three code reviews, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 15-architecture-and-security level 5` |
| 6. Tests | not created yet — `/learn vue 15-architecture-and-security level 6` |

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: architecture](../../../react/modules/16-architecture/overview.en.md)
- [React: security](../../../react/modules/15-security/overview.en.md)
- [Web platform: browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

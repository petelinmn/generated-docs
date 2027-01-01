---
title: "07 · Routing"
lang: en
track: vue
kind: module
doc: overview
slug: 07-routing
part: 2
levels: [1, 2, 3, 4]
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Routing

🌐 [Русский](overview.ru.md) · **English**

> A router matches an address and a page. The address is a part of the application state: it is shared, saved and returned to.

## In brief

The module is about Vue Router: the table of routes, links, parameters, guards, loading pages on demand.

## Key ideas

- `routes` links an address pattern with a component, `RouterView` shows the one found.
- Navigation goes through `RouterLink`; from code, through `router.push`.
- A path parameter comes to a component as props.
- When a parameter changes, the component is reused and not created anew.
- A guard on the client is convenience and not protection: the server checks the rights.

## Minimal example

`mini.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/products/:id', name: 'product', component: {} }],
})
await router.push('/products/2?size=m#reviews')
const { name, params, query, hash } = router.currentRoute.value
console.log(name, params, query, hash)
```

```text
product { id: '2' } { size: 'm' } #reviews
```

## When to use it and when not

| Task | Tool |
|---|---|
| an application with several screens | Vue Router |
| filters and a page number | the query string in the address |
| tabs inside a card without their own address | `ref` and `v-if` |
| a site with content and search engines | Nuxt |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | routes, links, parameters, a 404 page |
| [2. Advanced](advanced.en.md) | nested routes, guards, state in the address, lazy loading |
| [3. Expert](expert.en.md) | the order of navigation, matching, failures, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 07-routing level 5` |
| 6. Tests | not created yet — `/learn vue 07-routing level 6` |

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React Router](../../../react/libraries/react-router/overview.en.md)

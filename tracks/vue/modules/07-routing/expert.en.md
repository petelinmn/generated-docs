---
title: "07 · Routing: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Routing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~50 min

## The order of navigation

`order.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', component: page },
    { path: '/a', component: page, beforeEnter: () => console.log('beforeEnter of the route') },
  ],
})
await router.push('/')
router.beforeEach(() => console.log('beforeEach'))
router.beforeResolve(() => console.log('beforeResolve'))
router.afterEach((to) => console.log('afterEach', to.path))
await router.push('/a')
await router.push('/a?tab=2')
```

```text
beforeEach
beforeEnter of the route
beforeResolve
afterEach /a
beforeEach
beforeResolve
afterEach /a
```

In the second navigation only the query string changed: the route is the same, so `beforeEnter` was not called. The full order:

1. `onBeforeRouteLeave` of the leaving components;
2. `beforeEach`;
3. `beforeRouteUpdate` / `onBeforeRouteUpdate` of the reused ones;
4. `beforeEnter` of the route;
5. loading of lazy components;
6. `beforeRouteEnter` of the new ones;
7. `beforeResolve`: everything is ready, the last chance to stop;
8. the navigation is confirmed, `afterEach`, the DOM update.

`afterEach` is suitable for the page title and analytics: it cannot cancel a navigation.

## Matching

`match.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/:rest(.*)*', name: 'not-found', component: page },
    { path: '/products/:id', name: 'product', component: page },
    { path: '/products/new', name: 'new', component: page },
    { path: '/orders/:id(\\d+)', name: 'order', component: page },
    { path: '/docs/:path+', name: 'docs', component: page },
    { path: '/news/:page?', name: 'news', component: page },
  ],
})
for (const path of ['/products/new', '/products/7', '/orders/7', '/orders/x', '/docs/a/b', '/news', '/Products/7/']) {
  const { name, params } = router.resolve(path)
  console.log(path.padEnd(14), name, JSON.stringify(params))
}
```

```text
/products/new  new {}
/products/7    product {"id":"7"}
/orders/7      order {"id":"7"}
/orders/x      not-found {"rest":["orders","x"]}
/docs/a/b      docs {"path":["a","b"]}
/news          news {}
/Products/7/   product {"id":"7"}
```

- The order in the table does not matter: every pattern has a precision score, and `new` beats `:id` although it is written later.
- `+` is one or more segments, `*` is zero or more, `?` is zero or one. Repeatable parameters come as an array.
- The case and a trailing slash do not matter by default; `sensitive` and `strict` change this.

## Navigation failures

`failure.ts`:

```ts
import { createMemoryHistory, createRouter, isNavigationFailure, NavigationFailureType } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/', component: page }, { path: '/edit', component: page }, { path: '/list', component: page }],
})
await router.push('/edit')
const stop = router.beforeEach((_to, from) => from.path !== '/edit')

const blocked = await router.push('/list')
console.log(isNavigationFailure(blocked, NavigationFailureType.aborted), router.currentRoute.value.path)
stop()
const same = await router.push('/edit')
console.log(isNavigationFailure(same, NavigationFailureType.duplicated))
console.log(await router.push('/list'))
```

```text
true /edit
true
undefined
```

`push` does not throw when a navigation is cancelled: it returns a description of the failure, and `undefined` on success. This has to be checked if a window is closed or a message is shown after the navigation.

## Reference

| Feature | Purpose |
|---|---|
| `scrollBehavior(to, from, saved)` | scrolling after a navigation; `saved` is for "Back" |
| `redirect`, `alias` | a redirect; a second address of the same page |
| `components` and `RouterView name` | several places on a page |
| `router.addRoute`, `removeRoute` | routes at run time |
| `RouteMeta` (a type extension) | types for `meta` |
| `router.isReady()` | the first navigation is finished; needed for SSR and tests |
| `RouterLink` `active-class`, `aria-current` | the mark of the current link |
| routes from files (`vue-router/vite`) | a table by the folder `src/pages` with types |

## Gotchas

- **A catch-all `/:rest(.*)*` without the final `*`** encodes slashes when navigating by name.
- **`params` without a place in the path are dropped:** an object cannot be passed to a page this way; use `state`, `query` or a store.
- **Destructuring `const { query } = useRoute()`** loses updates: `route` is a reactive object.
- **`useRoute()` after an `await`** or outside `setup` does not work.
- **An endless redirect:** the guard sends to the sign-in page from the sign-in page too.
- **The focus does not move:** after a change of screen a screen reader is silent; move the focus to the heading.

## Interview questions

<details>
<summary>Why is `RouterLink` better than `<a>`?</summary>


It does not reload the page, marks the current link, builds an address by name, and stays a real link.


</details>

<details>
<summary>How does HTML5 history differ from the hash?</summary>


Ordinary addresses require a server setup; the hash is not sent to the server, but the addresses are worse and it does not suit SSR.


</details>

<details>
<summary>Why was the data not updated on going from one product to another?</summary>


The component was reused, `onMounted` was not called. A `watch` or a `key` is needed.


</details>

<details>
<summary>How do `params` differ from `query`?</summary>


`params` are a part of the path pattern and define the resource; `query` is optional and describes the view.


</details>

<details>
<summary>How to protect an administrator page?</summary>


A guard removes it from the interface, but only the server protects the data.


</details>

<details>
<summary>What does `router.push` return if a guard forbade the navigation?</summary>


A promise with a failure object `NavigationFailure`, not an exception.


</details>

<details>
<summary>When is `beforeEnter` not called?</summary>


When parameters, the query or the hash change within the same route.


</details>

<details>
<summary>What are lazy routes for?</summary>


The first load contains only the code of the page needed.


</details>

<details>
<summary>Where to load data: before the navigation or after?</summary>


After: the screen changes at once and shows loading; before (in a guard): the navigation waits for the data. The first is usually more pleasant.


</details>

<details>
<summary>How to restore the scroll position on "Back"?</summary>


`scrollBehavior` returns `saved` if there is one, otherwise the top of the page.


</details>

## Code review checklist

- Internal links are `RouterLink`, by name.
- A change of a parameter updates the data and cancels the former request.
- Filters and the page are in `query`.
- There is a "not found" for an address and for an object.
- The return address is checked.
- Pages are loaded lazily, a loading failure is handled.
- The server checks the rights.

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React Router](../../../react/libraries/react-router/overview.en.md)

## Sources

- [Navigation Guards: The Full Navigation Resolution Flow](https://router.vuejs.org/guide/advanced/navigation-guards.html)
- [Routes' Matching Syntax](https://router.vuejs.org/guide/essentials/route-matching-syntax.html)
- [Waiting for the result of a Navigation](https://router.vuejs.org/guide/advanced/navigation-failures.html)
- [Scroll Behavior](https://router.vuejs.org/guide/advanced/scroll-behavior.html)

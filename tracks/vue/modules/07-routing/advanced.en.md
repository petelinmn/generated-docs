---
title: "07 · Routing: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Routing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Nested routes

The "Account" section has a common menu and its own pages inside. The component of the section contains its own `RouterView`.

`nested.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    {
      path: '/account',
      component: page,
      meta: { auth: true },
      children: [
        { path: '', name: 'profile', component: page },
        { path: 'orders', name: 'orders', component: page },
        { path: 'orders/:id(\\d+)', name: 'order', component: page },
      ],
    },
  ],
})
const route = router.resolve('/account/orders/7')
console.log(route.name, route.params, route.meta)
console.log(route.matched.map((record) => record.path))
console.log(router.resolve({ name: 'order', params: { id: 7 } }).href)
```

```text
order { id: '7' } { auth: true }
[ '/account', '/account/orders/:id(\\d+)' ]
/account/orders/7
```

A route found is a chain of records: a parent and a child. The `meta` of the parent goes to the child too, so the mark `auth` is enough to set once. `(\\d+)` restricts the parameter to digits.

## A guard: signing in before the orders

`guard.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const user = { name: '' }
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', component: page },
    { path: '/login', name: 'login', component: page },
    { path: '/orders', component: page, meta: { auth: true } },
  ],
})

router.beforeEach((to) => {
  if (to.meta.auth && !user.name) return { name: 'login', query: { next: to.fullPath } }
})

await router.push('/orders')
console.log(router.currentRoute.value.fullPath)
user.name = 'Ann'
const { next } = router.currentRoute.value.query
await router.push(typeof next === 'string' && /^\/(?!\/)/.test(next) ? next : '/')
console.log(router.currentRoute.value.fullPath)
```

```text
/login?next=/orders
/orders
```

- A guard returns nothing or `true` for "allowed", `false` for "stay", an address for "go there".
- After signing in the person returns to where they were going. The address from `next` is checked: only a path inside the site is accepted, otherwise a link with `?next=https://…` leads to a foreign page.
- This does not protect the code of the page and the data: the server checks the rights on every request.

The third parameter of a guard, `next()`, from old examples is deprecated: it is easy to call it twice or to forget it.

## State in the address

A search, sorting, a tab: if a person may want to share a view, its place is in the address.

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const names = ['Green tea', 'Black tea', 'Cup']
const route = useRoute()
const router = useRouter()

const search = computed({
  get: () => String(route.query.q ?? ''),
  set: (q) => router.replace({ query: { ...route.query, q: q || undefined } }),
})
const found = computed(() => names.filter((name) => name.toLowerCase().includes(search.value.toLowerCase())))
</script>

<template>
  <input v-model="search" placeholder="Search">
  <p>{{ found.join(', ') }}</p>
  <code>{{ route.fullPath }}</code>
</template>
```

There is no separate `ref`: the source of truth is the address, and "Back" and refreshing the page work by themselves. `replace` does not litter the history with a record for every letter; for a page number `push` is better. An empty value is removed from the address through `undefined`.

## A component is reused

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import App from './App.vue'
import ProductPage from './ProductPage.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/products/1' },
    { path: '/products/:id', component: ProductPage, props: true },
  ],
})
createApp(App).use(router).mount('#app')
```

```text
mounted 1
Tea
> click two
Cup
```

`src/ProductPage.vue`:

```vue
<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'

const props = defineProps<{ id: string }>()
const title = ref('')

onMounted(() => console.log('mounted', props.id))
watch(
  () => props.id,
  async (id, _old, onCleanup) => {
    const abort = new AbortController()
    onCleanup(() => abort.abort())
    const response = await fetch(`/api/products/${id}`, { signal: abort.signal })
    title.value = (await response.json()).name
  },
  { immediate: true },
)
</script>

<template><h1>{{ title }}</h1></template>
```

`src/App.vue`:

```vue
<template>
  <RouterLink to="/products/1">one</RouterLink> <RouterLink to="/products/2">two</RouterLink>
  <RouterView />
</template>
```

`mounted` ran once: on going from product 1 to product 2 the same component received a new `id`. Loading only in `onMounted` would leave the old product. Solutions: a `watch` of the parameter, as here, or `:key="route.fullPath"` on the `RouterView`, and then the page is created anew as a whole.

## Lazy loading

```ts
const routes = [
  { path: '/', component: CatalogPage },
  { path: '/admin', component: () => import('./pages/AdminPage.vue') },
]
```

The bundler moves `AdminPage` to a separate file and loads it on the first navigation. Usually all the pages but the first are loaded lazily. A function from `defineAsyncComponent` is not passed to a route: the router has its own mechanism.

## Server setup

On refreshing `/products/2` the browser asks the server for such a file, and there is none. The server has to answer with `index.html` to unknown paths, for example, `try_files $uri $uri/ /index.html` in nginx. For hosting without such a setting there is `createWebHashHistory()` with addresses like `/#/products/2`.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| the data is loaded only in `onMounted` | old data after a change of the parameter | `watch` or `key` |
| filters in a `ref` | cannot be shared, "Back" resets them | `query` |
| going to `next` without a check | a redirect to a foreign site | only an internal path |
| the rights are checked only by a guard | the data is available directly | a check on the server |
| a page does not load after a deployment | the old file was removed from the server | `router.onError`, a reload |

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React Router](../../../react/libraries/react-router/overview.en.md)

## Sources

- [Navigation Guards](https://router.vuejs.org/guide/advanced/navigation-guards.html)
- [Lazy Loading Routes](https://router.vuejs.org/guide/advanced/lazy-loading.html)
- [Different History modes](https://router.vuejs.org/guide/essentials/history-mode.html)

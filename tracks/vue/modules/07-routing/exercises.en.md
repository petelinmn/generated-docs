---
title: "Exercises: 07 · Routing"
lang: en
track: vue
kind: module
doc: exercises
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Routing

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A title and a redirect

**Task:** the page title is taken from `meta`, the old address `/basket` leads to `/cart`, an unknown one to the "not found" page.

<details>
<summary>Hint</summary>


`redirect` and `afterEach`; in the browser it is `document.title = …`.


</details>

<details>
<summary>Solution</summary>


`ex1.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const page = {}
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', name: 'home', component: page, meta: { title: 'Shop' } },
    { path: '/cart', name: 'cart', component: page, meta: { title: 'Cart' } },
    { path: '/basket', redirect: { name: 'cart' } },
    { path: '/:rest(.*)*', name: 'lost', component: page, meta: { title: 'Not found' } },
  ],
})
router.afterEach((to) => console.log(`${to.fullPath}: ${to.meta.title}`))
for (const path of ['/', '/basket', '/what/is/it']) await router.push(path)
```

```text
/: Shop
/cart: Cart
/what/is/it: Not found
```


</details>

## 2. Roles

**Task:** the administrator section is closed: without signing in, to the sign-in page with a return; with another role, "no access". Nested pages inherit the rule.

<details>
<summary>Hint</summary>


`meta.roles` on the parent.


</details>

<details>
<summary>Solution</summary>


`ex2.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

declare module 'vue-router' {
  interface RouteMeta { roles?: string[] }
}

const page = {}
let role = ''
const router = createRouter({
  history: createMemoryHistory(),
  routes: [
    { path: '/', component: page },
    { path: '/login', component: page },
    { path: '/forbidden', component: page },
    { path: '/admin', component: page, meta: { roles: ['admin'] }, children: [{ path: 'users', component: page }] },
  ],
})
router.beforeEach((to) => {
  if (!to.meta.roles) return
  if (!role) return { path: '/login', query: { next: to.fullPath } }
  if (!to.meta.roles.includes(role)) return '/forbidden'
})
for (role of ['', 'customer', 'admin']) {
  await router.push('/')
  await router.push('/admin/users')
  console.log(JSON.stringify(role), router.currentRoute.value.fullPath)
}
```

```text
"" /login?next=/admin/users
"customer" /forbidden
"admin" /admin/users
```


</details>

## 3. The page of a list in the address

**Task:** a composable for the page number in `query`: wrong values turn into 1, the other parameters are kept.

<details>
<summary>Hint</summary>


A writable `computed`.


</details>

<details>
<summary>Solution</summary>


`src/useQueryPage.ts`:

```ts
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

export function useQueryPage(last: number) {
  const route = useRoute()
  const router = useRouter()
  return computed({
    get: () => {
      const page = Number(route.query.page)
      return Number.isInteger(page) && page >= 1 && page <= last ? page : 1
    },
    set: (page) => router.push({ query: { ...route.query, page: page === 1 ? undefined : page } }),
  })
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useRoute } from 'vue-router'
import { useQueryPage } from './useQueryPage'

const page = useQueryPage(5)
const route = useRoute()
</script>

<template>
  <button :disabled="page === 1" @click="page--">Previous</button>
  {{ page }} of 5
  <button :disabled="page === 5" @click="page++">Next</button>
  <p>{{ route.fullPath }}</p>
</template>
```

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import App from './App.vue'

const router = createRouter({ history: createWebHistory(), routes: [{ path: '/', component: {} }] })
await router.push('/?sort=price&page=99')
createApp(App).use(router).mount('#app')
```

```text
(Previous, disabled) 1 of 5 (Next)
/?sort=price&page=99
> click Next
(Previous) 2 of 5 (Next)
/?sort=price&page=2
> click Previous
(Previous, disabled) 1 of 5 (Next)
/?sort=price
```


</details>

## 4. An unsaved review

**Task:** when leaving a page with typed text, ask for a confirmation.

<details>
<summary>Hint</summary>


`onBeforeRouteLeave`. Closing the tab needs a separate event, `beforeunload`.


</details>

<details>
<summary>Solution</summary>


`src/EditPage.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { onBeforeRouteLeave } from 'vue-router'

const text = ref('')
onBeforeRouteLeave(() => {
  if (text.value && !window.confirm('Leave without saving?')) return false
})
</script>

<template><h1>Review</h1><textarea v-model="text" /></template>
```

`src/main.ts`:

```ts
import { createApp, h } from 'vue'
import { createRouter, createWebHistory, RouterLink, RouterView } from 'vue-router'
import EditPage from './EditPage.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [{ path: '/', component: EditPage }, { path: '/done', component: { render: () => h('h1', 'Done') } }],
})
createApp({ render: () => [h(RouterLink, { to: '/done' }, () => 'finish'), h(RouterView)] }).use(router).mount('#app')
```

```text
> type Good tea
> click finish
confirm: Leave without saving? -> no
Review
> click finish
confirm: Leave without saving? -> yes
Done
```


</details>

---
title: "Exercises: 14 · SSR and Nuxt"
lang: en
track: vue
kind: module
doc: exercises
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# Exercises: 14 · SSR and Nuxt

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. What runs on the server

**Task:** a component has `setup`, `onServerPrefetch`, `onMounted`, `onUnmounted`. Predict the output of `renderToString`.

<details>
<summary>Hint</summary>


There is no page on the server.


</details>

<details>
<summary>Solution</summary>


`ex1.ts`:

```ts
import { createSSRApp, onMounted, onServerPrefetch, onUnmounted } from 'vue'
import { renderToString } from 'vue/server-renderer'

await renderToString(createSSRApp({
  setup() {
    console.log('setup')
    onServerPrefetch(async () => console.log('onServerPrefetch'))
    onMounted(() => console.log('onMounted'))
    onUnmounted(() => console.log('onUnmounted'))
  },
  template: '<p>page</p>',
}))
```

```text
setup
onServerPrefetch
```


</details>

## 2. The time of the visitor

**Task:** show the local time without a mismatch.

<details>
<summary>Hint</summary>


The server prints a placeholder, the browser prints the time after the appearance.


</details>

<details>
<summary>Solution</summary>


`src/main.ts`:

```ts
import { createSSRApp, onMounted, ref, type Component } from 'vue'
import { renderToString } from 'vue/server-renderer'

const Clock: Component = {
  setup() {
    const now = ref('')
    onMounted(() => { now.value = new Date(Date.UTC(2027, 0, 1, 9)).toLocaleTimeString('en-GB', { timeZone: 'Asia/Tokyo' }) })
    return { now }
  },
  template: '<p>Your time: {{ now || "…" }}</p>',
}
const box = document.querySelector('#app')!
box.innerHTML = await renderToString(createSSRApp(Clock))
console.log(box.innerHTML)
createSSRApp(Clock).mount(box)
```

```text
<p>Your time: …</p>
<p>Your time: 18:00:00</p>
```

For the example the time and the zone are set explicitly; in an application it is `new Date().toLocaleTimeString()`.


</details>

## 3. Choose the way

**Task:** the home page of the shop, a product card with the stock, "Return rules", the cart, a warehouse panel. Which rendering does each have?

<details>
<summary>Hint</summary>


Who reads the page and how often it changes.


</details>

<details>
<summary>Solution</summary>


| Page | Way | Why |
|---|---|---|
| the home page | SSR with a cache of minutes (`swr`) | the same for everybody, changes |
| the card | SSR, the stock by a request from the browser | important for search, the stock gets outdated quickly |
| "Return rules" | a ready file | almost never changes |
| the cart | in the browser | personal, not needed by search |
| the warehouse panel | in the browser | behind a sign-in |


</details>

## 4. A cache with a background refresh

**Task:** an outdated page is given at once, and a new one is prepared for the next visitor.

<details>
<summary>Hint</summary>


Keep the HTML and the lifetime.


</details>

<details>
<summary>Solution</summary>


`ex4.ts`:

```ts
type Cached = { html: string; until: number }
function swr(render: (url: string) => Promise<string>, ttl: number, now: () => number) {
  const cache = new Map<string, Cached>()
  const refresh = async (url: string) => {
    const html = await render(url)
    cache.set(url, { html, until: now() + ttl })
    return html
  }
  return async (url: string) => {
    const hit = cache.get(url)
    if (!hit) return refresh(url)
    if (hit.until <= now()) void refresh(url).catch(() => {})
    return hit.html
  }
}

let time = 0
let version = 0
const page = swr(async () => `v${++version}`, 60, () => time)
console.log(await page('/'), await page('/'))
time = 100
console.log(await page('/'))
await Promise.resolve()
console.log(await page('/'))
```

```text
v1 v1
v1
v2
```

The third request received the former version, the fourth the new one. Personal pages must not be cached this way.


</details>

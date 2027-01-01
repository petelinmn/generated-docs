---
title: "14 · SSR and Nuxt: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR and Nuxt: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A mismatch during hydration

`src/main.ts`:

```ts
import { createSSRApp } from 'vue'

const box = document.querySelector('#app')!
box.innerHTML = '<p>Good morning</p>'
createSSRApp({ template: '<p>{{ text }}</p>', setup: () => ({ text: 'Good evening' }) }).mount(box)
console.log(box.innerHTML)
```

```text
[Vue warn]: Hydration text content mismatch on <p> 
  - rendered on server: Good morning
  - expected on client: Good evening  at <App>
<p>Good evening</p>
```

The server and the browser drew different things. Vue corrected the text and warned; in the production build the warning is hidden, and the correction takes time. The usual reasons:

| Reason | Cure |
|---|---|
| time, random numbers | compute in `onMounted` or pass from the server |
| the time zone and language | format in the browser or set explicitly |
| `localStorage`, the screen width | `onMounted`, CSS media queries |
| wrong nesting: a `<div>` inside a `<p>` | fix the markup: the browser rebuilds it |
| a counter for an `id` | `useId` |

If a difference is unavoidable, use `data-allow-mismatch="text"` on the element, in Nuxt `<ClientOnly>`.

## State per request

`leak.ts`:

```ts
import { createSSRApp, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const shared = ref<string[]>([])
const page = (user: string) =>
  createSSRApp({
    setup() {
      shared.value.push(user)
      return { shared }
    },
    template: '<p>{{ shared.join(", ") }}</p>',
  })

console.log('Ann sees:', await renderToString(page('Ann')))
console.log('Bob sees:', await renderToString(page('Bob')))
```

```text
Ann sees: <p>Ann</p>
Bob sees: <p>Ann, Bob</p>
```

Bob saw Ann: a variable of a module lives while the server works and is shared by everybody. In an SSR application there is neither a `ref` nor a `reactive` at the level of a module. Instead there is a Pinia created per request or `useState('key', …)` in Nuxt.

## Data before rendering

`pinia.ts`:

```ts
import { createPinia, defineStore } from 'pinia'
import { createSSRApp, onServerPrefetch, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const useProduct = defineStore('product', () => {
  const name = ref('')
  const load = async () => { name.value = 'Tea' }
  return { name, load }
})

export async function render() {
  const pinia = createPinia()
  const app = createSSRApp({
    setup() {
      const product = useProduct()
      onServerPrefetch(product.load)
      return { product }
    },
    template: '<h1>{{ product.name }}</h1>',
  })
  app.use(pinia)
  const html = await renderToString(app)
  return { html, state: JSON.stringify(pinia.state.value) }
}
console.log(await render())
```

```text
{ html: '<h1>Tea</h1>', state: '{"product":{"name":"Tea"}}' }
```

`onServerPrefetch` makes the server wait for the data. The state is passed to the page, and the store in the browser starts from it.

It has to be passed carefully:

`state.ts`:

```ts
const product = { name: '</script><script>alert(1)</script>', price: 5 }

const unsafe = `<script>window.__STATE__ = ${JSON.stringify(product)}</script>`
const safe = `<script>window.__STATE__ = ${JSON.stringify(product).replaceAll('<', '\\u003c')}</script>`
console.log(unsafe.split('</script>').length - 1, 'closing tags')
console.log(safe)
```

```text
3 closing tags
<script>window.__STATE__ = {"name":"\u003c/script>\u003cscript>alert(1)\u003c/script>","price":5}</script>
```

A product named `</script>…` would close the tag and run its own script. `<` is replaced with `\u003c`. Nuxt does this itself.

## Rules for paths in Nuxt

`nuxt.config.ts`:

```ts
export default defineNuxtConfig({
  compatibilityDate: '2027-01-01',
  routeRules: {
    '/about': { prerender: true },
    '/account/**': { ssr: false },
  },
  runtimeConfig: { shopKey: '', public: { shopName: 'Tea shop' } },
})
```

| Rule | What happens |
|---|---|
| `prerender: true` | the file is created at build time |
| `ssr: false` | an empty page, everything in the browser |
| `swr: 3600` | an answer from the cache, a refresh in the background |
| `redirect`, `headers`, `cors` | a redirect, headers |

After the build `/about` lies as a ready file in `.output/public`, `/account` comes with an empty `<div id="__nuxt"></div>`, the others are rendered on request.

`runtimeConfig` is filled at the start from the variables `NUXT_…`: `shopKey` is visible only to the server, `public` to everybody.

## `useFetch`, `useAsyncData`, `$fetch`

| Tool | Where |
|---|---|
| `useFetch(url)` | the data of a page |
| `useAsyncData(key, fn)` | the same with any function |
| `$fetch(url)` | in handlers: sending a form, a click |

A call with `await` delays the navigation until the data is received; `useLazyFetch` navigates at once and shows a `status`.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a `ref` at the level of a module | someone else's data | state per request |
| `new Date()` in a template | a mismatch | `onMounted` or `<NuxtTime>` |
| a timer in `setup` | a leak on the server: `onUnmounted` is not called there | `onMounted` |
| a cached page with a user name | someone else's name for everybody | do not cache personal things |
| a secret in `public` | visible to everybody | the private part of `runtimeConfig` |

## Related materials

- [07 · Routing](../07-routing/overview.en.md)
- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: server rendering](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Hydration Mismatch](https://vuejs.org/guide/scaling-up/ssr.html#hydration-mismatch)
- [Cross-Request State Pollution](https://vuejs.org/guide/scaling-up/ssr.html#cross-request-state-pollution)
- [Nuxt: Runtime Config](https://nuxt.com/docs/4.x/guide/going-further/runtime-config)

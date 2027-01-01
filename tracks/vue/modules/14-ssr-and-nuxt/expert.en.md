---
title: "14 · SSR and Nuxt: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR and Nuxt: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A stream instead of waiting

`stream.ts`:

```ts
import { createSSRApp, defineComponent, h, Suspense } from 'vue'
import { pipeToWebWritable } from 'vue/server-renderer'

const Slow = defineComponent({
  async setup() {
    await new Promise((resolve) => setTimeout(resolve, 100))
    return () => h('p', 'reviews')
  },
})
const app = createSSRApp({ render: () => h('main', [h('h1', 'Tea'), h(Suspense, () => h(Slow))]) })
const start = performance.now()
const decoder = new TextDecoder()
pipeToWebWritable(app, {}, new WritableStream<Uint8Array>({
  write: (chunk) => console.log(performance.now() - start < 60 ? 'early:' : 'late: ', decoder.decode(chunk)),
}))
await new Promise((resolve) => setTimeout(resolve, 250))
```

```text
early: <main><h1>Tea</h1>
late:  <p>reviews</p>
late:  </main>
```

The heading went at once, the reviews when they were ready. A visitor sees the beginning earlier, and the server keeps less in memory. The price: the answer code and the headers are sent before it is clear whether the page succeeded; the order of the parts is as in the document.

## Delayed hydration

`src/main.ts`:

```ts
import { createSSRApp, defineAsyncComponent, h, hydrateOnInteraction, onMounted, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const Reviews = {
  setup() {
    const open = ref(false)
    onMounted(() => console.log('reviews are alive'))
    return () => h('button', { onClick: () => { open.value = true } }, open.value ? 'Good tea' : 'Show reviews')
  },
}
const LazyReviews = defineAsyncComponent({
  loader: async () => Reviews,
  hydrate: hydrateOnInteraction('click'),
})
const App = { render: () => h('main', [h(LazyReviews)]) }

const box = document.querySelector('#app')!
box.innerHTML = await renderToString(createSSRApp(App))
createSSRApp(App).mount(box)
console.log('the page is ready')
```

```text
the page is ready
(Show reviews)
> click the button
reviews are alive
(Good tea)
```

The page is ready, and the code of the reviews did not run until it was clicked; the click itself is not lost, Vue repeated it after bringing to life. The strategies of Vue 3.5 are `hydrateOnVisible`, `hydrateOnIdle`, `hydrateOnInteraction`, `hydrateOnMediaQuery`. In Nuxt these are components with a prefix: `<LazyReviews hydrate-on-visible />`.

The goal is to reduce the work during loading: the SSR content is already visible, and it is hydration that the response suffers from.

## How hydration works

The compiler creates another function for the server: it joins strings and not virtual DOM nodes, so it is faster. In the browser the ordinary `render` function builds a description, and Vue traverses the existing elements, comparing the type and the text and attaching handlers. The invisible comments `<!--[-->` and `<!--]-->` mark the boundaries of lists; remove them by minifying the HTML, and hydration breaks.

## Where code runs

| Code | Server | Browser |
|---|---|---|
| `setup` | yes | yes |
| `onServerPrefetch` | yes | no |
| `onMounted`, `onUpdated`, `onUnmounted` | no | yes |
| `watch` with `immediate` | the initial call | yes |
| `watchEffect` | one initial run | yes |
| `watch` without `immediate`, `flush: 'post'` | no | yes |
| `server/` in Nuxt | yes | does not get into the build |
| `<ClientOnly>` | a placeholder | yes |

## Nuxt: a reference

| A folder or a tool | Purpose |
|---|---|
| `app/pages`, `layouts`, `middleware` | pages, frames, guards |
| `app/composables`, `components` | imported by themselves |
| `server/api`, `server/routes`, `server/middleware` | Nitro handlers |
| `shared/` | code for both sides |
| `useState` | state per request, passed to the browser |
| `useCookie`, `useRequestHeaders` | cookies and headers of the request |
| `useSeoMeta`, `useHead` | the title and description |
| `createError`, `error.vue` | an error page with a code |
| server components `.server.vue` | HTML without JavaScript; experimental |

Nitro builds the server for Node.js, Deno, Bun and cloud functions. The mode `nuxt generate` creates only files.

## Gotchas

- **An internal request without cookies:** `$fetch` on the server does not know about the visitor. `useFetch` passes the cookies for its own addresses; otherwise use `useRequestFetch`.
- **`useFetch` inside a click handler** works incorrectly: `$fetch` is needed there.
- **A composable after an `await`** in an ordinary function loses the Nuxt context.
- **A library with `window` on import** breaks the server: a `.client.vue` file or a `.client.ts` plugin.
- **`useAsyncData` keys** with the same name share the data.
- **The clock of the server** has another time zone, almost always UTC.

## Interview questions

<details>
<summary>What is SSR for?</summary>


To show the content earlier and give it to search engines and social networks.


</details>

<details>
<summary>What is hydration?</summary>


Attaching an application to HTML from the server: traversing the elements and connecting handlers without recreation.


</details>

<details>
<summary>What causes a mismatch?</summary>


The first render in the browser differs: time, randomness, browser data, wrong nesting.


</details>

<details>
<summary>How does SSR differ from SSG?</summary>


The HTML is created on a request or at build time.


</details>

<details>
<summary>Why is a `ref` at the level of a module not allowed?</summary>


It is shared by all requests of the server: one visitor sees the data of another.


</details>

<details>
<summary>How does `useFetch` differ from `$fetch`?</summary>


The first remembers the result of the server and passes it to the browser; the second is just a request.


</details>

<details>
<summary>Why is a page visible but a button does not respond?</summary>


Hydration has not finished yet. Less code and delayed hydration help.


</details>

<details>
<summary>Which hooks do not run on the server?</summary>


`onMounted`, `onUpdated`, `onUnmounted` and those related to them.


</details>

<details>
<summary>How to pass state to a page safely?</summary>


Escape `<` in the JSON; better with the tools of Nuxt or the library `devalue`.


</details>

<details>
<summary>When is SSR harmful?</summary>


An account area behind a sign-in, high interactivity, no resources for a server: complexity without a gain.


</details>

## Code review checklist

- There is no state at the level of a module.
- Browser functions are in `onMounted`.
- The data of a page is `useFetch` or `useAsyncData`.
- Personal pages are not cached.
- An error gives the right answer code.
- Secrets are only in the private part of the settings.
- There are no hydration warnings.

## Related materials

- [07 · Routing](../07-routing/overview.en.md)
- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: server rendering](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Vue: SSR API](https://vuejs.org/api/ssr.html)
- [Lazy Hydration](https://vuejs.org/guide/components/async.html#lazy-hydration)
- [Nuxt: Nuxt Lifecycle](https://nuxt.com/docs/4.x/guide/concepts/nuxt-lifecycle)
- [Nitro: Route Rules](https://nitro.build/guide/routing#route-rules)

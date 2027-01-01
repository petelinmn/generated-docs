---
title: "14 · SSR and Nuxt"
lang: en
track: vue
kind: module
doc: overview
slug: 14-ssr-and-nuxt
part: 3
levels: [1, 2, 3, 4]
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR and Nuxt

🌐 [Русский](overview.ru.md) · **English**

> The server sends a ready page, the browser brings it to life. One code works in two places.

## In brief

The module is about server-side rendering (SSR): what it is for, what hydration is, which rules appear and what Nuxt takes upon itself.

## Key ideas

- The server turns an application into HTML, and a visitor sees the content before the JavaScript is loaded.
- Hydration attaches handlers to ready elements without creating them anew.
- The first render in the browser has to match the server one.
- The state is created for every request separately.
- For a real site Nuxt is taken, and SSR is not assembled by hand.

## Minimal example

`ssr.ts`:

```ts
import { createSSRApp, ref } from 'vue'
import { renderToString } from 'vue/server-renderer'

const app = createSSRApp({
  setup: () => ({ count: ref(1) }),
  template: '<button @click="count++">In the cart: {{ count }}</button>',
})
console.log(await renderToString(app))
```

```text
<button>In the cart: 1</button>
```

## When to use it and when not

| Site | Way |
|---|---|
| a shop, news | SSR |
| documentation, a blog | files ready at build time |
| an account area behind a sign-in | an ordinary application in the browser |
| a mixed one | Nuxt with rules for paths |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | ready HTML from a server, hydration, a page with Nuxt |
| [2. Advanced](advanced.en.md) | mismatches, state per request, passing data, rules for paths |
| [3. Expert](expert.en.md) | a stream, delayed hydration, where code runs, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 14-ssr-and-nuxt level 5` |
| 6. Tests | not created yet — `/learn vue 14-ssr-and-nuxt level 6` |

## Related materials

- [07 · Routing](../07-routing/overview.en.md)
- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: server rendering](../../../react/modules/14-server-rendering/overview.en.md)

---
title: "15 · Architecture and security: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Architecture and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## One door to the server

`http.ts`:

```ts
export class ApiError extends Error {
  readonly status: number
  constructor(status: number) {
    super(`Server answered ${status}`)
    this.status = status
  }
}

export function createApi(options: { base: string; onSignedOut: () => void; fetch?: typeof fetch }) {
  const send = options.fetch ?? fetch
  return async function request<T>(path: string, check: (data: unknown) => T, init: RequestInit = {}): Promise<T> {
    const response = await send(options.base + path, {
      credentials: 'same-origin',
      signal: AbortSignal.timeout(10_000),
      ...init,
      headers: { Accept: 'application/json', 'X-Requested-With': 'shop', ...init.headers },
    })
    if (response.status === 401) options.onSignedOut()
    if (!response.ok) throw new ApiError(response.status)
    return check(await response.json())
  }
}

const isName = (data: unknown) => {
  if (typeof data === 'object' && data && 'name' in data && typeof data.name === 'string') return data.name
  throw new TypeError('Unexpected answer')
}
const answers: Record<string, Response> = {
  '/api/me': Response.json({ name: 'Ann' }),
  '/api/orders': new Response(null, { status: 401 }),
  '/api/old': Response.json({ title: 'Ann' }),
}
const request = createApi({
  base: '/api',
  onSignedOut: () => console.log('go to the sign-in page'),
  fetch: async (url) => answers[String(url)]!,
})
console.log(await request('/me', isName))
for (const path of ['/orders', '/old']) await request(path, isName).catch((error: Error) => console.log(error.message))
```

```text
Ann
go to the sign-in page
Server answered 401
Unexpected answer
```

All requests go through one function: a waiting limit, an error by the code of the answer, a reaction to an expired sign-in, a check of the shape of the answer. Components know only "get the orders". The answer `/old` had another shape, and the error arose here and not somewhere in a template.

`credentials: 'same-origin'` sends the session cookie to your own site. A special header helps against cross-site request forgery (CSRF) together with a check on the server and `SameSite` of the cookie.

## A failure of one block

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'

const app = createApp(App)
app.config.errorHandler = (error, _instance, info) => {
  console.log('report:', (error as Error).message, '|', info)
}
app.mount('#app')
```

`src/ErrorBoundary.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'

const failed = ref(false)
onErrorCaptured(() => { failed.value = true })
</script>

<template>
  <p v-if="failed">This block is unavailable <button @click="failed = false">Try again</button></p>
  <slot v-else />
</template>
```

`src/BrokenReviews.vue`:

```vue
<script setup lang="ts">
const reviews = null as unknown as string[]
</script>

<template><p>{{ reviews.length }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BrokenReviews from './BrokenReviews.vue'
import ErrorBoundary from './ErrorBoundary.vue'

const buy = () => { throw new Error('no connection') }
</script>

<template>
  <h1>Tea</h1>
  <button @click="buy">Buy</button>
  <ErrorBoundary><BrokenReviews /></ErrorBoundary>
</template>
```

```text
report: Cannot read properties of null (reading 'length') | render function
Tea
(Buy)
This block is unavailable (Try again)
> click Buy
report: no connection | native event handler
```

The reviews broke, but the product and buying are in place. `onErrorCaptured` did not return `false`, so the error reached the common handler too, where it is sent to a log. In the production build a link to an error code comes instead of the description of the place. Errors outside Vue (`setTimeout`, unhandled promises) are caught with the events `error` and `unhandledrejection` of `window`.

## Markup and links from a user

`src/safe.ts`:

```ts
import DOMPurify from 'dompurify'

export const safeHtml = (html: string) =>
  DOMPurify.sanitize(html, { ALLOWED_TAGS: ['b', 'i', 'a', 'p', 'ul', 'li'], ALLOWED_ATTR: ['href'] })

export function safeUrl(text: string): string | undefined {
  try {
    const url = new URL(text, window.location.origin)
    return ['https:', 'http:', 'mailto:'].includes(url.protocol) ? url.href : undefined
  } catch {
    return undefined
  }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { safeHtml, safeUrl } from './safe'

const review = '<b>Good tea</b><img src="x" onerror="alert(1)"><a href="javascript:alert(1)">more</a>'
const html = computed(() => safeHtml(review))
const links = ['javascript:alert(1)', 'https://example.com/tea', '/products/1']
</script>

<template>
  <p v-html="html"></p>
  <a v-for="link in links" :key="link" :href="safeUrl(link)" rel="noopener">author</a>
</template>
```

```text
<p><b>Good tea</b><a>more</a></p><a rel="noopener">author</a><a href="https://example.com/tea" rel="noopener">author</a><a href="http://localhost:5173/products/1" rel="noopener">author</a>
```

- DOMPurify left only the allowed tags; `onerror` and `javascript:` are gone.
- `safeUrl` parses the address and compares the protocol with a list of allowed ones: a blacklist is bypassed, for example, with a space or the letter case.
- It is cleaned before the display and not only on saving: old records may lie in the database.

It is best to do without HTML: keep Markdown or data and draw with your own components.

## Settings and the build

- `VITE_…` is substituted during the build; one image for all environments means that the API address is taken from a file the server gives alongside, or that requests go to the own domain.
- The names of files in `assets/` contain a fingerprint of the content: they are cached for a year, and `index.html` is checked every time.
- Source maps are sent to the logging system but not deployed.

```nginx
server {
  root /usr/share/nginx/html;

  add_header Content-Security-Policy "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; frame-ancestors 'none'" always;
  add_header X-Content-Type-Options "nosniff" always;

  location / {
    try_files $uri $uri/ /index.html;
    add_header Cache-Control "no-cache";
    add_header Content-Security-Policy "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; frame-ancestors 'none'" always;
    add_header X-Content-Type-Options "nosniff" always;
  }
  location /assets/ {
    add_header Cache-Control "public, max-age=31536000, immutable";
    add_header X-Content-Type-Options "nosniff" always;
  }
}
```

> ⚠️ Verify: the nginx configuration is given without a run.

The headers are repeated in a `location`: its own `add_header` inside a block cancels the inherited ones.

After a deployment an open tab still has links to the old files, and a lazy page does not load. Vite reports this with the event `vite:preloadError`, see exercise 4. Keeping the former files for a few days helps too.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a `utils` folder for everything | a dump | a function in its area |
| an area imports the insides of another | circular dependencies | `index.ts` and a page |
| `fetch` in every component | different handling of errors | one request layer |
| a token in `localStorage` | theft through XSS | an `HttpOnly` cookie |
| caching `index.html` for a year | nobody sees the new version | `no-cache` |

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: architecture](../../../react/modules/16-architecture/overview.en.md)
- [React: security](../../../react/modules/15-security/overview.en.md)
- [Web platform: browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Application API: app.config.errorHandler](https://vuejs.org/api/application.html#app-config-errorhandler)
- [DOMPurify](https://github.com/cure53/DOMPurify)
- [Vite: Building for Production](https://vite.dev/guide/build)
- [nginx: add_header](https://nginx.org/en/docs/http/ngx_http_headers_module.html)

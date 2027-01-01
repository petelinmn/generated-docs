---
title: "15 · Architecture and security: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Architecture and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1.5 h

## Data as a template

`inject.ts`:

```ts
import { createSSRApp } from 'vue'
import { renderToString } from 'vue/server-renderer'

const userText = '{{ 6 * 7 }}'
console.log(await renderToString(createSSRApp({ template: `<p>${userText}</p>` })))
console.log(await renderToString(createSSRApp({ template: '<p>{{ text }}</p>', setup: () => ({ text: userText }) })))
```

```text
<p>42</p>
<p>{{ 6 * 7 }}</p>
```

In the first case the text of the user became a part of the template, and the expression in it ran: `42`. Any code may be in place of the multiplication. This is running foreign code, especially dangerous on a server. In the second the same text is just data. Never build a `template` from user strings; for the same reason Vue must not be mounted over HTML into which the server inserted user text. A place with foreign text is closed with `v-pre`.

## A map of threats

| Place | Threat | Protection |
|---|---|---|
| `v-html`, `innerHTML` | XSS | cleaning or refusing |
| `:href`, `:src`, `window.open` | `javascript:`, a substituted address | a list of protocols |
| `:style` from data | an overlay over buttons | separate properties |
| `:is` with a name from data | any component or tag | a table of allowed ones |
| a `template` from data | running code | do not do it |
| going to `?next=` | leading to a foreign site | an internal path |
| state in HTML (SSR) | breaking out with `</script>` | escaping `<` |
| `postMessage` | foreign commands | a check of `origin` |
| npm packages | a malicious update | a lock file, `npm audit`, fewer packages |

**CSP** is the second line: even an inserted script does not run. A built Vue application does not need `unsafe-eval`: only the build with the compiler in the browser does. Vue sets `:style` styles through the style object of an element, and the policy does not block them.

**Tokens.** An `HttpOnly`, `Secure`, `SameSite=Lax` cookie is more reliable: a script cannot read it. For signing in through an external provider your own server exchanges the code (BFF), see [identity](../../../identity/overview.en.md).

## Boundaries that hold

Agreements are forgotten, so the import rules are checked by a linter: `eslint-plugin-boundaries`, `no-restricted-imports` or separate packages in a workspace. The essence is in exercise 1.

What is shared across the whole application is made a plugin:

`src/main.ts`:

```ts
import { createApp, h, inject, type InjectionKey, type Plugin } from 'vue'

type Flags = { isOn: (name: string) => boolean }
const flagsKey: InjectionKey<Flags> = Symbol('flags')
const flags: Plugin<[names: string[]]> = {
  install(app, names) {
    app.provide(flagsKey, { isOn: (name) => names.includes(name) })
  },
}
const useFlag = (name: string) => inject(flagsKey, { isOn: () => false }).isOn(name)

const App = { setup: () => { const on = useFlag('new-cart'); return () => h('p', on ? 'new cart' : 'old cart') } }
createApp(App).use(flags, ['new-cart']).mount('#app')
```

```text
new cart
```

The plugin puts a dependency into `provide` and not into `globalProperties`: the type is known, and another one is easy to substitute in a test.

## Upgrading a large application

- The Options API and the Composition API live together in one project: components are converted one by one.
- From Vue 2 (support ended on December 31, 2023): the build `@vue/compat` warns about every outdated technique.
- Updates are frequent and small; the changelog is read for `vue`, `vite`, `vue-router`, `pinia`.

## Review 1: a search

`src/App.vue`:

```vue
<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'

const { query } = reactive({ query: '' })
const text = ref(query)
const list = ref<any>([])
onMounted(() => {
  setInterval(async () => {
    list.value = await (await fetch('/api/search?q=' + text.value)).json()
  }, 30)
})
</script>

<template>
  <input v-model="text">
  <p v-for="(item, index) in list" :key="index">{{ item.name }}</p>
</template>
```

```text
> type R&B
Set(1) { '?q=R&B' }
requests without typing: true
```

Comments:

1. **Important.** `setInterval` is not stopped and sends requests without typing. A `watch` and a cleanup are needed.
2. **Important.** `'…?q=' + text`: "R&B" went as `q=R`, the rest became another parameter. `encodeURIComponent` is needed.
3. **Important.** Answers may come out of order; there is no cancellation.
4. **Important.** `response.ok` is not checked, a failure is not shown.
5. Destructuring a `reactive` loses the link; here the object is simply unnecessary.
6. `any` hides errors; the key is the number instead of the `id`.

Fixed:

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

type Product = { id: number; name: string }
const text = ref('')
const list = ref<Product[]>([])
const failed = ref(false)

watch(text, (value, _old, onCleanup) => {
  const abort = new AbortController()
  const timer = setTimeout(async () => {
    try {
      const response = await fetch(`/api/search?q=${encodeURIComponent(value)}`, { signal: abort.signal })
      if (!response.ok) throw new Error(String(response.status))
      list.value = await response.json()
      failed.value = false
    } catch {
      if (!abort.signal.aborted) failed.value = true
    }
  }, 30)
  onCleanup(() => { clearTimeout(timer); abort.abort() })
})
</script>

<template>
  <input v-model="text" aria-label="Search">
  <p v-if="failed" role="alert">Search is unavailable</p>
  <p v-for="item in list" :key="item.id">{{ item.name }}</p>
</template>
```

```text
> type R
> type R&B
[ '?q=R%26B' ]
[R&B]
R&B tea
```

## Review 2: a review of a product

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const props = withDefaults(defineProps<{ author?: string; site?: string; text?: string }>(), {
  author: 'Bob', site: 'javascript:alert(1)', text: 'Good *tea* <img src=x onerror=alert(1)>',
})
const html = ref(props.text.replace(/\*(.+?)\*/g, '<b>$1</b>'))
</script>

<template><a :href="site">{{ author }}</a><div v-html="html"></div></template>
```

```text
<a href="javascript:alert(1)">Bob</a><div>Good <b>tea</b> <img src="x" onerror="alert(1)"></div>
```

Comments:

1. **Critical.** User text got into `v-html`: XSS.
2. **Critical.** `site` is not checked: `javascript:` in a link.
3. **Important.** `ref(props.text…)` is computed once: a new text is not shown. A `computed` is needed.

Fixed, without HTML at all:

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'

const { author = 'Bob', site = 'javascript:alert(1)', text = 'Good *tea* <img src=x onerror=alert(1)>' } =
  defineProps<{ author?: string; site?: string; text?: string }>()

const parts = computed(() => text.split(/\*(.+?)\*/g).map((part, index) => ({ part, bold: index % 2 === 1 })))
const link = computed(() => (/^https?:\/\//i.test(site) ? site : undefined))
</script>

<template>
  <a v-if="link" :href="link" rel="noopener nofollow">{{ author }}</a>
  <span v-else>{{ author }}</span>
  <div><template v-for="({ part, bold }, index) in parts" :key="index"><b v-if="bold">{{ part }}</b><template v-else>{{ part }}</template></template></div>
</template>
```

```text
<span>Bob</span><div>Good <b>tea</b> &lt;img src=x onerror=alert(1)&gt;</div>
```

A key made of the number is right here: the parts are not rearranged and have no state.

## Review 3: signing in

`r3bad.ts`:

```ts
import { nextTick, ref, watch } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const storage = new Map<string, string>()
const useUser = defineStore('user', () => {
  const user = ref({ name: '', token: '', isAdmin: false })
  watch(user, (value) => storage.set('user', JSON.stringify(value)), { deep: true })
  const logout = () => { user.value.token = '' }
  return { user, logout }
})

setActivePinia(createPinia())
const store = useUser()
store.user = { name: 'Ann', token: 'secret', isAdmin: true }
await nextTick()
console.log(storage.get('user'))
store.logout()
console.log(store.user.isAdmin)
```

```text
{"name":"Ann","token":"secret","isAdmin":true}
true
```

Comments:

1. **Critical.** A token in the browser storage is available to any script. The session belongs in an `HttpOnly` cookie.
2. **Important.** `isAdmin` is read from the storage: it is easy to correct by hand. The role comes from the server, and the rights are checked there too.
3. **Important.** The name and the rights remained after signing out.
4. The server was not told about signing out: the session is alive.

Fixed:

`r3good.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

type User = { name: string; roles: string[] }
type Session = { load: () => Promise<User | null>; end: () => Promise<void> }

const createUseUser = (session: Session) =>
  defineStore('user', () => {
    const user = ref<User | null>(null)
    const isAdmin = computed(() => user.value?.roles.includes('admin') ?? false)
    const load = async () => { user.value = await session.load() }
    const logout = async () => {
      await session.end()
      user.value = null
    }
    return { user, isAdmin, load, logout }
  })

setActivePinia(createPinia())
const useUser = createUseUser({ load: async () => ({ name: 'Ann', roles: ['admin'] }), end: async () => {} })
const store = useUser()
await store.load()
console.log(store.user?.name, store.isAdmin)
await store.logout()
console.log(store.user, store.isAdmin)
```

```text
Ann true
null false
```

The dependency on the server is passed as a parameter, so the store can be checked without a network.

## Interview questions

<details>
<summary>How to organize a large application?</summary>


By areas with a narrow entrance; dependencies go down: pages → areas → shared; rules are without a framework.


</details>

<details>
<summary>Does Vue protect from XSS?</summary>


It escapes text and attributes. It does not protect `v-html`, addresses, templates made of data and direct work with the DOM.


</details>

<details>
<summary>Where to keep a token?</summary>


In an `HttpOnly` cookie. `localStorage` is available to any script of the page.


</details>

<details>
<summary>Can an API key be hidden in a frontend?</summary>


No. Your own server makes the request.


</details>

<details>
<summary>How to handle the errors of an application?</summary>


A boundary through `onErrorCaptured` for a block, `app.config.errorHandler` for the log, `window` events for the rest.


</details>

<details>
<summary>What is CSP?</summary>


A header with a list of allowed sources of code and resources; it limits the consequences of XSS.


</details>

<details>
<summary>How to survive a deployment with open tabs?</summary>


Keep the former files, handle `vite:preloadError`, reload once.


</details>

<details>
<summary>When are micro frontends needed?</summary>


When teams need independent releases. The price is common versions, the size, a uniform look.


</details>

<details>
<summary>A composable, a store or an ordinary function?</summary>


A function if there is no state; a composable for the state of a component; a store for shared state.


</details>

<details>
<summary>How to protect an administrator page?</summary>


The server checks the rights on every request; a guard and hidden buttons are only convenience.


</details>

## Code review checklist

- An import from another area goes only through `index`.
- Rules are checked with a test without Vue.
- There is no `v-html` without cleaning; addresses are checked.
- There are no secrets in `VITE_…` and the browser storage.
- A failure of a block does not bring the page down and gets into the log.
- The rights are checked on the server.
- A new dependency is needed and maintained.

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: architecture](../../../react/modules/16-architecture/overview.en.md)
- [React: security](../../../react/modules/15-security/overview.en.md)
- [Web platform: browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Vue: Security](https://vuejs.org/guide/best-practices/security.html)
- [OWASP: Cross Site Scripting Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Vue 2 End of Life](https://v2.vuejs.org/eol/)
- [Vite: Load Error Handling](https://vite.dev/guide/build#load-error-handling)

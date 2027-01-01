---
title: "01 · The first application: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · The first application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What is in the project

```text
shop/
├── index.html            the entry page
├── vite.config.ts        the settings of the build
├── tsconfig.json         links to tsconfig.app.json and tsconfig.node.json
├── env.d.ts              types of Vite: import.meta.env, pictures
├── public/               files copied as is
└── src/
    ├── main.ts           createApp(App).mount('#app')
    ├── App.vue
    ├── assets/           pictures and styles processed by the build
    └── components/
```

| Command | What it does |
|---|---|
| `npm run dev` | a development server with instant updates (HMR) |
| `npm run type-check` | a type check, including templates (`vue-tsc`) |
| `npm run build` | a type check and a ready build in `dist/` |
| `npm run preview` | look at the ready build locally |

Vite itself does not check types: it only removes them. Type errors are shown by the editor and `vue-tsc`. The VS Code extension is Vue (Official), for the browser there is Vue DevTools.

## Configuring the application

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'

const app = createApp(App)

app.config.errorHandler = (error, _instance, info) => {
  console.log('reported:', (error as Error).message, '|', info)
}
app.config.globalProperties.$currency = 'RUB'
app.mount('#app')

declare module 'vue' {
  interface ComponentCustomProperties {
    $currency: string
  }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
function pay() {
  throw new Error('no money')
}
</script>

<template>
  <p>250 {{ $currency }}</p>
  <button @click="pay">Pay</button>
</template>
```

```text
250 RUB
(Pay)
> click Pay
reported: no money | native event handler
```

`createApp` returns an application object. Before `mount`, libraries (`app.use(router)`), common components (`app.component`), directives and an error handler are connected to it. `errorHandler` receives errors from event handlers, rendering, hooks and watchers, and it is convenient to send them to a monitoring system here. The second parameter is the component instance, the third in development is the place of the error.

Several applications can work on one page: each has its own settings.

## Environment variables

```bash
# .env                 loaded always
VITE_API_URL=https://api.example.com
# .env.development     only for npm run dev
VITE_API_URL=http://localhost:3000
```

In the code the value is available as `import.meta.env.VITE_API_URL`. During the build the text is substituted for the variable, so secrets have no place there: any visitor will see them. Variables without the `VITE_` prefix do not get into the code.

Files from `src/assets` are imported or given by a relative path: the build adds a hash to the name. Files from `public` are available from the root: `/tea.png`.

## Vue without a build

```html
<div id="app">
  <button @click="count++">Clicked: {{ count }}</button>
</div>

<script type="module">
  import { createApp, ref } from 'https://unpkg.com/vue@3/dist/vue.esm-browser.js'

  createApp({
    setup() {
      const count = ref(0)
      return { count }
    },
  }).mount('#app')
</script>
```

The template is compiled right in the browser. This is how a ready page is brought to life. The drawbacks: a larger size, no single-file components, type checks or `<script setup>`; a Content Security Policy with `unsafe-eval` is needed.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a secret in `VITE_…` | a leak | keep it on the server |
| the path `src="./tea.png"` as a string in data | the file does not get into the build | `import tea from './assets/tea.png'` |
| `type-check` turned off in CI | template errors reach the user | `npm run build` with all the steps |
| configuring after `mount` | does not act on what is already created | configure before `mount` |

## Related materials

- [React: components and JSX](../../../react/modules/01-components-and-jsx/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [Creating a Vue Application](https://vuejs.org/guide/essentials/application.html)
- [Vite: Env Variables and Modes](https://vite.dev/guide/env-and-mode)
- [Vite: Static Asset Handling](https://vite.dev/guide/assets)
- [Application API](https://vuejs.org/api/application.html)

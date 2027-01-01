---
title: "14 · SSR и Nuxt: продвинутая теория"
lang: ru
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

# 14 · SSR и Nuxt: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Расхождение при гидратации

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

Сервер и браузер нарисовали разное. Vue исправил текст и предупредил; в рабочей сборке предупреждение скрыто, а исправление стоит времени. Обычные причины:

| Причина | Лечение |
|---|---|
| время, случайные числа | вычислять в `onMounted` или передавать с сервера |
| часовой пояс и язык | форматировать в браузере или задать явно |
| `localStorage`, ширина экрана | `onMounted`, медиазапросы CSS |
| неверная вложенность: `<div>` внутри `<p>` | исправить разметку: браузер её перестраивает |
| счётчик для `id` | `useId` |

Если отличие неизбежно — `data-allow-mismatch="text"` на элементе, в Nuxt — `<ClientOnly>`.

## Состояние на запрос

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

Боб увидел Анну: переменная модуля живёт, пока работает сервер, и общая для всех. В SSR-приложении на уровне модуля нет ни `ref`, ни `reactive`. Вместо этого — Pinia, созданная на запрос, или `useState('key', …)` в Nuxt.

## Данные до отрисовки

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

`onServerPrefetch` заставляет сервер дождаться данных. Состояние передают в страницу, и хранилище в браузере начинает с него.

Передавать нужно осторожно:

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

Товар с названием `</script>…` закрыл бы тег и запустил свой скрипт. `<` заменяют на `\u003c`. Nuxt делает это сам.

## Правила для путей в Nuxt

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

| Правило | Что происходит |
|---|---|
| `prerender: true` | файл создан при сборке |
| `ssr: false` | пустая страница, всё в браузере |
| `swr: 3600` | ответ из кеша, обновление в фоне |
| `redirect`, `headers`, `cors` | перенаправление, заголовки |

После сборки: `/about` лежит готовым файлом в `.output/public`, `/account` приходит с пустым `<div id="__nuxt"></div>`, остальные рисуются по запросу.

`runtimeConfig` заполняется при запуске из переменных `NUXT_…`: `shopKey` виден только серверу, `public` — всем.

## `useFetch`, `useAsyncData`, `$fetch`

| Средство | Где |
|---|---|
| `useFetch(url)` | данные страницы |
| `useAsyncData(key, fn)` | то же с произвольной функцией |
| `$fetch(url)` | в обработчиках: отправка формы, нажатие |

Вызов с `await` задерживает переход до получения данных; `useLazyFetch` переходит сразу и показывает `status`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `ref` на уровне модуля | чужие данные | состояние на запрос |
| `new Date()` в шаблоне | расхождение | `onMounted` или `<NuxtTime>` |
| таймер в `setup` | утечка на сервере: `onUnmounted` там не вызывается | `onMounted` |
| кеш страницы с именем пользователя | чужое имя у всех | не кешировать личное |
| секрет в `public` | виден всем | закрытая часть `runtimeConfig` |

## Связанные материалы

- [07 · Маршрутизация](../07-routing/overview.ru.md)
- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: серверный рендеринг](../../../react/modules/14-server-rendering/overview.ru.md)

## Источники

- [Hydration Mismatch](https://vuejs.org/guide/scaling-up/ssr.html#hydration-mismatch)
- [Cross-Request State Pollution](https://vuejs.org/guide/scaling-up/ssr.html#cross-request-state-pollution)
- [Nuxt: Runtime Config](https://nuxt.com/docs/4.x/guide/going-further/runtime-config)

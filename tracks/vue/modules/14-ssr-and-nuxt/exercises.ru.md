---
title: "Упражнения: 14 · SSR и Nuxt"
lang: ru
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

# Упражнения: 14 · SSR и Nuxt

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Что выполнится на сервере

**Задача:** в компоненте есть `setup`, `onServerPrefetch`, `onMounted`, `onUnmounted`. Предскажите вывод `renderToString`.

<details>
<summary>Подсказка</summary>


Страницы на сервере нет.


</details>

<details>
<summary>Решение</summary>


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

## 2. Время посетителя

**Задача:** покажите местное время без расхождения.

<details>
<summary>Подсказка</summary>


Сервер выводит заполнитель, браузер — время после появления.


</details>

<details>
<summary>Решение</summary>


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

Для примера время и пояс заданы явно; в приложении — `new Date().toLocaleTimeString()`.


</details>

## 3. Выберите способ

**Задача:** главная магазина, карточка товара с остатком, «Правила возврата», корзина, панель склада. Какой рендеринг у каждой?

<details>
<summary>Подсказка</summary>


Кто читает страницу и как часто она меняется.


</details>

<details>
<summary>Решение</summary>


| Страница | Способ | Почему |
|---|---|---|
| главная | SSR с кешем на минуты (`swr`) | одинакова для всех, меняется |
| карточка | SSR, остаток — запросом из браузера | важна для поиска, остаток быстро стареет |
| «Правила возврата» | готовый файл | почти не меняется |
| корзина | в браузере | личная, поиску не нужна |
| панель склада | в браузере | за входом |


</details>

## 4. Кеш с обновлением в фоне

**Задача:** устаревшая страница отдаётся сразу, а новая готовится для следующего.

<details>
<summary>Подсказка</summary>


Храните HTML и срок годности.


</details>

<details>
<summary>Решение</summary>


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

Третий запрос получил прежнюю версию, четвёртый — новую. Личные страницы так кешировать нельзя.


</details>

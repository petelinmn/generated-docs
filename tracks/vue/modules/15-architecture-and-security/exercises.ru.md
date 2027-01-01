---
title: "Упражнения: 15 · Архитектура и безопасность"
lang: ru
track: vue
kind: module
doc: exercises
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# Упражнения: 15 · Архитектура и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Правила импорта

**Задача:** функция по двум путям решает, допустим ли импорт: только вниз, не в соседнюю область, в область — через вход.

<details>
<summary>Подсказка</summary>


Разбейте путь по `/`, сравните номера слоёв.


</details>

<details>
<summary>Решение</summary>


`ex1.ts`:

```ts
const LAYERS = ['pages', 'features', 'shared']

function problem(from: string, to: string): string | undefined {
  const [fromLayer = '', fromFeature] = from.split('/')
  const [toLayer = '', toFeature, ...rest] = to.split('/')
  if (LAYERS.indexOf(toLayer) < LAYERS.indexOf(fromLayer)) return `${fromLayer} must not use ${toLayer}`
  if (toLayer !== 'features' || (fromLayer === 'features' && fromFeature === toFeature)) return
  if (fromLayer === 'features') return 'a feature must not use another feature'
  if (rest.length) return 'use the index of the feature'
}

for (const [from, to] of [
  ['pages/CartPage.vue', 'features/cart'],
  ['pages/CartPage.vue', 'features/cart/price.ts'],
  ['features/cart/useCart.ts', 'features/catalog'],
  ['features/cart/useCart.ts', 'features/cart/price.ts'],
  ['shared/http.ts', 'features/user'],
] as const) console.log(`${from} -> ${to}:`, problem(from, to) ?? 'ok')
```

```text
pages/CartPage.vue -> features/cart: ok
pages/CartPage.vue -> features/cart/price.ts: use the index of the feature
features/cart/useCart.ts -> features/catalog: a feature must not use another feature
features/cart/useCart.ts -> features/cart/price.ts: ok
shared/http.ts -> features/user: shared must not use features
```


</details>

## 2. Ссылки в тексте

**Задача:** в отзыве адреса `https://…` становятся ссылками, остальное — текстом, без `v-html`.

<details>
<summary>Подсказка</summary>


`split` с группой в регулярном выражении оставляет разделители.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { computed } from 'vue'

const text = 'See https://example.com/tea and javascript:alert(1) <b>now</b>'
const parts = computed(() => text.split(/(https?:\/\/[^\s<>"]+)/g))
</script>

<template>
  <p>
    <template v-for="(part, index) in parts" :key="index">
      <a v-if="index % 2" :href="part" rel="noopener nofollow">{{ part }}</a><template v-else>{{ part }}</template>
    </template>
  </p>
</template>
```

```text
<p>See <a href="https://example.com/tea" rel="noopener nofollow">https://example.com/tea</a> and javascript:alert(1) &lt;b&gt;now&lt;/b&gt;</p>
```


</details>

## 3. Отчёт об ошибках

**Задача:** не отправлять одну ошибку бесконечно и скрыть личные данные.

<details>
<summary>Подсказка</summary>


Счётчик по тексту и замена по шаблонам.


</details>

<details>
<summary>Решение</summary>


`ex3.ts`:

```ts
function createReporter(send: (text: string) => void, limit = 2) {
  const seen = new Map<string, number>()
  return (error: unknown, info: string) => {
    const message = error instanceof Error ? error.message : String(error)
    const text = `${message} | ${info}`.replace(/[\w.+-]+@[\w-]+\.[\w.]+/g, '<email>').replace(/\b\d{12,19}\b/g, '<number>')
    const count = (seen.get(text) ?? 0) + 1
    seen.set(text, count)
    if (count <= limit) send(text)
  }
}

const report = createReporter((text) => console.log(text))
for (let i = 0; i < 5; i++) report(new Error('no product'), 'render')
report(new Error('ann@example.com paid with 4111111111111111'), 'click')
```

```text
no product | render
no product | render
<email> paid with <number> | click
```

Замена по шаблонам — страховка: лучше не помещать личное в тексты ошибок вовсе.


</details>

## 4. Устаревшие файлы

**Задача:** при `vite:preloadError` перезагрузить страницу, но не по кругу.

<details>
<summary>Подсказка</summary>


Запомните время перезагрузки в `sessionStorage`.


</details>

<details>
<summary>Решение</summary>


`ex4.ts`:

```ts
type Storage = { get: (key: string) => string | null; set: (key: string, value: string) => void }

function onStaleAssets(storage: Storage, reload: () => void, now: () => number) {
  return (event: { preventDefault: () => void }) => {
    const last = Number(storage.get('reloaded') ?? 0)
    if (now() - last < 10_000) return
    event.preventDefault()
    storage.set('reloaded', String(now()))
    reload()
  }
}

const memory = new Map<string, string>()
let time = 1_000_000
const handler = onStaleAssets(
  { get: (key) => memory.get(key) ?? null, set: (key, value) => memory.set(key, value) },
  () => console.log('reload'),
  () => time,
)
const event = { preventDefault: () => console.log('the error is handled') }
handler(event)
time += 2_000
handler(event)
time += 60_000
handler(event)
```

```text
the error is handled
reload
the error is handled
reload
```

В приложении: `window.addEventListener('vite:preloadError', handler)`.


</details>

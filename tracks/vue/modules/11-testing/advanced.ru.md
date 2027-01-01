---
title: "11 · Тестирование: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [данные с сервера](../09-data-and-async/overview.ru.md) · **Время:** ~1 ч

Во всех проектах этого раздела лежит `vitest.config.ts` из базовой теории.

## Компонент с запросом

`src/ProductList.vue`:

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'

const names = ref<string[]>([])
const status = ref<'loading' | 'ready' | 'failed'>('loading')

async function load() {
  status.value = 'loading'
  try {
    const response = await fetch('/api/products')
    if (!response.ok) throw new Error(String(response.status))
    names.value = await response.json()
    status.value = 'ready'
  } catch {
    status.value = 'failed'
  }
}
onMounted(load)
</script>

<template>
  <p v-if="status === 'loading'">Loading…</p>
  <button v-else-if="status === 'failed'" @click="load">Try again</button>
  <p v-else>{{ names.join(', ') || 'Empty' }}</p>
</template>
```

`src/ProductList.test.ts`:

```ts
import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, expect, test, vi } from 'vitest'
import ProductList from './ProductList.vue'

afterEach(() => vi.unstubAllGlobals())

test('shows loading and then the products', async () => {
  vi.stubGlobal('fetch', vi.fn(async () => Response.json(['Tea', 'Cup'])))
  const wrapper = mount(ProductList)
  expect(wrapper.text()).toBe('Loading…')
  await flushPromises()
  expect(wrapper.text()).toBe('Tea, Cup')
})

test('lets try again after a failure', async () => {
  const fetchMock = vi.fn()
    .mockResolvedValueOnce(new Response(null, { status: 503 }))
    .mockResolvedValueOnce(Response.json(['Tea']))
  vi.stubGlobal('fetch', fetchMock)
  const wrapper = mount(ProductList)
  await flushPromises()
  await wrapper.get('button').trigger('click')
  await flushPromises()
  expect(wrapper.text()).toBe('Tea')
  expect(fetchMock).toHaveBeenCalledTimes(2)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/ProductList.test.ts > shows loading and then the products
 ✓ src/ProductList.test.ts > lets try again after a failure

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

- `fetch` заменён на время теста и возвращён в `afterEach`.
- `flushPromises` дожидается всех готовых промисов и обновления DOM.
- Проверены все три состояния, а не только удачное.

Если запросов много, вместо подмены `fetch` берут MSW: он отвечает на уровне сети, и тест не зависит от того, чем сделан запрос.

## Хранилище и маршрутизатор

`src/cart.ts`:

```ts
import { computed, ref } from 'vue'
import { defineStore } from 'pinia'

export const useCartStore = defineStore('cart', () => {
  const prices = ref<number[]>([])
  const total = computed(() => prices.value.reduce((sum, price) => sum + price, 0))
  return { prices, total, add: (price: number) => { prices.value.push(price) } }
})
```

`src/ProductPage.vue`:

```vue
<script setup lang="ts">
import { useCartStore } from './cart'

defineProps<{ id: string }>()
const cart = useCartStore()
</script>

<template>
  <h1>Product {{ id }}</h1>
  <button @click="cart.add(5)">Buy</button>
  <p>Total: {{ cart.total }} €</p>
</template>
```

`src/cart.test.ts`:

```ts
import { createPinia, setActivePinia } from 'pinia'
import { beforeEach, expect, test } from 'vitest'
import { useCartStore } from './cart'

beforeEach(() => setActivePinia(createPinia()))

test('sums the prices', () => {
  const cart = useCartStore()
  cart.add(5)
  cart.add(12)
  expect(cart.total).toBe(17)
})

test('starts empty', () => {
  expect(useCartStore().total).toBe(0)
})
```

`src/ProductPage.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { createPinia } from 'pinia'
import { expect, test } from 'vitest'
import { createMemoryHistory, createRouter, RouterView } from 'vue-router'
import ProductPage from './ProductPage.vue'

test('opens by the address and adds to the cart', async () => {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [{ path: '/products/:id', component: ProductPage, props: true }],
  })
  await router.push('/products/7')
  const wrapper = mount(RouterView, { global: { plugins: [router, createPinia()] } })
  expect(wrapper.get('h1').text()).toBe('Product 7')
  await wrapper.get('button').trigger('click')
  expect(wrapper.text()).toContain('Total: 5 €')
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/cart.test.ts > sums the prices
 ✓ src/cart.test.ts > starts empty
 ✓ src/ProductPage.test.ts > opens by the address and adds to the cart

 Test Files  2 passed (2)
      Tests  3 passed (3)
```

Хранилище проверяется отдельно, без страницы; новый `createPinia()` перед каждым тестом не даёт корзине перейти из одного в другой. В тесте страницы маршрутизатор и Pinia — настоящие, только история адресов в памяти: так проверяется и то, что `id` дошёл до props.

Для подмены действий есть `createTestingPinia` из `@pinia/testing`: она делает действия пустыми и следит за вызовами.

## Composable и время

`src/useDebounced.ts`:

```ts
import { onScopeDispose, ref, watch, type Ref } from 'vue'

export function useDebounced<T>(source: Ref<T>, pause: number) {
  const result = ref(source.value) as Ref<T>
  let timer: ReturnType<typeof setTimeout> | undefined
  watch(source, (value) => {
    clearTimeout(timer)
    timer = setTimeout(() => { result.value = value }, pause)
  })
  onScopeDispose(() => clearTimeout(timer))
  return result
}
```

`src/useDebounced.test.ts`:

```ts
import { effectScope, nextTick, ref } from 'vue'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { useDebounced } from './useDebounced'

beforeEach(() => { vi.useFakeTimers() })
afterEach(() => { vi.useRealTimers() })

test('waits for a pause and stops with the component', async () => {
  const scope = effectScope()
  const source = ref('')
  const result = scope.run(() => useDebounced(source, 300))!

  source.value = 'te'
  await nextTick()
  vi.advanceTimersByTime(299)
  expect(result.value).toBe('')
  vi.advanceTimersByTime(1)
  expect(result.value).toBe('te')

  source.value = 'tea'
  await nextTick()
  scope.stop()
  expect(vi.getTimerCount()).toBe(0)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/useDebounced.test.ts > waits for a pause and stops with the component

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

`effectScope` заменяет компонент: `scope.stop()` — то же, что уход со страницы. Поддельные часы проверяют 300 мс мгновенно и точно. Composable с `onMounted` проверяют через маленький компонент.

## Сквозной тест

```ts
import { expect, test } from '@playwright/test'

test('a customer buys tea', async ({ page }) => {
  await page.goto('/')
  await page.getByRole('link', { name: 'Tea' }).click()
  await page.getByRole('button', { name: 'Buy' }).click()
  await expect(page.getByText('In the cart: 1')).toBeVisible()
})
```

Playwright запускает настоящий браузер с настоящим приложением. Элементы ищутся по роли и имени, проверка сама ждёт появления. Таких тестов держат немного: вход, покупка, оплата. Этот пример показан без запуска.

> ⚠️ Проверить: сквозной тест не запускался — нужны установленный Playwright и работающее приложение.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `setTimeout` в тесте | медленно и нестабильно | `flushPromises`, поддельные часы |
| одно хранилище на все тесты | порядок влияет на итог | новое перед каждым |
| заменены все дочерние компоненты | связи не проверены | `mount`, заглушки — для тяжёлых |
| большой снимок HTML | обновляют не глядя | точные проверки |
| подмена не снята | падает соседний тест | `afterEach` |

## Связанные материалы

- [09 · Данные с сервера](../09-data-and-async/overview.ru.md)
- [React: тестирование](../../../react/modules/10-testing/overview.ru.md)
- [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Vue Test Utils: Asynchronous Behavior](https://test-utils.vuejs.org/guide/advanced/async-suspense.html)
- [Testing Vue Router](https://test-utils.vuejs.org/guide/advanced/vue-router.html)
- [Pinia: Testing stores](https://pinia.vuejs.org/cookbook/testing.html)
- [Vitest: Timers](https://vitest.dev/guide/mocking/timers)

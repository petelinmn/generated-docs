---
title: "11 · Testing: advanced"
lang: en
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

# 11 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [server data](../09-data-and-async/overview.en.md) · **Time:** ~1 h

All the projects of this section contain `vitest.config.ts` from the basics.

## A component with a request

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

- `fetch` is replaced for the time of the test and returned in `afterEach`.
- `flushPromises` waits for all the ready promises and the DOM update.
- All three states are checked and not only the successful one.

If there are many requests, MSW is taken instead of replacing `fetch`: it answers at the network level, and the test does not depend on what makes the request.

## A store and a router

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

The store is checked separately, without a page; a new `createPinia()` before every test does not let the cart pass from one to another. In the page test the router and Pinia are real, only the address history is in memory: this also checks that the `id` reached the props.

For replacing actions there is `createTestingPinia` from `@pinia/testing`: it makes actions empty and watches the calls.

## A composable and time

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

`effectScope` replaces a component: `scope.stop()` is the same as leaving the page. A fake clock checks 300 ms instantly and exactly. A composable with `onMounted` is checked through a small component.

## An end-to-end test

```ts
import { expect, test } from '@playwright/test'

test('a customer buys tea', async ({ page }) => {
  await page.goto('/')
  await page.getByRole('link', { name: 'Tea' }).click()
  await page.getByRole('button', { name: 'Buy' }).click()
  await expect(page.getByText('In the cart: 1')).toBeVisible()
})
```

Playwright starts a real browser with the real application. Elements are searched by role and name, and a check waits for the appearance itself. There are few such tests: signing in, buying, paying. This example is shown without a run.

> ⚠️ Verify: the end-to-end test was not run, since it needs an installed Playwright and a running application.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `setTimeout` in a test | slow and flaky | `flushPromises`, a fake clock |
| one store for all tests | the order affects the result | a new one before each |
| all child components are replaced | the links are not checked | `mount`, stubs for heavy ones |
| a large HTML snapshot | it is updated without looking | exact checks |
| a replacement is not removed | a neighbouring test fails | `afterEach` |

## Related materials

- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: testing](../../../react/modules/10-testing/overview.en.md)
- [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Vue Test Utils: Asynchronous Behavior](https://test-utils.vuejs.org/guide/advanced/async-suspense.html)
- [Testing Vue Router](https://test-utils.vuejs.org/guide/advanced/vue-router.html)
- [Pinia: Testing stores](https://pinia.vuejs.org/cookbook/testing.html)
- [Vitest: Timers](https://vitest.dev/guide/mocking/timers)

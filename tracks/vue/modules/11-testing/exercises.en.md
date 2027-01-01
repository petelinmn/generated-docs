---
title: "Exercises: 11 · Testing"
lang: en
track: vue
kind: module
doc: exercises
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The setup is `vitest.config.ts` from the basics.

## 1. A star rating

**Task:** a component with `v-model`; check that a click sets the right number of stars.

<details>
<summary>Hint</summary>


Pass `modelValue` and a handler `onUpdate:modelValue` that calls `setProps` to `mount`.


</details>

<details>
<summary>Solution</summary>


`src/StarRating.vue`:

```vue
<script setup lang="ts">
const stars = defineModel<number>({ default: 0 })
</script>

<template>
  <button v-for="n in 5" :key="n" :aria-pressed="n <= stars" @click="stars = n">{{ n }}</button>
</template>
```

`src/StarRating.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import StarRating from './StarRating.vue'

test.each([1, 3, 5])('sets %i stars', async (n) => {
  const wrapper = mount(StarRating, {
    props: { modelValue: 0, 'onUpdate:modelValue': (value: number | undefined) => wrapper.setProps({ modelValue: value }) },
  })
  await wrapper.findAll('button')[n - 1]!.trigger('click')
  expect(wrapper.emitted('update:modelValue')).toEqual([[n]])
  expect(wrapper.findAll('[aria-pressed=true]')).toHaveLength(n)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/StarRating.test.ts > sets 1 stars
 ✓ src/StarRating.test.ts > sets 3 stars
 ✓ src/StarRating.test.ts > sets 5 stars

 Test Files  1 passed (1)
      Tests  3 passed (3)
```


</details>

## 2. A guard

**Task:** check that without signing in the orders page leads to the sign-in page with a return address.

<details>
<summary>Hint</summary>


No components are needed: a router with an in-memory history is enough.


</details>

<details>
<summary>Solution</summary>


`src/guard.test.ts`:

```ts
import { expect, test } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'

function makeRouter(signedIn: () => boolean) {
  const page = {}
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/login', component: page },
      { path: '/orders', component: page, meta: { auth: true } },
    ],
  })
  router.beforeEach((to) => (to.meta.auth && !signedIn() ? { path: '/login', query: { next: to.fullPath } } : true))
  return router
}

test.each([
  [false, '/login?next=/orders'],
  [true, '/orders'],
])('signed in: %s, opens %s', async (signedIn, address) => {
  const router = makeRouter(() => signedIn)
  await router.push('/orders')
  expect(router.currentRoute.value.fullPath).toBe(address)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/guard.test.ts > signed in: false, opens /login?next=/orders
 ✓ src/guard.test.ts > signed in: true, opens /orders

 Test Files  1 passed (1)
      Tests  2 passed (2)
```


</details>

## 3. A countdown

**Task:** a sale banner with seconds; check the countdown, the end and stopping the timer.

<details>
<summary>Hint</summary>


`vi.useFakeTimers({ now })` replaces `Date` too.


</details>

<details>
<summary>Solution</summary>


`src/SaleBanner.vue`:

```vue
<script setup lang="ts">
import { onUnmounted, ref } from 'vue'

const { end } = defineProps<{ end: number }>()
const left = () => Math.max(0, Math.ceil((end - Date.now()) / 1000))
const seconds = ref(left())
const timer = setInterval(() => { seconds.value = left() }, 1000)
onUnmounted(() => clearInterval(timer))
</script>

<template><p>{{ seconds ? `${seconds} s left` : 'The sale is over' }}</p></template>
```

`src/SaleBanner.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { nextTick } from 'vue'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import SaleBanner from './SaleBanner.vue'

beforeEach(() => { vi.useFakeTimers({ now: new Date('2027-01-01T00:00:00Z') }) })
afterEach(() => { vi.useRealTimers() })

test('counts down and cleans up', async () => {
  const wrapper = mount(SaleBanner, { props: { end: Date.now() + 60_000 } })
  expect(wrapper.text()).toBe('60 s left')
  vi.advanceTimersByTime(59_000)
  await nextTick()
  expect(wrapper.text()).toBe('1 s left')
  vi.advanceTimersByTime(1_000)
  await nextTick()
  expect(wrapper.text()).toBe('The sale is over')
  wrapper.unmount()
  expect(vi.getTimerCount()).toBe(0)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/SaleBanner.test.ts > counts down and cleans up

 Test Files  1 passed (1)
      Tests  1 passed (1)
```


</details>

## 4. Fix the test

**Task:** what is bad here? Write it better.

```ts
test('works', async () => {
  const wrapper = mount(SearchBox)
  wrapper.vm.text = 'tea'
  await new Promise((resolve) => setTimeout(resolve, 500))
  expect(wrapper.vm.results.length).toBe(2)
  expect(wrapper.html()).toMatchSnapshot()
})
```

<details>
<summary>Hint</summary>


The name, access to the insides, waiting, the snapshot.


</details>

<details>
<summary>Solution</summary>


`src/SearchBox.vue`:

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const { names } = defineProps<{ names: string[] }>()
const text = ref('')
const results = computed(() => names.filter((name) => name.toLowerCase().includes(text.value.toLowerCase())))
</script>

<template>
  <input v-model="text" aria-label="Search">
  <ul><li v-for="name in results" :key="name">{{ name }}</li></ul>
</template>
```

`src/SearchBox.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import SearchBox from './SearchBox.vue'

test('shows the products whose name contains the text', async () => {
  const wrapper = mount(SearchBox, { props: { names: ['Green tea', 'Cup', 'Black tea'] } })
  await wrapper.get('[aria-label=Search]').setValue('tea')
  expect(wrapper.findAll('li').map((item) => item.text())).toEqual(['Green tea', 'Black tea'])
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/SearchBox.test.ts > shows the products whose name contains the text

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

The name tells about behaviour, the input goes through the field, there is `await` instead of a pause and an exact list instead of a snapshot.


</details>

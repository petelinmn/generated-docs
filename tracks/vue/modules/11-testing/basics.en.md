---
title: "11 · Testing: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [components](../04-components/overview.en.md), [forms](../06-forms/overview.en.md) · **Time:** ~50 min

## What this module is about

After every edit the shop has to be opened again and all the buttons clicked. A test does this in a second. After the module the reader can:

- write and run a component test;
- repeat the actions of a user in it;
- understand the message of a failed test.

## The model: a robot customer

A test is a robot that comes to the shop with an instruction: "type 3, click Buy, make sure that 3 was sent". The robot does not look behind the counter: if the storeroom is rearranged tomorrow and buying works as before, the instruction does not have to change.

```mermaid
flowchart LR
  A["preparation: mount and props"] --> B["an action: setValue, trigger"]
  B --> C["waiting: await"]
  C --> D["a check: text, emitted"]
```

## What to install

Select Vitest when creating the project or add it yourself: `npm install -D vitest jsdom @vue/test-utils`.

`vitest.config.ts`:

```ts
import { defineConfig } from 'vitest/config'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  test: { environment: 'jsdom' },
})
```

jsdom is a page without a browser: there are elements and events, there is no picture on a screen.

## The first component

`src/CartButton.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const { stock } = defineProps<{ stock: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
const count = ref(1)
</script>

<template>
  <p v-if="stock === 0">Sold out</p>
  <form v-else @submit.prevent="emit('buy', count)">
    <label>Count <input v-model.number="count" type="number"></label>
    <p v-if="count > stock" role="alert">Only {{ stock }} left</p>
    <button :disabled="count > stock || count < 1">Buy</button>
  </form>
</template>
```

`src/CartButton.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import CartButton from './CartButton.vue'

test('says that the product is sold out', () => {
  const wrapper = mount(CartButton, { props: { stock: 0 } })
  expect(wrapper.text()).toBe('Sold out')
})

test('sends the chosen count', async () => {
  const wrapper = mount(CartButton, { props: { stock: 5 } })
  await wrapper.get('input').setValue(3)
  await wrapper.get('form').trigger('submit')
  expect(wrapper.emitted('buy')).toEqual([[3]])
})

test('does not let buy more than there is', async () => {
  const wrapper = mount(CartButton, { props: { stock: 2 } })
  await wrapper.get('input').setValue(3)
  expect(wrapper.get('[role=alert]').text()).toBe('Only 2 left')
  expect(wrapper.get('button').attributes('disabled')).toBeDefined()
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/CartButton.test.ts > says that the product is sold out
 ✓ src/CartButton.test.ts > sends the chosen count
 ✓ src/CartButton.test.ts > does not let buy more than there is

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

The lines with the running time are omitted here and below.

- `mount` creates a component with props.
- `get` finds an element and fails if there is none; `find` silently returns an empty result.
- `setValue` types a value, `trigger` fires an event.
- `emitted('buy')` is a list of all the emissions of the event, each with a list of data: hence `[[3]]`.
- The name of a test tells what the component can do. A failed test then explains the breakage itself.

The element with `role="alert"` is found by the role and not by a class: a class is changed when the look is edited, and the role is needed by people with a screen reader too.

## What `await` is for

`src/CartButton.test.ts`:

```ts
import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import { defineComponent, h, ref } from 'vue'

const Counter = defineComponent(() => {
  const count = ref(0)
  return () => h('button', { onClick: () => count.value++ }, String(count.value))
})

test('counts clicks', () => {
  const wrapper = mount(Counter)
  wrapper.get('button').trigger('click')
  expect(wrapper.text()).toBe('1')
})
```

```bash
npx vitest run
```

```text
 RUN  v5.1.2

 ❯ src/CartButton.test.ts (1 test | 1 failed)
   × counts clicks

⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  src/CartButton.test.ts > counts clicks
AssertionError: expected '0' to be '1' // Object.is equality

Expected: "1"
Received: "0"

 ❯ src/CartButton.test.ts:13:26
     11|   const wrapper = mount(Counter)
     12|   wrapper.get('button').trigger('click')
     13|   expect(wrapper.text()).toBe('1')
       |                          ^
     14| })
     15|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯

 Test Files  1 failed (1)
      Tests  1 failed (1)
```

The test expected "1", and the page has "0". The counter is already increased, but Vue updates the DOM in the next tick (see [reactivity](../02-reactivity/advanced.en.md)). `await wrapper.get('button').trigger('click')` waits for the update.

## When to use it

**Suitable:** a price calculation, checking a form, display conditions, a fixed bug so that it does not return.

**Not suitable, take something else:**

- an exact position on the screen → a browser test;
- the type of props → `vue-tsc`;
- markup without logic → look at it yourself.

| | A function test | A component test | An end-to-end test |
|---|---|---|---|
| Speed | milliseconds | tens of milliseconds | seconds |
| What is replaced | nothing | the browser, the server | nothing |
| Confidence | one rule | one screen | the whole path |
| How many | many | enough | a few |

## Try it yourself

<details>
<summary>Remove `|| count < 1` from the component. Does any test fail?</summary>


No: buying zero products is not checked. Add a test: this is the gap found.


</details>

<details>
<summary>Replace `trigger('submit')` of the `form` with a click on the button. Does it work?</summary>


In jsdom only if the component is added to the document: `mount(C, { attachTo: document.body })`. So it is simpler to submit the form.


</details>

<details>
<summary>Rename the inner `count` to `amount`. Do the tests have to change?</summary>


No: they know only what a user sees.


</details>

## Beginner mistakes

- ❌ No `await` at `trigger` → ✅ wait for the update.
- ❌ Checking `wrapper.vm.count` → ✅ check the text.
- ❌ Searching by a styling class → ✅ by a role, a label, a text.
- ❌ A test without `expect` → ✅ at least one check.

## Summary

- Prepare, act, wait, check.
- What is visible is checked: the text and events.
- The simpler the part, the cheaper the test.

**Next:** why the DOM is not updated at once and how Vue learns about changes is in [module 12](../12-reactivity-internals/overview.en.md).

## Related materials

- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: testing](../../../react/modules/10-testing/overview.en.md)
- [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Vue: Testing](https://vuejs.org/guide/scaling-up/testing.html)
- [Vue Test Utils: A Crash Course](https://test-utils.vuejs.org/guide/essentials/a-crash-course.html)
- [Vitest: Getting Started](https://vitest.dev/guide/)

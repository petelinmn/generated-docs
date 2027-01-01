---
title: "11 · Testing: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Stubs and `Teleport`

`src/SlowChart.vue`:

```vue
<script setup lang="ts">
defineProps<{ points: number[] }>()
console.log('drawing a chart')
</script>

<template><canvas /></template>
```

`src/SalesReport.vue`:

```vue
<script setup lang="ts">
import SlowChart from './SlowChart.vue'

const points = [3, 5, 8]
</script>

<template><h1>Sales</h1><SlowChart :points /><Teleport to="body"><p class="toast">Updated</p></Teleport></template>
```

`src/SalesReport.test.ts`:

```ts
import { enableAutoUnmount, mount } from '@vue/test-utils'
import { afterEach, expect, test } from 'vitest'
import SalesReport from './SalesReport.vue'
import SlowChart from './SlowChart.vue'

enableAutoUnmount(afterEach)

test('passes the points to the chart', () => {
  const wrapper = mount(SalesReport, { global: { stubs: { SlowChart: true } } })
  expect(wrapper.getComponent(SlowChart).props('points')).toEqual([3, 5, 8])
  expect(wrapper.html()).toContain('<slow-chart-stub')
})

test('the teleported text is not inside the wrapper', () => {
  const wrapper = mount(SalesReport, { global: { stubs: { SlowChart: true } } })
  expect(wrapper.find('.toast').exists()).toBe(false)
  expect(document.querySelectorAll('.toast')).toHaveLength(1)
})
```

```bash
npx vitest run --reporter=verbose
```

```text
 RUN  v5.1.2

 ✓ src/SalesReport.test.ts > passes the points to the chart
 ✓ src/SalesReport.test.ts > the teleported text is not inside the wrapper

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

- The heavy chart is replaced with a stub: its code did not run, but the props received can be checked.
- The content of a `Teleport` lies outside the wrapper: search for it in `document` or replace `Teleport` with a stub.
- `enableAutoUnmount` removes components after every test: otherwise the second test would find two messages.

`shallowMount` replaces all the descendants at once. It is fast but checks a component that does not exist in the application; use it rarely.

## Tools

| Tool | Strength | Limitation |
|---|---|---|
| Vitest and jsdom | speed, simplicity | no sizes, scrolling, CSS layout |
| Vitest Browser Mode | a component in a real browser | slower, a browser is needed |
| Testing Library (`@testing-library/vue`) | a search by roles, the "like a user" style | less access to component events |
| Playwright | the whole path, different browsers | seconds per test |
| Storybook | a catalog of states, screenshots | maintaining the stories |

## A reference of Vue Test Utils

| Feature | Purpose |
|---|---|
| `get`, `find`, `findAll`, `getComponent` | searching |
| `text()`, `html()`, `attributes()`, `props()`, `classes()` | reading |
| `setValue`, `trigger`, `setProps` | actions, all with `await` |
| `emitted()` | the events of a component |
| `slots`, `attrs` in `mount` | the content of slots, attributes |
| `global.plugins`, `provide`, `stubs`, `mocks` | the environment |
| `attachTo` | add to the document: focus, submitting a form |
| `config.global` | common settings of all tests |

## Where flakiness comes from

- real time and randomness → a fake clock, fixed values;
- the order of tests → there must be no common state; `--sequence.shuffle` checks it;
- waiting "by eye" → `vi.waitFor` or waiting for a condition;
- a real network → answers in the test;
- the time zone and language of the build server → set explicitly.

## Gotchas

- **A test is green without the code too:** see it fail first.
- **`find` does not fail**, and `exists()` was forgotten: take `get`.
- **`toBe` for objects** compares the reference; `toEqual` is needed.
- **Vue warnings** do not fail a test: they can be turned into errors through `config.global.config.warnHandler`.
- **Coverage of 100%** means "the line was executed" and not "the behaviour was checked".
- **Vitest does not check types in tests:** run `vue-tsc` for them too.

## Interview questions

<details>
<summary>What to check in a component?</summary>


The input and the output: props, slots, actions, and the text, events, accessibility. Not internal variables.


</details>

<details>
<summary>Why `await` after `trigger`?</summary>


Vue updates the DOM asynchronously, in a queue.


</details>

<details>
<summary>How does `mount` differ from `shallowMount`?</summary>


The second replaces descendants with stubs; the first checks the real links.


</details>

<details>
<summary>How does `nextTick` differ from `flushPromises`?</summary>


The first waits for the DOM update, the second for all the promises already ready, for example, the answer of a replaced `fetch`.


</details>

<details>
<summary>How to check a composable?</summary>


In an `effectScope`, and if there are lifecycle hooks, in a small component.


</details>

<details>
<summary>What to replace?</summary>


The boundaries: the network, time, randomness, browser functions. Your own code is real where possible.


</details>

<details>
<summary>Why not write only end-to-end tests?</summary>


They are slow, the cause is harder to find, rare cases are harder to create.


</details>

<details>
<summary>Are HTML snapshots useful?</summary>


For small stable fragments. Large ones change with every edit and are updated without looking.


</details>

<details>
<summary>How to search for elements?</summary>


By role, label, text; by `data-testid` when there is nothing else; by styling classes never.


</details>

<details>
<summary>What to do with a flaky test?</summary>


Find the source (time, order, network). A repeated run only hides the error.


</details>

## Code review checklist

- The name of a test describes behaviour.
- The test fails if the code is broken.
- There is no `vm` and no internal variables.
- There is no `setTimeout` and no real network.
- An error and the empty case are checked.
- Replacements are removed, components are cleaned up.
- A fixed bug is secured with a test.

## Related materials

- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: testing](../../../react/modules/10-testing/overview.en.md)
- [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Vue Test Utils: API](https://test-utils.vuejs.org/api/)
- [Vitest: Browser Mode](https://vitest.dev/guide/browser/)
- [Testing Library: queries](https://testing-library.com/docs/queries/about)
- [Playwright: Best Practices](https://playwright.dev/docs/best-practices)

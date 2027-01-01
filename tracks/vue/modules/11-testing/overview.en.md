---
title: "11 · Testing"
lang: en
track: vue
kind: module
doc: overview
slug: 11-testing
part: 2
levels: [1, 2, 3, 4]
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# 11 · Testing

🌐 [Русский](overview.ru.md) · **English**

> A test acts like a user: it clicks and reads. It does not touch the insides of a component.

## In brief

The module is about testing a Vue application: functions, stores, components and the path of a user in a browser.

## Key ideas

- Rules are in ordinary functions, which are the fastest to check.
- A component: give props, click, look at the text and events.
- The DOM is not updated at once: an `await` is needed after an action.
- Only the boundaries are replaced: the network and time.
- A few main paths are checked in a real browser.

## Minimal example

`src/sum.test.ts`:

```ts
import { expect, test } from 'vitest'

const total = (prices: number[]) => prices.reduce((sum, price) => sum + price, 0)

test('sums the prices', () => {
  expect(total([5, 12])).toBe(17)
})
```

```bash
npx vitest run
```

```text
 RUN  v5.1.2

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## When to use it and when not

| What to check | Tool |
|---|---|
| a calculation, a composable, a store | Vitest |
| the behaviour of a component | Vue Test Utils or Testing Library |
| the whole purchase path | Playwright |
| the look | screenshots in a browser |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the first component test, user actions, events |
| [2. Advanced](advanced.en.md) | a server, a store, a router, composables, time |
| [3. Expert](expert.en.md) | what to test, browser tests, flakiness, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 11-testing level 5` |
| 6. Tests | not created yet — `/learn vue 11-testing level 6` |

## Related materials

- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: testing](../../../react/modules/10-testing/overview.en.md)
- [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)

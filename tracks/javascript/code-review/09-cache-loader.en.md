---
title: "09 · A loading cache"
lang: en
track: javascript
kind: code-review
doc: task
slug: 09-cache-loader
part: 3
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 09 · A loading cache 🔴

🌐 [Русский](09-cache-loader.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A cache in front of a slow database. Requirements:

- `get(key)` returns the value, loading it at most once per `ttl` ms.
- Concurrent calls for one key make **one** request.
- A loading error is not cached.
- The values `0`, `""`, `false` are valid and are cached.
- The cache holds no more than `max` keys.

## Code

`cache-loader.js`:

```javascript
export function createCache(load, { ttl = 1000, max = 100, now = Date.now } = {}) {
  const entries = {}

  return async function get(key) {
    const entry = entries[key]
    if (entry && entry.value && now() - entry.time < ttl) {
      return entry.value
    }

    const value = await load(key)
    entries[key] = { value, time: now() }

    if (Object.keys(entries).length > max) {
      delete entries[0]
    }
    return value
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · minor · an object instead of a `Map`**

Keys become strings, there are inherited properties, the size needs a scan, and numeric keys do not keep insertion order. A `Map` solves all of it.

**PR comment:** "Use a `Map`"

</details>

<details><summary>Problem 2</summary>

**Line 6 · important · falsy values are not cached**

`0`, `""`, `false` fail the `entry.value` check, and every call goes to the database. Check that the entry exists, not its value.

**PR comment:** "`0` is reloaded every time"

</details>

<details><summary>Problem 3</summary>

**Line 10 · blocker · concurrent calls each load**

The entry appears only after the `await`. A hundred concurrent requests for an expired key make a hundred database queries. Cache the **promise** at once and delete the entry on failure.

**PR comment:** "Blocker: cache stampede, cache the promise"

</details>

<details><summary>Problem 4</summary>

**Line 14 · blocker · the size limit does not work**

It deletes the key `"0"`, not the oldest entry. Memory grows without bound. In a `Map` the first key is the earliest: `entries.delete(entries.keys().next().value)`.

**PR comment:** "Blocker: nothing is evicted, a leak"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 1.** `Date.now` is a default without a call and without `bind`: the method does not use `this`, so no context is lost, and tests can replace the clock.

</details>

<details><summary>Comments that do not count</summary>

`Date.now` jumps when the clock changes; `performance.now` is made for intervals. Eviction is by insertion order, not LRU: ask what is needed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cache-loader.js](code/fixed/cache-loader.js), [code/tests/cache-loader.test.js](code/tests/cache-loader.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/cache-loader.test.js
```

</details>

<details><summary>Related materials</summary>

- [Promises and async/await](../modules/12-promises-and-async-await/overview.en.md)
- [Performance and memory](../modules/19-performance-and-memory/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Map](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Map)
- [Promise](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise)

</details>

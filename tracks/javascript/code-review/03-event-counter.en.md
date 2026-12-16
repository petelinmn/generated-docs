---
title: "03 · Event counter"
lang: en
track: javascript
kind: code-review
doc: task
slug: 03-event-counter
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 03 · Event counter 🟢

🌐 [Русский](03-event-counter.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An analytics module subscribes to events. Requirements:

- `tracker.listen(emitter)` counts `click` events by the `id` field.
- `listen` returns an unsubscribe function; after it events are not counted.
- `top(n)` returns the `n` most frequent `id`s, most frequent first.
- Identifiers are arbitrary strings, `"constructor"` included.

## Code

`event-counter.js`:

```javascript
export class Tracker {
  counts = {}

  handle(event) {
    this.counts[event.id] = (this.counts[event.id] || 0) + 1
  }

  listen(emitter) {
    emitter.on('click', this.handle)
    return () => emitter.off('click', this.handle.bind(this))
  }

  top(n) {
    return Object.keys(this.counts)
      .sort((a, b) => this.counts[a] - this.counts[b])
      .slice(0, n)
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · important · an object used as a dictionary**

A `{}` has inherited properties. For `id = "constructor"` the value is a function, and `+ 1` concatenates it with a number. Use a `Map`.

**PR comment:** "Arbitrary keys need a `Map`"

</details>

<details><summary>Problem 2</summary>

**Line 9 · blocker · the method loses `this`**

The function is passed without its object. `EventEmitter` calls it with `this` set to the emitter, which has no `counts`: a `TypeError` on the first event. Declare the handler as an arrow class field.

**PR comment:** "Blocker: `this` is lost, crashes on the first click"

</details>

<details><summary>Problem 3</summary>

**Line 10 · important · unsubscribing does nothing**

`bind` creates a new function each time, and `off` looks for the very one that was subscribed. The handler stays and the object is never released. Subscribe and unsubscribe the same reference.

**PR comment:** "`off` gets a different function: a leak"

</details>

<details><summary>Problem 4</summary>

**Line 15 · important · sorting in ascending order**

`a - b` orders from small to large, so `top` returns the rarest ones.

**PR comment:** "`top` returns the rarest"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 16.** `slice` does not throw when `n` exceeds the length: it returns what there is. No length check is needed.

</details>

<details><summary>Comments that do not count</summary>

`counts` grows without bound: ask how many distinct `id`s are possible. The field would be better private (`#counts`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/event-counter.js](code/fixed/event-counter.js), [code/tests/event-counter.test.js](code/tests/event-counter.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/event-counter.test.js
```

</details>

<details><summary>Related materials</summary>

- [Functions](../modules/04-functions/overview.en.md)
- [Classes](../modules/06-classes/overview.en.md)
- [Browser: the DOM and events](../modules/17-browser-dom-and-events/overview.en.md)

</details>

<details><summary>Sources</summary>

- [this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this)
- [Function.prototype.bind](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Function/bind)
- [Map](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Map)

</details>

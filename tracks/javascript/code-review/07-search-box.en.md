---
title: "07 · Search suggestions"
lang: en
track: javascript
kind: code-review
doc: task
slug: 07-search-box
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 07 · Search suggestions 🟡

🌐 [Русский](07-search-box.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A search field requests suggestions. Requirements:

- The request leaves after a pause of `delay` ms in typing.
- Only the results of the **latest** request are shown.
- An HTTP error is an error, not an empty result.
- The query text reaches the server undistorted.

## Code

`search-box.js`:

```javascript
export function createSearch(fetch, show, delay = 300) {
  let timer

  return function onInput(query) {
    clearTimeout(timer)
    timer = setTimeout(async () => {
      const response = await fetch('/search?q=' + query)
      const data = await response.json()
      show(data.items || [])
    }, delay)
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

**Line 6 · important · nobody catches errors inside the timer**

If `fetch` or `json` throws, the promise rejects with no handler. The user sees nothing. A `try/catch` inside is needed.

**PR comment:** "Wrap the request in `try/catch`"

</details>

<details><summary>Problem 2</summary>

**Line 7 · important · the query is not encoded**

`&`, `#`, `+` in the text change the meaning of the URL: `a&b=1` sends `q=a` and an extra parameter. Use `URLSearchParams`.

**PR comment:** "Encode with `URLSearchParams`"

</details>

<details><summary>Problem 3</summary>

**Line 8 · important · the status is not checked**

`fetch` does not treat 404 and 500 as errors. Check `response.ok`, or a server failure looks like "nothing found".

**PR comment:** "Check `response.ok`"

</details>

<details><summary>Problem 4</summary>

**Line 9 · blocker · an old answer overwrites a new one**

Debouncing cancels only requests that have not left yet. A slow one already sent may arrive after a newer one and show suggestions for old text. Abort the previous one with `AbortController` or compare request numbers.

**PR comment:** "Blocker: responses race, use `AbortController`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** `clearTimeout` with `undefined` or with a timer that already fired does nothing; no check is needed before calling it.

</details>

<details><summary>Comments that do not count</summary>

An empty query is also sent to the server. Injecting `fetch` is good for tests.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/search-box.js](code/fixed/search-box.js), [code/tests/search-box.test.js](code/tests/search-box.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/search-box.test.js
```

</details>

<details><summary>Related materials</summary>

- [The event loop and concurrency](../modules/13-event-loop-and-concurrency/overview.en.md)
- [Browser: the DOM and events](../modules/17-browser-dom-and-events/overview.en.md)

</details>

<details><summary>Sources</summary>

- [AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController)
- [Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [URLSearchParams](https://developer.mozilla.org/en-US/docs/Web/API/URLSearchParams)

</details>

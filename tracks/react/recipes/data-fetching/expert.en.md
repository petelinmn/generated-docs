---
title: "Data fetching: scale and edge cases"
lang: en
track: react
kind: recipe
doc: expert
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Data fetching: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Waterfalls

If a child starts its request only after the parent's answer, delays add up. Load in parallel: `Promise.all`, prefetching, a route loader.

## Strict Mode

In development effects run twice (mount, cleanup, mount). A correct cleanup makes this invisible; a duplicate request in development is not a bug.

## Other cases

- Pagination: the key includes the page; do not hide the previous page.
- Search as you type: debounce and cancel.
- `AbortSignal.timeout(ms)` bounds the wait.
- Aborting on the client does not undo work the server already did.

## Interview questions

**1. What is a fetch race?**

<details><summary>Answer</summary>

A late response of an old request overwrites a newer one.

</details>

**2. How do you prevent it?**

<details><summary>Answer</summary>

`AbortController` or a flag in the effect cleanup.

</details>

**3. Why does a request run twice in development?**

<details><summary>Answer</summary>

Strict Mode checks effect cleanup.

</details>

## Related materials

- [Concurrent features](../../modules/12-concurrent-features/overview.en.md)

## Sources

- [StrictMode](https://react.dev/reference/react/StrictMode)

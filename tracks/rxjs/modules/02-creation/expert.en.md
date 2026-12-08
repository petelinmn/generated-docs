---
title: "02 · Creating streams: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Creating streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference, scheduling and pitfalls.

## Creation function reference

| Function | Completes | Lazy | Note |
|---|---|---|---|
| `of(...)` | at once | arguments evaluated up front | synchronous |
| `from(x)` | after the last item | a promise is already running | array, iterable, promise, async iterable |
| `range(start, count)` | yes | yes | the second argument is a count |
| `generate(...)` | by condition | yes | a loop as a stream |
| `fromEvent`, `fromEventPattern` | no | listener on subscribe | a hot source |
| `interval(p)` | no | yes | starts at 0 |
| `timer(d)` | after one | yes | |
| `timer(d, p)` | no | yes | |
| `defer(f)` | as the result of `f` | yes | `f` per subscription |
| `iif(c, a, b)` | as the chosen one | condition on subscribe | `a` and `b` already exist |
| `EMPTY`, `NEVER`, `throwError(f)` | yes, no, with error | — | |
| `fromFetch`, `ajax` | after the response | yes | abort the request |

## Asynchronous delivery

`scheduled` creates a stream with a given scheduler:

```ts
import { asapScheduler, asyncScheduler, from, scheduled } from 'rxjs';

scheduled([1, 2], asyncScheduler).subscribe((v) => console.log('async', v));
scheduled([1, 2], asapScheduler).subscribe((v) => console.log('asap', v));
from([1, 2]).subscribe((v) => console.log('sync', v));
```

```text
sync 1
sync 2
asap 1
asap 2
async 1
async 2
```

## Pitfalls

- `of(promise)` emits the promise itself, not its value.
- `from(fetch(url))` sends the request before subscribe and does not cancel it.
- `fromEvent` on a node list attaches to the nodes that exist at subscribe time.
- `interval` without `take` or unsubscribe runs forever.
- `range(5, 3)` is 5, 6, 7, not "from 5 to 3".
- `throwError(new Error())` is the deprecated form: pass a factory.
- A generator passed to `from` is consumed: a second subscription gets nothing.

> ⚠️ Check: These points come from the API documentation; they were not run separately here.

## Interview questions

<details><summary>1. How does `of([1,2])` differ from `from([1,2])`?</summary>

One value versus two.

→ [basics](basics.en.md#of-and-from)

</details>

<details><summary>2. When does `fromEvent` add its listener?</summary>

On subscribe.

→ [basics](basics.en.md#events)

</details>

<details><summary>3. When does `interval(100)` first emit?</summary>

After 100 ms.

→ [basics](basics.en.md#timers)

</details>

<details><summary>4. How do `EMPTY` and `NEVER` differ?</summary>

`EMPTY` completes.

→ [basics](basics.en.md#empty-never-throwerror-range)

</details>

<details><summary>5. What is `defer` for?</summary>

Creating the source per subscription.

→ [advanced](advanced.en.md#defer)

</details>

<details><summary>6. What does `bindNodeCallback` do with the first callback argument?</summary>

Treats it as the error.

→ [advanced](advanced.en.md#callbacks)

</details>

<details><summary>7. Is a 500 response an error for `fromFetch`?</summary>

No.

→ [advanced](advanced.en.md#fromfetch)

</details>

<details><summary>8. What is the second argument of `range`?</summary>

The count.

→ [expert](expert.en.md#creation-function-reference)

</details>

<details><summary>9. How to make delivery asynchronous at creation?</summary>

`scheduled` with a scheduler.

→ [expert](expert.en.md#asynchronous-delivery)

</details>

<details><summary>10. What does `of(promise)` emit?</summary>

The promise itself.

→ [expert](expert.en.md#pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JavaScript iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [from](https://rxjs.dev/api/index/function/from)
- [fromEvent](https://rxjs.dev/api/index/function/fromEvent)
- [defer](https://rxjs.dev/api/index/function/defer)
- [timer](https://rxjs.dev/api/index/function/timer)
- [fromFetch](https://rxjs.dev/api/fetch/fromFetch)
- [bindNodeCallback](https://rxjs.dev/api/index/function/bindNodeCallback)

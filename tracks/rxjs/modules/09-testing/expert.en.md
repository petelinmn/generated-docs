---
title: "09 · Testing streams: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 09 · Testing streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reading failures, limitations and reference.

## What a failure looks like

```ts
import assert from 'node:assert/strict';
import { delay } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => {
  const frames = (log: { frame: number }[]) => log.map((entry) => entry.frame).join(',');
  assert.equal(frames(actual), frames(expected), `frames: got ${frames(actual)}, expected ${frames(expected)}`);
});

try {
  scheduler.run(({ cold, expectObservable }) => {
    // Wrong expectation on purpose: the delay is 2 ms, not 1 ms.
    expectObservable(cold('a|').pipe(delay(2))).toBe('-a|');
  });
} catch (e) {
  console.log((e as Error).message);
}
```

```text
frames: got 2,2, expected 1,2

'2,2' !== '1,2'
```

A list of events with frame numbers is compared; your comparison function can make it more readable.

## Promises and virtual time

```ts
import { delay, from, of } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const seen: string[] = [];

scheduler.run(() => {
  of('timer').pipe(delay(1000)).subscribe((v) => seen.push(v));
  from(Promise.resolve('promise')).subscribe((v) => seen.push(v));
});

console.log('after run:', seen.join(','));
queueMicrotask(() => queueMicrotask(() => console.log('later:', seen.join(','))));
```

```text
after run: timer
later: timer,promise
```

`TestScheduler` virtualises RxJS scheduler timers, not microtasks. Replace promises with `cold` in such tests.

## Parsing a diagram

```ts
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});

scheduler.run(() => {
  for (const m of TestScheduler.parseMarbles('  -a (bc) 5ms |', undefined, undefined, false, true)) {
    console.log(m.frame, m.notification.kind, m.notification.kind === 'N' ? m.notification.value : '');
  }
});
```

```text
1 N a
2 N b
2 N c
11 C 
```

Inside `run` spaces mean nothing and are used for alignment. The group `(bc)` sits at frame 2 but advances time by 4 frames.

## Syntax reference

| Sign | Meaning |
|---|---|
| `-` | one frame |
| `10ms`, `2s`, `1m` | time skip, separated by spaces |
| `a`, `b`, `0` | a value |
| `\|` | completion |
| `#` | an error |
| `()` | events of one frame |
| `^` | subscription point (`hot`, subscriptions) |
| `!` | unsubscription (subscriptions) |
| space | ignored inside `run` |

| `run` helper | Purpose |
|---|---|
| `cold`, `hot` | test sources |
| `expectObservable` | expected events |
| `expectSubscriptions` | expected subscriptions |
| `flush` | run what is queued before the callback ends |
| `time` | milliseconds of a diagram |
| `animate` | frames for `animationFrames` |

A parenthesised group advances time by as many frames as it has characters, parentheses included.

> ⚠️ Check: The `s` and `m` units, `flush`, `time` and `animate` come from the guide; they were not run here.

## Pitfalls

- An assertion in `subscribe` of an async stream without waiting gives a test that always passes.
- With an empty comparison function (`() => {}`) a marble test checks nothing.
- `100ms` without surrounding spaces is not read as intended.
- Outside `run` a `TestScheduler` uses 10 ms per frame and different rules.
- `scheduler.run` does not wait for promises or an `await` in the callback.
- A mutable counter shared between tests makes them order-dependent.
- Overly detailed diagrams break on any operator swap: test behaviour.

> ⚠️ Check: These points follow from how `TestScheduler` works; they were not run separately here.

## Interview questions

<details><summary>1. Is `TestScheduler` needed for `from([1,2]).pipe(map(f))`?</summary>

No.

→ [basics](basics.en.md#a-synchronous-stream)

</details>

<details><summary>2. Does the test wait a real hour?</summary>

No, time is virtual.

→ [basics](basics.en.md#virtual-time)

</details>

<details><summary>3. What does `|` mean?</summary>

Completion.

→ [basics](basics.en.md#a-first-marble-diagram)

</details>

<details><summary>4. How long is `-` inside `run`?</summary>

One millisecond.

→ [basics](basics.en.md#time-in-milliseconds)

</details>

<details><summary>5. How is an error written?</summary>

`#`.

→ [advanced](advanced.en.md#errors)

</details>

<details><summary>6. What does `expectSubscriptions` check?</summary>

When subscribing and unsubscribing happened.

→ [advanced](advanced.en.md#asserting-subscriptions)

</details>

<details><summary>7. What does `^` mean in `hot`?</summary>

The test's subscription moment.

→ [advanced](advanced.en.md#a-hot-source)

</details>

<details><summary>8. How to test an endless stream?</summary>

Give an unsubscription diagram.

→ [advanced](advanced.en.md#an-endless-stream)

</details>

<details><summary>9. Why did the promise not resolve inside `run`?</summary>

Microtasks are not virtualised.

→ [expert](expert.en.md#promises-and-virtual-time)

</details>

<details><summary>10. What do spaces in a diagram mean?</summary>

Nothing.

→ [expert](expert.en.md#parsing-a-diagram)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

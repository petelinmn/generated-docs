---
title: "09 · Testing streams: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 09 · Testing streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Streams with time](../04-time-operators/basics.en.md) and [retries](../08-error-handling/basics.en.md) are hard to check with an ordinary test: it would wait real seconds and be unstable. By the end of the module the reader can:

- check synchronous streams and a result through `firstValueFrom`/`lastValueFrom`;
- run code with timers in virtual time (`TestScheduler.run`);
- read and write marble diagrams for values, hot and cold sources and subscriptions.

## The model: film instead of a clock

A marble diagram is a storyboard of a stream: a string of characters where each frame is one millisecond of virtual time. `TestScheduler` replaces the clock: timers "fire" instantly when the scheduler rewinds the film so a test for an hour of waiting takes milliseconds and always gives the same result. The expected result is also written as a diagram and the scheduler compares the frames.

```mermaid
flowchart LR
  I["input marble: hot('a-b 30ms c')"] --> U["code under test"]
  A["stub API: cold('---r|')"] --> U
  U --> E["expectObservable(...).toBe('- 24ms a 30ms b')"]
  E --> C["compare frame by frame"]
```

## A synchronous stream

```ts
import assert from 'node:assert/strict';
import { from, map, toArray } from 'rxjs';

// A synchronous stream needs no scheduler: collect and compare.
const result: number[][] = [];
from([1, 2, 3])
  .pipe(
    map((x) => x * 10),
    toArray(),
  )
  .subscribe((v) => result.push(v));

assert.deepStrictEqual(result, [[10, 20, 30]]);
console.log('passed');
```

```text
passed
```

## Through promises

```ts
import assert from 'node:assert/strict';
import { delay, firstValueFrom, lastValueFrom, of, toArray } from 'rxjs';

assert.equal(await firstValueFrom(of('a', 'b')), 'a');
assert.deepStrictEqual(await lastValueFrom(of(1, 2).pipe(delay(10), toArray())), [1, 2]);
console.log('passed');
```

```text
passed
```

The test must wait for the result: an assertion inside `subscribe` of an async stream without waiting may never run.

## Virtual time

```ts
import { delay, of } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const started = performance.now();

scheduler.run(() => {
  of('done')
    .pipe(delay(60 * 60 * 1000)) // one hour
    .subscribe((v) => console.log(v, 'at virtual', scheduler.now(), 'ms'));
});

console.log('real time under a second:', performance.now() - started < 1000);
```

```text
done at virtual 3600000 ms
real time under a second: true
```

## A first marble diagram

```ts
import assert from 'node:assert/strict';
import { filter, map } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const source$ = cold('-a-b-c|', { a: 1, b: 2, c: 3 });
  const result$ = source$.pipe(
    filter((x) => x % 2 === 1),
    map((x) => x * 10),
  );

  expectObservable(result$).toBe('-a---c|', { a: 10, c: 30 });
});
console.log('passed');
```

```text
passed
```

`-` is one frame (1 ms), a letter is a value, `|` is completion. `TestScheduler` receives a comparison function: in a project this is your framework's `expect(actual).toEqual(expected)`.

## Time in milliseconds

```ts
import assert from 'node:assert/strict';
import { debounceTime } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const input$ = cold('a-b-c 100ms |');
  const output$ = input$.pipe(debounceTime(10));

  expectObservable(output$).toBe('14ms c 90ms |');
});
console.log('passed');
```

```text
passed
```

`100ms` advances 100 frames; a value character also takes one frame.

## A scenario: testing a search box

The `search` function is tested: input goes through `debounceTime`, `distinctUntilChanged` and `switchMap` to the API. The API is passed as a parameter so the test replaces it with a stub stream and the time is virtual. Two things are checked: results over time and cancellation of a stale request.

```ts
import assert from 'node:assert/strict';
import { Observable, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

// The code under test: search-as-you-type. The API is a parameter, so a test can replace it.
function search(input$: Observable<string>, api: (q: string) => Observable<string>) {
  return input$.pipe(debounceTime(20), distinctUntilChanged(), switchMap(api));
}

function makeScheduler() {
  return new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));
}

// Test 1: a pause of 20 ms after "b" triggers one request; the answer takes 3 frames
makeScheduler().run(({ hot, cold, expectObservable }) => {
  const input$ = hot('a-b 30ms c', { a: 'a', b: 'ab', c: 'abc' });
  const api = (q: string) => cold('---r|', { r: `results for ${q}` });

  expectObservable(search(input$, api)).toBe('- 24ms a 30ms b', {
    a: 'results for ab',
    b: 'results for abc',
  });
});
console.log('test 1 passed');

// Test 2: a new query cancels the previous request (switchMap)
makeScheduler().run(({ hot, cold, expectObservable, expectSubscriptions }) => {
  const input$ = hot('a 25ms b', { a: 'a', b: 'ab' });
  const slow = cold('50ms r|', { r: 'late' });          // would answer 50 ms after the request
  const api = (q: string) => (q === 'a' ? slow : cold('r|', { r: 'fast' }));

  expectObservable(search(input$, api)).toBe('- 45ms r', { r: 'fast' });
  expectSubscriptions(slow.subscriptions).toBe('20ms ^ 25ms !');   // unsubscribed when "ab" arrived
});
console.log('test 2 passed');

// Test 3: a wrong expectation is reported as an AssertionError
try {
  makeScheduler().run(({ cold, expectObservable }) => {
    expectObservable(cold('-a|', { a: 1 })).toBe('-b|', { b: 2 });
  });
} catch (error) {
  console.log('test 3 failed as expected:', (error as Error).name);
}
```

```text
test 1 passed
test 2 passed
test 3 failed as expected: AssertionError
```

### Walkthrough

- A marble diagram records a stream as a string: `-` is one frame (1 ms), a letter is a value, `|` is completion, `Nms` skips N frames, `^` and `!` are subscribe and unsubscribe. `hot` sets a hot source (events go independently of subscription) and `cold` a cold one (starts on subscription).
- Test 1: `ab` is debounced until frame 22, the stub answer takes 3 more frames and appears at frame 25; `abc` arrives at frame 33 and its answer at 56. The clock spends no real time.
- Test 2: `expectSubscriptions` checks that the slow request was subscribed at frame 20 and unsubscribed at frame 46 when new input arrived: this is the cancellation in `switchMap`. The real answer `late` did not appear in the result.
- Test 3 shows that a wrong expectation gives an `AssertionError` with per-frame differences: the comparison function is passed to the `TestScheduler` constructor and in a project it is `expect(actual).toEqual(expected)` of your framework.
- The dependency (the API) is taken as a parameter: without it the code cannot be tested without a network.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a finite synchronous stream | `toArray` and comparing the array | `TestScheduler` (excessive) |
| one result of an async stream | `await firstValueFrom` / `lastValueFrom` | `subscribe` without waiting |
| time operators (`debounceTime`, `delay`, `retry` with a delay) | `TestScheduler.run` and diagrams | real `setTimeout` and `sleep` |
| checking cancellation and the number of subscriptions | `expectSubscriptions` | a flag in a side effect |
| an end-to-end check in a browser | E2E tools | diagrams |

Comparison with analogues: A unit test with marble diagrams is fast, deterministic and checks **time**; a test with `await` checks only the outcome. Fake timers (`jest.useFakeTimers`) replace the clock globally but know nothing of subscriptions and give no diagrams. `Promise` code is usually tested with `await` ([JavaScript testing](../../../javascript/modules/15-testing/basics.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens in test 1 if `debounceTime(20)` is replaced with `debounceTime(5)`?
2. How to change test 2 to check that the slow request is NOT cancelled?
3. Why does `search` take `api` as a parameter?

<details>
<summary>Answers</summary>

1. Debouncing fires earlier: `a` and `ab` pass separately, results shift and the expected diagram no longer matches so the test reports per-frame differences.
2. Replace `switchMap` with `mergeMap` in `search` and expect both values (`late` and `fast`); the subscription to `slow` does not end at frame 46.
3. To substitute a stub: the test must not go to the network or depend on server speed.

</details>

## Summary

- A finite synchronous stream is checked with `toArray`; an asynchronous one with `await firstValueFrom` or `lastValueFrom`.
- `TestScheduler.run` executes timers in virtual time: fast and deterministic.
- A marble diagram: `-` a frame, a letter a value, `|` completion, `#` an error, `Nms` a skip, `^`/`!` subscribe and unsubscribe.
- `hot` is a hot source and `cold` a cold one; `expectObservable` and `expectSubscriptions` check values and subscriptions.
- Dependencies are passed as parameters so they can be replaced with stubs.

**Next:** how to control where and when values are executed (schedulers) — in [module 10](../10-schedulers/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

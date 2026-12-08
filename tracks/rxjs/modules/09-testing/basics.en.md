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
updated: 2026-12-08
---

# 09 · Testing streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Simple assertions and first marble tests.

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

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

---
title: "09 · Testing streams: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 09 · Testing streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Errors, subscriptions and testable design.

## Errors

```ts
import assert from 'node:assert/strict';
import { catchError, map } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const failing$ = cold('-a-#', { a: 'ok' }, new Error('boom'));

  expectObservable(failing$).toBe('-a-#', { a: 'ok' }, new Error('boom'));
  expectObservable(failing$.pipe(catchError((e: Error) => cold('(x|)', { x: e.message })))).toBe('-a-(x|)', {
    a: 'ok',
    x: 'boom',
  });
});
console.log('passed');
```

```text
passed
```

Parentheses group events of one frame.

## Asserting subscriptions

```ts
import assert from 'node:assert/strict';
import { switchMap } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ hot, cold, expectObservable, expectSubscriptions }) => {
  const outer$ = hot('-a---b----|');
  const first$ = cold(' --x--x--x|');
  const second$ = cold('     --y|');

  const result$ = outer$.pipe(switchMap((v) => (v === 'a' ? first$ : second$)));

  expectObservable(result$).toBe('---x---y--|');
  expectSubscriptions(first$.subscriptions).toBe('-^---!');
  expectSubscriptions(second$.subscriptions).toBe('-----^--!');
});
console.log('passed');
```

```text
passed
```

`^` is a subscription, `!` an unsubscription. This verifies that `switchMap` really cancelled the first stream.

## A hot source

```ts
import assert from 'node:assert/strict';
import { take } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ hot, expectObservable }) => {
  // ^ marks the moment of subscription; earlier values are missed.
  const source$ = hot('a-b-^-c-d-|');

  expectObservable(source$.pipe(take(2))).toBe('--c-(d|)');
});
console.log('passed');
```

```text
passed
```

## An endless stream

```ts
import assert from 'node:assert/strict';
import { interval, map } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ expectObservable }) => {
  const ticks$ = interval(10).pipe(map(String));

  // Unsubscribe an endless stream at frame 35.
  expectObservable(ticks$, '^ 34ms !').toBe('10ms a 9ms b 9ms c', { a: '0', b: '1', c: '2' });
});
console.log('passed');
```

```text
passed
```

The second argument of `expectObservable` says when to unsubscribe.

## Replacing dependencies

```ts
import assert from 'node:assert/strict';
import { concatMap, delay, map, Observable, of, retry, defer, throwError, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

// The code under test takes its dependency as a parameter.
const withRetry = <T>(request: () => Observable<T>) =>
  defer(request).pipe(retry({ count: 2, delay: 1000 }));

scheduler.run(({ cold, expectObservable }) => {
  let call = 0;
  const request = () => (++call < 3 ? cold('-#') : cold('-(a|)'));

  expectObservable(withRetry(request)).toBe('2003ms (a|)');
});
console.log('passed');
```

```text
passed
```

Code that receives its sources as parameters is tested without network mocks: `cold` streams are passed in.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)

## Sources

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

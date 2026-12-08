---
title: "09 · Тестирование потоков: продвинутая теория"
lang: ru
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

# 09 · Тестирование потоков: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ошибки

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

Скобки группируют события одного кадра.

## Проверка подписок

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

`^` — подписка, `!` — отписка. Так проверяется, что `switchMap` действительно отменил первый поток.

## Горячий источник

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

## Бесконечный поток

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

Второй аргумент `expectObservable` задаёт, когда отписаться.

## Подмена зависимостей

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

Код, получающий источники параметрами, тестируется без заглушек сети: подставляются `cold`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

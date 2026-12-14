---
title: "09 · Тестирование потоков: базовая теория"
lang: ru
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

# 09 · Тестирование потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Простые проверки и первые marble-тесты.

## Синхронный поток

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

## Через промисы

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

Тест должен дождаться результата: проверка внутри `subscribe` у асинхронного потока без ожидания может не выполниться вовсе.

## Виртуальное время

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

## Первая marble-диаграмма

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

`-` — один кадр (1 мс), буква — значение, `|` — завершение. `TestScheduler` получает функцию сравнения: в проекте это `expect(actual).toEqual(expected)` вашего фреймворка.

## Время в миллисекундах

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

Запись `100ms` сдвигает на 100 кадров; сам символ значения тоже занимает кадр.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

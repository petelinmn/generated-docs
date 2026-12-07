---
title: "Упражнения: 09 · Тестирование потоков"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 09 · Тестирование потоков

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Тест фильтра

**Задача:** проверьте marble-тестом оператор, пропускающий строки длиной от 3.

**Ожидаемый результат:** `passed`.

<details><summary>Подсказка</summary>

`cold` с объектом значений.

</details>

<details><summary>Решение</summary>

```ts
import assert from 'node:assert/strict';
import { filter } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const source$ = cold('-a-b-c|', { a: 'rx', b: 'rxjs', c: 'map' });
  expectObservable(source$.pipe(filter((s) => s.length >= 3))).toBe('---b-c|', { b: 'rxjs', c: 'map' });
});
console.log('passed');
```

```text
passed
```

</details>

## 2. Тест поиска

**Задача:** `debounceTime(300)`, затем `switchMap` на переданный поиск: должен выполниться один запрос.

**Ожидаемый результат:** `queries: rxjs`.

<details><summary>Подсказка</summary>

Передайте поиск параметром и запоминайте аргументы.

</details>

<details><summary>Решение</summary>

```ts
import assert from 'node:assert/strict';
import { debounceTime, type Observable, switchMap } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const search = (input$: Observable<string>, api: (q: string) => Observable<string>) =>
  input$.pipe(debounceTime(300), switchMap(api));

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));
const queries: string[] = [];

scheduler.run(({ cold, hot, expectObservable }) => {
  const input$ = hot('a 99ms b', { a: 'rx', b: 'rxjs' });
  const api = (q: string) => {
    queries.push(q);
    return cold('10ms (r|)', { r: `found ${q}` });
  };

  expectObservable(search(input$, api)).toBe('410ms r', { r: 'found rxjs' });
});
console.log('queries:', queries.join(','));
```

```text
queries: rxjs
```

</details>

## 3. Тест ошибки

**Задача:** проверьте, что `retry(1)` дважды подписывается и отдаёт ошибку.

**Ожидаемый результат:** `passed`.

<details><summary>Подсказка</summary>

`expectSubscriptions` покажет обе подписки.

</details>

<details><summary>Решение</summary>

```ts
import assert from 'node:assert/strict';
import { retry } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable, expectSubscriptions }) => {
  const failing$ = cold('--#');

  expectObservable(failing$.pipe(retry(1))).toBe('----#');
  expectSubscriptions(failing$.subscriptions).toBe(['^-!', '--^-!']);
});
console.log('passed');
```

```text
passed
```

</details>

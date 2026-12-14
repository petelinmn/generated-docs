---
title: "05 · Комбинирование потоков: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Комбинирование потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Слияние, последовательность и объединение последних значений.

## Как читать примеры

В примерах два потока: `letters$` отдаёт A, B, C в 100, 200, 300 мс; `numbers$` — 1 и 2 в 150 и 350 мс.

## merge и concat

```ts
import { concat, merge, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  merge(letters$, numbers$).subscribe(show('merge'));
  concat(letters$, numbers$).subscribe(show('concat'));
});
```

```text
 100 merge "A"
 100 concat "A"
 150 merge 1
 200 merge "B"
 200 concat "B"
 300 merge "C"
 300 concat "C"
 350 merge 2
 350 merge complete
 450 concat 1
 650 concat 2
 650 concat complete
```

`concat` подписывается на второй поток только после завершения первого, поэтому расписание `numbers$` отсчитывается заново.

## combineLatest

```ts
import { combineLatest, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  combineLatest([letters$, numbers$]).subscribe(show('latest'));
});
```

```text
 150 latest ["A",1]
 200 latest ["B",1]
 300 latest ["C",1]
 350 latest ["C",2]
 350 latest complete
```

Значение A не дало результата: от `numbers$` ещё ничего не было.

## forkJoin

```ts
import { delay, forkJoin, of } from 'rxjs';

const user$ = of({ name: 'Ann' }).pipe(delay(20));
const orders$ = of(1, 2, 3).pipe(delay(10)); // only the last value is kept

forkJoin({ user: user$, lastOrder: orders$ }).subscribe({
  next: (result) => console.log(JSON.stringify(result)),
  complete: () => console.log('complete'),
});
```

```text
{"user":{"name":"Ann"},"lastOrder":3}
complete
```

`forkJoin` похож на `Promise.all`: берёт последнее значение каждого после завершения.

## zip, withLatestFrom, race

```ts
import { zip, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  zip(letters$, numbers$).subscribe(show('zip'));
});
```

```text
 150 zip ["A",1]
 350 zip ["B",2]
 350 zip complete
```

```ts
import { withLatestFrom, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  letters$.pipe(withLatestFrom(numbers$)).subscribe(show('letters drive'));
  numbers$.pipe(withLatestFrom(letters$)).subscribe(show('numbers drive'));
});
```

```text
 150 numbers drive [1,"A"]
 200 letters drive ["B",1]
 300 letters drive ["C",1]
 300 letters drive complete
 350 numbers drive [2,"C"]
 350 numbers drive complete
```

```ts
import { race, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  race(numbers$, letters$).subscribe(show('race'));
});
```

```text
 100 race "A"
 200 race "B"
 300 race "C"
 300 race complete
```

`race` выбирает поток, первым приславший уведомление, и отписывается от остальных.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Базовые операторы](../../modules/03-basic-operators/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [combineLatest](https://rxjs.dev/api/index/function/combineLatest)
- [forkJoin](https://rxjs.dev/api/index/function/forkJoin)
- [merge](https://rxjs.dev/api/index/function/merge)
- [concat](https://rxjs.dev/api/index/function/concat)
- [withLatestFrom](https://rxjs.dev/api/operators/withLatestFrom)
- [zip](https://rxjs.dev/api/index/function/zip)
- [race](https://rxjs.dev/api/index/function/race)

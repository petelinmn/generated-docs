---
title: "02 · Создание потоков: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Создание потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Значения, события и таймеры.

## of и from

```ts
import { from, of } from 'rxjs';

const show = (label: string) => (value: unknown) => console.log(label, value);

of(1, 2, 3).subscribe(show('of'));
of([1, 2, 3]).subscribe(show('of(array)')); // the array is one value
from([1, 2, 3]).subscribe(show('from'));
from('hi').subscribe(show('from(string)'));
from(new Map([['a', 1]])).subscribe(show('from(map)'));
```

```text
of 1
of 2
of 3
of(array) [ 1, 2, 3 ]
from 1
from 2
from 3
from(string) h
from(string) i
from(map) [ 'a', 1 ]
```

## Промисы и асинхронные генераторы

```ts
import { from } from 'rxjs';

async function* pages() {
  yield 'page 1';
  yield 'page 2';
}

from(Promise.resolve('resolved')).subscribe((v) => console.log(v));
from(pages()).subscribe({
  next: (v) => console.log(v),
  complete: () => console.log('no more pages'),
});
console.log('subscribed');
```

```text
subscribed
resolved
page 1
page 2
no more pages
```

## События

```ts
import { fromEvent } from 'rxjs';
import { EventEmitter } from 'node:events';

const button = new EventTarget(); // a DOM element works the same way
const clicks$ = fromEvent(button, 'click');

button.dispatchEvent(new Event('click')); // before subscribe: lost
const subscription = clicks$.subscribe((e) => console.log('event', e.type));
button.dispatchEvent(new Event('click'));
subscription.unsubscribe(); // removes the listener
button.dispatchEvent(new Event('click'));

const emitter = new EventEmitter();
const data$ = fromEvent(emitter, 'data');
const s = data$.subscribe((v) => console.log('emitter', v));
console.log(emitter.listenerCount('data'));
emitter.emit('data', 42);
s.unsubscribe();
console.log(emitter.listenerCount('data'));
```

```text
event click
1
emitter 42
0
```

События, случившиеся без подписчиков, не сохраняются: это горячий (hot) источник.

## Таймеры

Операторы со временем удобно проверять в виртуальном времени `TestScheduler`: часы идут мгновенно.

```ts
import { interval, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (name: string) => ({
    next: (v: number) => console.log(`${scheduler.now()}ms ${name} ${v}`),
    complete: () => console.log(`${scheduler.now()}ms ${name} complete`),
  });
  interval(100).pipe(take(3)).subscribe(log('interval'));
  timer(50).subscribe(log('timer'));
  timer(0, 150).pipe(take(2)).subscribe(log('timer(0,150)'));
});
```

```text
0ms timer(0,150) 0
50ms timer 0
50ms timer complete
100ms interval 0
150ms timer(0,150) 1
150ms timer(0,150) complete
200ms interval 1
300ms interval 2
300ms interval complete
```

`interval(p)` отдаёт первое значение через `p`, `timer(d, p)` — через `d`, дальше каждые `p`.

## EMPTY, NEVER, throwError, range

```ts
import { EMPTY, NEVER, range, throwError } from 'rxjs';

const watch = (name: string) => ({
  next: (v: unknown) => console.log(name, 'next', v),
  error: (e: Error) => console.log(name, 'error', e.message),
  complete: () => console.log(name, 'complete'),
});

EMPTY.subscribe(watch('EMPTY'));
NEVER.subscribe(watch('NEVER')); // silence
throwError(() => new Error('bad')).subscribe(watch('throwError'));
range(5, 3).subscribe(watch('range'));
```

```text
EMPTY complete
throwError error bad
range next 5
range next 6
range next 7
range complete
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [DOM и события в браузере](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [Итераторы и генераторы в JavaScript](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)

## Источники

- [from](https://rxjs.dev/api/index/function/from)
- [fromEvent](https://rxjs.dev/api/index/function/fromEvent)
- [defer](https://rxjs.dev/api/index/function/defer)
- [timer](https://rxjs.dev/api/index/function/timer)
- [fromFetch](https://rxjs.dev/api/fetch/fromFetch)
- [bindNodeCallback](https://rxjs.dev/api/index/function/bindNodeCallback)

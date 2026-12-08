---
title: "10 · Планировщики: продвинутая теория"
lang: ru
track: rxjs
kind: module
doc: advanced
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 10 · Планировщики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Где стоит observeOn

```ts
import { asyncScheduler, observeOn, of, tap } from 'rxjs';

of(1, 2)
  .pipe(
    tap((v) => console.log('above', v)), // still synchronous
    observeOn(asyncScheduler),
    tap((v) => console.log('below', v)), // moved to the scheduler
  )
  .subscribe();
console.log('subscribe returned');
```

```text
above 1
above 2
subscribe returned
below 1
below 2
```

`observeOn` действует только ниже себя. `subscribeOn` влияет на подписку целиком, где бы ни стоял.

## Отмена задачи

```ts
import { asyncScheduler } from 'rxjs';

const task = asyncScheduler.schedule(() => console.log('never'), 10);
task.unsubscribe();
console.log('closed:', task.closed);
```

```text
closed: true
```

## Самопланирование

```ts
import { asyncScheduler, interval, take, timer } from 'rxjs';

asyncScheduler.schedule(
  function (state) {
    console.log('tick', state);
    // An action reschedules itself and keeps a single timer.
    if (state! < 3) this.schedule(state! + 1, 5);
  },
  5,
  1,
);
```

```text
tick 1
tick 2
tick 3
```

## Передача планировщика

```ts
import { asyncScheduler, delay, of, type SchedulerLike, VirtualTimeScheduler } from 'rxjs';

// Accepting a scheduler makes time controllable in tests.
const reminder = (scheduler: SchedulerLike = asyncScheduler) => of('stand up').pipe(delay(3_600_000, scheduler));

const virtual = new VirtualTimeScheduler();
reminder(virtual).subscribe((v) => console.log(v, 'at', virtual.now()));
virtual.flush();
```

```text
stand up at 3600000
```

## Кадры анимации

```ts
import { animationFrames, map, takeWhile, endWith } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});

scheduler.run(({ animate }) => {
  animate('             ---x---x---x---x');
  animationFrames()
    .pipe(
      map(({ elapsed }) => elapsed / 8), // an 8 ms animation
      takeWhile((progress) => progress < 1),
      endWith(1),
    )
    .subscribe((p) => console.log(p));
});
```

```text
0.375
0.875
1
```

В Node нет `requestAnimationFrame`, поэтому кадры здесь задаёт `animate` из `TestScheduler`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Тестирование потоков](../../modules/09-testing/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)

## Источники

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)

---
title: "10 · Планировщики: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 10 · Планировщики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 09](../09-testing/basics.ru.md) время подменялось виртуальным планировщиком. В обычной работе RxJS решает, **когда** выполняется код подписки и доставка значений. К концу модуля читатель умеет:

- объяснить, что поток по умолчанию синхронен и не создаёт асинхронности сам (как в [модуле 01](../01-observables-and-subscriptions/basics.ru.md));
- переносить доставку (`observeOn`) и запуск (`subscribeOn`) на другой планировщик;
- различать `queueScheduler`, `asapScheduler`, `asyncScheduler` по тому, где значение окажется в [цикле событий](../../../javascript/modules/13-event-loop-and-concurrency/basics.ru.md).

## Модель: очереди у касс

В JavaScript есть несколько очередей: текущий код, очередь микрозадач (колбэки `Promise`) и очередь макрозадач (таймеры, события). **Планировщик** (scheduler) — выбор очереди, в которую встанет значение. `queue` — текущая очередь (синхронно), `asap` — очередь микрозадач (сразу после текущего кода), `async` — очередь таймеров (после микрозадач), `animationFrame` — перед перерисовкой в браузере. `observeOn` меняет планировщик **доставки** значений ниже по цепочке, `subscribeOn` — планировщик **запуска** производителя.

```mermaid
flowchart LR
  A["current code: queue"] --> B["microtasks: asap, Promise"]
  B --> C["macrotasks: async (timers)"]
  C --> D["browser: animationFrame"]
```

## Синхронно по умолчанию

```ts
import { of } from 'rxjs';

console.log('before');
of(1, 2).subscribe((v) => console.log(v));
console.log('after');
```

```text
before
1
2
after
```

## observeOn

```ts
import { asyncScheduler, observeOn, of } from 'rxjs';

console.log('before');
of(1, 2)
  .pipe(observeOn(asyncScheduler))
  .subscribe((v) => console.log(v));
console.log('after');
```

```text
before
after
1
2
```

## Четыре планировщика

```ts
import { asapScheduler, asyncScheduler, queueScheduler } from 'rxjs';

asyncScheduler.schedule(() => console.log('async (macrotask)'));
asapScheduler.schedule(() => console.log('asap (microtask)'));
Promise.resolve().then(() => console.log('promise (microtask)'));
queueScheduler.schedule(() => console.log('queue (synchronous)'));
console.log('end of script');
```

```text
queue (synchronous)
end of script
asap (microtask)
promise (microtask)
async (macrotask)
```

`queue` выполняется сразу, `asap` — после текущего кода среди микрозадач, `async` — таймером. Четвёртый, `animationFrame`, нужен для браузера.

## subscribeOn

```ts
import { asyncScheduler, Observable, subscribeOn, tap } from 'rxjs';

const source$ = new Observable<number>((subscriber) => {
  console.log('producer starts');
  subscriber.next(1);
  subscriber.complete();
});

console.log('before');
source$
  .pipe(
    subscribeOn(asyncScheduler),
    tap(() => console.log('value')),
  )
  .subscribe();
console.log('after');
```

```text
before
after
producer starts
value
```

## Планировщик у источника

```ts
import { asyncScheduler, merge, of, scheduled } from 'rxjs';

console.log('before');
scheduled(['a', 'b'], asyncScheduler).subscribe({ next: (v) => console.log(v), complete: () => console.log('done') });
console.log('after');
```

```text
before
after
a
b
done
```

## Сценарий: где окажется значение при разных планировщиках

Одно событие заказа проходит через одинаковый конвейер без планировщика и с каждым из трёх планировщиков. Рядом поставлены два маркера: колбэк `Promise` (микрозадача) и `setTimeout(…, 0)` (макрозадача), чтобы видеть положение значения относительно остального кода.

```ts
import { asapScheduler, asyncScheduler, observeOn, of, queueScheduler, type SchedulerLike } from 'rxjs';

// One order event goes through the same pipeline with different schedulers.
// The markers show where the value lands relative to the rest of the script.
function trace(label: string, scheduler?: SchedulerLike): Promise<void> {
  return new Promise((resolve) => {
    const log = (what: string) => console.log(`${label.padEnd(6)} ${what}`);
    const source$ = scheduler ? of('order #1').pipe(observeOn(scheduler)) : of('order #1');

    log('subscribe');
    source$.subscribe((v) => log(`  value: ${v}`));
    Promise.resolve().then(() => log('  (promise callback)'));
    setTimeout(() => { log('  (timer 0 ms)'); }, 0);
    log('subscribe returned');
    setTimeout(resolve, 30);            // the next scenario starts when this one is quiet
  });
}

await trace('sync');
await trace('queue', queueScheduler);
await trace('asap', asapScheduler);
await trace('async', asyncScheduler);
```

```text
sync   subscribe
sync     value: order #1
sync   subscribe returned
sync     (promise callback)
sync     (timer 0 ms)
queue  subscribe
queue    value: order #1
queue  subscribe returned
queue    (promise callback)
queue    (timer 0 ms)
asap   subscribe
asap   subscribe returned
asap     value: order #1
asap     (promise callback)
asap     (timer 0 ms)
async  subscribe
async  subscribe returned
async    (promise callback)
async    value: order #1
async    (timer 0 ms)
```

### Разбор

- Без планировщика и с `queueScheduler` значение приходит синхронно, внутри `subscribe`, до строки `subscribe returned`. `queue` отличается лишь тем, что откладывает вложенные задачи в очередь вместо рекурсии.
- `asapScheduler` отдаёт значение сразу после текущего кода, как микрозадачу: после `subscribe returned`, но до таймера. Он был запланирован раньше колбэка `Promise`, поэтому вышел первым.
- `asyncScheduler` использует таймер: значение приходит после микрозадач, в очереди таймеров, раньше таймера `0 мс` из сценария, потому что запланировано раньше него.
- Для браузера есть четвёртый, `animationFrameScheduler`: значение приходит перед следующей перерисовкой, как `requestAnimationFrame`.
- Дополнение: `subscribeOn(asyncScheduler)` переносит сам запуск производителя на таймер: значение приходит в том же месте (после колбэка `Promise`, до таймера), но работа производителя начинается позже, а не только доставка.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| значения не должны блокировать текущий код | `observeOn(asyncScheduler)` | синхронная цепочка |
| выполнить сразу после текущего кода, до таймеров | `asapScheduler` | `asyncScheduler` |
| анимация и перерисовка в браузере | `animationFrameScheduler` | `asyncScheduler` |
| отложить запуск тяжёлого производителя | `subscribeOn` | `observeOn` (источник всё равно запустится сразу) |
| тест времени без ожидания | `TestScheduler` ([модуль 09](../09-testing/basics.ru.md)) | реальный `asyncScheduler` |

Сравнение с аналогами: В большинстве кода планировщики не нужны: операторы времени (`delay`, `debounceTime`) и `fromEvent` уже асинхронны. Нужны они, чтобы отдать управление циклу событий при долгой синхронной обработке, привязать значения к кадрам анимации или тестировать время. Для тяжёлых вычислений они не помогают: код всё равно работает в одном потоке; нужны Web Workers или `worker_threads` ([JavaScript](../../../javascript/modules/13-event-loop-and-concurrency/basics.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Где окажется значение, если заменить `observeOn(asapScheduler)` на `observeOn(asyncScheduler)` и добавить колбэк `Promise` до подписки?
2. Чем `observeOn` отличается от `subscribeOn`?
3. Помогает ли `observeOn(asyncScheduler)` ускорить тяжёлые вычисления?

<details>
<summary>Ответы</summary>

1. Значение придёт после колбэка `Promise` (микрозадачи выполняются до таймеров), как в строке `async` вывода.
2. `observeOn` переносит доставку значений, идущих ниже по цепочке, а `subscribeOn` — момент запуска самого производителя при подписке.
3. Нет: значения доставляются позже, но на том же потоке; тяжёлая работа так же блокирует цикл. Нужны воркеры.

</details>

## Итоги

- Поток по умолчанию синхронен: значения приходят внутри `subscribe`.
- `observeOn` меняет планировщик доставки, `subscribeOn` — запуска производителя.
- `queue` — синхронно, `asap` — микрозадача, `async` — таймер, `animationFrame` — кадр браузера.
- Порядок: текущий код, микрозадачи (`asap`, `Promise`), макрозадачи (`async`, таймеры).
- Планировщики не дают параллелизма; для него нужны воркеры.

**Дальше:** как написать собственный оператор, который ведёт себя как встроенные, — в [модуле 11](../11-custom-operators/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Тестирование потоков](../../modules/09-testing/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)

## Источники

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)

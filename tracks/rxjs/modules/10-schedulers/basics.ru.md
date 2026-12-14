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
updated: 2026-12-08
---

# 10 · Планировщики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Синхронно по умолчанию и перенос выполнения.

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

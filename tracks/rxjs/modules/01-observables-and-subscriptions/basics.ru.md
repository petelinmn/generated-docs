---
title: "01 · Observable и подписки: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Observable и подписки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первые потоки и подписки.

## Observable и Observer

Функция в конструкторе — производитель: она получает `subscriber` и сообщает ему о значениях. Объект с `next`, `error` и `complete` — наблюдатель (observer).

```ts
import { Observable } from 'rxjs';

const numbers$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  subscriber.next(2);
  subscriber.complete();
  subscriber.next(3); // ignored: the stream has completed
});

numbers$.subscribe({
  next: (value) => console.log('next', value),
  error: (error) => console.log('error', error),
  complete: () => console.log('complete'),
});
```

```text
next 1
next 2
complete
```

Знак `$` в конце имени — соглашение для переменных с потоками.

## Ленивость

```ts
import { Observable } from 'rxjs';

let runs = 0;
const source$ = new Observable<number>((subscriber) => {
  runs += 1;
  console.log('producer starts, run', runs);
  subscriber.next(runs * 10);
});

console.log('declared');
source$.subscribe((v) => console.log('first got', v));
source$.subscribe((v) => console.log('second got', v));
```

```text
declared
producer starts, run 1
first got 10
producer starts, run 2
second got 20
```

Две подписки — два независимых выполнения. Такой поток называют холодным (cold).

## Синхронно или асинхронно

```ts
import { Observable, of } from 'rxjs';

console.log('before');
of('sync').subscribe((v) => console.log(v));
console.log('between');

new Observable<string>((subscriber) => {
  setTimeout(() => subscriber.next('async'), 10);
}).subscribe((v) => console.log(v));
console.log('after');
```

```text
before
sync
between
after
async
```

`Observable` сам по себе не делает код асинхронным: когда придёт значение, решает производитель.

## Ошибки

```ts
import { Observable } from 'rxjs';

const failing$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  throw new Error('source failed'); // becomes an error notification
});

failing$.subscribe({
  next: (v) => console.log('next', v),
  error: (e: Error) => console.log('error:', e.message),
  complete: () => console.log('never printed'),
});
```

```text
next 1
error: source failed
```

## Отписка

```ts
import { Observable } from 'rxjs';

const ticks$ = new Observable<number>((subscriber) => {
  let n = 0;
  const id = setInterval(() => subscriber.next(++n), 10);
  return () => {
    clearInterval(id); // without this the process would never exit
    console.log('timer cleared');
  };
});

const subscription = ticks$.subscribe((n) => {
  console.log('tick', n);
  if (n === 3) subscription.unsubscribe();
});
```

```text
tick 1
tick 2
tick 3
timer cleared
```

Функция, возвращённая производителем, вызывается при отписке.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Замыкания в JavaScript](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [RxJS: Observable](https://rxjs.dev/guide/observable)
- [RxJS: Observer](https://rxjs.dev/guide/observer)
- [RxJS: Subscription](https://rxjs.dev/guide/subscription)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
- [Deprecated subscribe arguments](https://rxjs.dev/deprecations/subscribe-arguments)
- [Deprecated toPromise](https://rxjs.dev/deprecations/to-promise)

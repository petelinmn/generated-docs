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
updated: 2026-12-24
---

# 01 · Observable и подписки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модуль открывает трек: с него начинается работа с потоками значений во времени. В [JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.ru.md) событие или результат запроса — это колбэк или `Promise`, который отдаёт одно значение один раз. Но пользовательский ввод, веб-сокет, таймер дают много значений за время. К концу модуля читатель умеет:

- создавать `Observable` и подписываться на него наблюдателем (observer);
- объяснять, что `Observable` ленив и холоден (каждая подписка запускает производителя заново);
- прекращать подписку и освобождать ресурсы возвращаемой функцией очистки;
- отличать синхронный и асинхронный источник и различать три вида уведомлений (`next`, `error`, `complete`).

## Модель: радиостанция и слушатели

`Observable` — описание «как получить значения», вроде расписания радиопередачи: пока никто не включил приёмник, ничего не звучит. **Подписка** (subscription) — включение приёмника: запускается производитель (producer), и каждый слушатель получает свою передачу с начала. **Наблюдатель** (observer) — объект с тремя обработчиками: `next` (новое значение), `error` (ошибка, конец потока) и `complete` (нормальный конец потока). После `error` или `complete` значений больше не будет. **Teardown** — функция, которую возвращает производитель: она вызывается при отписке или завершении и освобождает таймеры, сокеты, обработчики.

```mermaid
sequenceDiagram
  participant S as Subscriber
  participant O as Observable
  participant P as Producer
  S->>O: subscribe(observer)
  O->>P: run the producer function
  P-->>S: next(1)
  P-->>S: next(2)
  P-->>S: complete()
  Note over P,S: teardown runs on complete or unsubscribe
```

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

## Сценарий: отслеживание статуса заказа

Сервис опрашивает статус заказа таймером. Источник — `Observable`, каждый подписчик получает собственный таймер, а очистка (teardown) освобождает его. Здесь же сравнение с `Promise`.

```ts
import { Observable, Subscription } from 'rxjs';

// A producer for order status updates; each subscriber gets its own polling timer
function orderUpdates(orderId: number): Observable<string> {
  return new Observable<string>((subscriber) => {
    const statuses = ['created', 'paid', 'shipped', 'delivered'];
    let step = 0;
    console.log(`  [producer] polling started for order ${orderId}`);
    const id = setInterval(() => {
      subscriber.next(`order ${orderId}: ${statuses[step++]}`);
      if (step === statuses.length) subscriber.complete();
    }, 20);
    return () => {
      clearInterval(id);
      console.log(`  [teardown] polling stopped for order ${orderId}`);
    };
  });
}

// A Promise runs at once and only once; an Observable runs per subscription
const promise = new Promise<string>((resolve) => {
  console.log('promise executor runs immediately');
  resolve('done');
});
const updates$ = orderUpdates(7);
console.log('observable declared, nothing started yet');

const all = new Subscription();           // one handle to cancel several subscriptions

const watcher = updates$.subscribe({
  next: (s) => console.log('watcher:', s),
  complete: () => console.log('watcher: complete'),
});
all.add(watcher);

const impatient = updates$.subscribe((s) => {
  console.log('impatient:', s);
  if (s.endsWith('paid')) {
    console.log('impatient leaves');
    impatient.unsubscribe();             // teardown of this subscription only
  }
});
all.add(impatient);

setTimeout(() => {
  all.unsubscribe();                     // idempotent: finished subscriptions are already closed
  console.log('closed:', watcher.closed, impatient.closed);
}, 200);
```

```text
promise executor runs immediately
observable declared, nothing started yet
  [producer] polling started for order 7
  [producer] polling started for order 7
watcher: order 7: created
impatient: order 7: created
watcher: order 7: paid
impatient: order 7: paid
impatient leaves
  [teardown] polling stopped for order 7
watcher: order 7: shipped
watcher: order 7: delivered
watcher: complete
  [teardown] polling stopped for order 7
closed: true true
```

### Разбор

- Исполнитель `Promise` выполняется сразу при создании, до любой подписки, и один раз. Строка `[producer] polling started` появляется только при `subscribe`: `Observable` ленив, и каждая подписка запускает производителя заново, поэтому таймеров два.
- Подписки независимы: `impatient` ушёл после статуса `paid` и получил teardown (`polling stopped`), а `watcher` дошёл до `delivered` и `complete`; завершение тоже запускает очистку.
- `Subscription`, в который добавлены обе подписки, закрывает их одним вызовом `unsubscribe()`; повторная отмена ничего не ломает. Поэтому в Angular и React подписки собирают в один объект и закрывают при уничтожении компонента.
- Без возвращаемой функции очистки таймер остался бы жить после ухода подписчика: утечка и лишняя работа.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поток значений во времени (ввод, веб-сокет, таймер) | `Observable` | `Promise` (одно значение) |
| один асинхронный результат (запрос, чтение файла) | `Promise` + `async`/`await` ([JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.ru.md)) | `Observable` (избыточно) |
| события DOM без композиции | `addEventListener` | `fromEvent` |
| отмена, повторы, таймауты в цепочке событий | `Observable` с операторами | ручные таймеры |
| пошаговая выдача значений по запросу потребителя | асинхронный генератор (`for await`) | `Observable` |

Сравнение с аналогами: `Promise` стартует сразу, отдаёт одно значение и не отменяется; `Observable` стартует при подписке, отдаёт ноль или много значений и отменяется отпиской. Асинхронный итератор (`for await`) — «тянущая» модель: потребитель просит следующее значение, а у `Observable` значения «толкает» производитель. События DOM ближе всего к `Observable`, но без операторов. Подробнее — в [продвинутой теории](advanced.ru.md); `Observable` используется в [Angular](../../../angular/overview.ru.md).

## Попробуйте сами

1. Что выведет сценарий, если убрать `all.add(impatient)` и вызвать только `all.unsubscribe()`?
2. Что произойдёт, если из производителя не вернуть функцию очистки и вызвать `unsubscribe()`?
3. Будет ли выполнен `subscriber.next(3)` после `subscriber.complete()`?

<details>
<summary>Ответы</summary>

1. `impatient` уже отписался сам после `paid`, поэтому результат не изменится; `all.unsubscribe()` закроет только `watcher`, если тот ещё не завершился. Но если бы `impatient` не отписывался, он остался бы подписан и продолжал получать значения.
2. Подписчик перестанет получать значения, но таймер продолжит работать: утечка. Очистку нужно вернуть.
3. Нет: после `complete` значения игнорируются, как видно в первом примере (`next 3` не печатается).

</details>

## Итоги

- `Observable` — ленивое описание потока значений; работа начинается при `subscribe`.
- Три вида уведомлений: `next` (ноль и больше раз), `error` или `complete` (один раз, после чего поток закрыт).
- Каждая подписка запускает производителя заново (холодный поток).
- Функция, возвращаемая производителем, освобождает ресурсы при отписке или завершении.
- `Observable` не делает код асинхронным: момент доставки решает производитель.

**Дальше:** как создавать потоки из готовых значений, событий и таймеров без написания производителя вручную — в [модуле 02](../02-creation/basics.ru.md).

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

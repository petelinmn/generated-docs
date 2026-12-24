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
updated: 2026-12-24
---

# 02 · Создание потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 01](../01-observables-and-subscriptions/basics.ru.md) поток создавался вручную через `new Observable`. На практике источники уже есть: массивы, `Promise`, события, таймеры. Для них в RxJS есть функции создания. К концу модуля читатель умеет:

- создавать потоки из значений (`of`, `from`, `range`), событий (`fromEvent`) и таймеров (`interval`, `timer`);
- откладывать работу до подписки с помощью `defer` и не путать это с `from(promise)`;
- пользоваться `EMPTY`, `NEVER`, `throwError` как заготовками для тестов и ветвлений.

## Модель: фабрика потоков

Функции создания — «розетки» для разных источников: массив, `Promise`, DOM-событие превращаются в один и тот же интерфейс `Observable`, после чего с ними работают одинаковыми операторами. Важно различать **холодный** источник, который запускает работу при подписке (`of`, `from(массив)`, `interval`, `defer`), и **горячий**, который работает независимо от подписчиков (`fromEvent`, `Promise`): события, прошедшие без подписчика, теряются, а `Promise` уже выполняется к моменту создания.

```mermaid
flowchart LR
  V["values: of, from(array), range"] --> O[Observable]
  P["Promise, async generator: from"] --> O
  E["events: fromEvent"] --> O
  T["time: interval, timer"] --> O
  D["lazy factory: defer"] --> O
```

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

## Сценарий: запрос цены и события склада

Две типичные ловушки при создании потоков: `from(promise)` не откладывает работу, а `fromEvent` не помнит прошлых событий. Решения — `defer` и подписка до первого события.

```ts
import { defer, from, fromEvent, merge, map, take } from 'rxjs';
import { EventEmitter } from 'node:events';

let requests = 0;
async function fetchPrice(): Promise<number> {
  requests += 1;
  console.log(`  request #${requests} sent`);
  return 100 + requests;
}

// from(promise): the request is sent now, at creation
const eager$ = from(fetchPrice());
console.log('eager$ created, requests =', requests);

// defer: the request is sent on every subscription
const lazy$ = defer(() => fetchPrice());
console.log('lazy$ created, requests =', requests);

eager$.subscribe((p) => console.log('eager a:', p));
eager$.subscribe((p) => console.log('eager b:', p));
lazy$.subscribe((p) => console.log('lazy a:', p));
lazy$.subscribe((p) => console.log('lazy b:', p));

setTimeout(() => {
  console.log('requests in total:', requests);

  // fromEvent: wrap an event source; unsubscribe removes the listener
  const bus = new EventEmitter();
  const orders$ = fromEvent(bus, 'order').pipe(map((id) => `order ${id}`), take(2));
  const alerts$ = fromEvent(bus, 'alert');
  merge(orders$, alerts$).subscribe((v) => console.log('event:', v));
  bus.emit('order', 1);
  bus.emit('alert', 'low stock');
  bus.emit('order', 2);              // take(2) completes orders$ here
  bus.emit('order', 3);              // ignored: nobody listens to "order" any more
  console.log('listeners left:', bus.listenerCount('order'), bus.listenerCount('alert'));
}, 10);
```

```text
  request #1 sent
eager$ created, requests = 1
lazy$ created, requests = 1
  request #2 sent
  request #3 sent
eager a: 101
eager b: 101
lazy a: 102
lazy b: 103
requests in total: 3
event: order 1
event: low stock
event: order 2
listeners left: 0 1
```

### Разбор

- `Promise` уже запущен к моменту `from(fetchPrice())`: запрос №1 отправлен до подписки, а оба подписчика `eager$` получают одно и то же значение 101. Повторить запрос подпиской нельзя.
- `defer(() => fetchPrice())` вызывает фабрику при каждой подписке: два подписчика дают запросы №2 и №3, значения 102 и 103. Всего три запроса, а не четыре, как можно было бы ожидать.
- `fromEvent` навешивает слушатель при подписке и снимает при отписке: `take(2)` завершил поток заказов, и слушатель `order` исчез (`listeners left: 0 1`), а заказ №3 потерян. Событие без слушателей не сохраняется: источник «горячий».
- `merge` объединяет несколько потоков в один: подробнее — в [модуле 05](../05-combination/basics.ru.md).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| несколько известных значений | `of`, `from([...])` | `new Observable` вручную |
| обернуть `Promise` или асинхронный итератор | `from(...)` (или `defer`, если нужна ленивость) | `from(promise)`, когда запрос должен повторяться |
| обернуть DOM-событие или `EventEmitter` | `fromEvent` | ручной `addEventListener` без отписки |
| периодические тики, отложенное значение | `interval`, `timer` | `setInterval` вручную |
| пустой, «вечный» поток или поток-ошибка (тесты, ветви) | `EMPTY`, `NEVER`, `throwError` | `of()` без значений |

Сравнение с аналогами: `from(promise)` дешевле, но запрос уже отправлен и не повторяется; `defer(() => promise)` повторяет работу на каждую подписку. `fromEvent` избавляет от забытых `removeEventListener`, а `addEventListener` проще, если оператор не нужен. Для событий в ряде фреймворков есть собственные обёртки (например, [Angular](../../../angular/overview.ru.md) `output`/сигналы).

## Попробуйте сами

1. Сколько запросов будет в сценарии, если заменить `defer(() => fetchPrice())` на `from(fetchPrice())`?
2. Что выведет `of([1, 2, 3])` и чем отличается от `from([1, 2, 3])`?
3. Почему `NEVER.subscribe(...)` ничего не выводит и когда это полезно?

<details>
<summary>Ответы</summary>

1. Запрос сработает при создании, а подписки получат один результат: всего один запрос вместо двух на `lazy$`.
2. Одно значение — сам массив; `from` раскладывает его на три значения (1, 2, 3).
3. `NEVER` не выдаёт ни значений, ни `complete`; полезен в тестах и как «заглушка», когда ветвь не должна завершаться.

</details>

## Итоги

- `of` отдаёт переданные значения, `from` разворачивает массив, строку, `Promise`, итератор.
- `from(promise)` не ленив: запрос уже отправлен; `defer` откладывает работу до подписки и повторяет её.
- `fromEvent` навешивает слушатель при подписке и снимает при отписке; события без подписчиков теряются.
- `interval(p)` отдаёт первое значение через `p`, `timer(d, p)` — через `d`, затем каждые `p`.
- `EMPTY`, `NEVER` и `throwError` — заготовки для завершения, тишины и ошибки.

**Дальше:** как преобразовывать, фильтровать и накапливать значения потока операторами — в [модуле 03](../03-basic-operators/basics.ru.md).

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

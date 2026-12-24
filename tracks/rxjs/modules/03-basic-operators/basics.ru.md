---
title: "03 · Базовые операторы: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 03 · Базовые операторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Потоки из [модуля 02](../02-creation/basics.ru.md) нужно обрабатывать так же удобно, как массивы методами `map` и `filter` ([массивы JavaScript](../../../javascript/modules/07-arrays-and-collections/basics.ru.md)). К концу модуля читатель умеет:

- собирать конвейер из операторов в `pipe`;
- преобразовывать, фильтровать, накапливать (`map`, `filter`, `scan`, `reduce`) и ограничивать (`take`, `skip`, `first`, `last`, `takeUntil`) значения потока;
- отбрасывать повторы (`distinctUntilChanged`) и понимать, как ошибка внутри оператора попадает к подписчику.

## Модель: конвейер на заводе

Значение едет по ленте и на каждой станции его обрабатывает **оператор**: одна станция фильтрует, другая преобразует, третья считает. `pipe` соединяет станции в порядке записи и возвращает новый `Observable`; исходный поток не меняется. Значения идут по одному сквозь все операторы, промежуточные массивы не создаются. Оператор не выполняется, пока нет подписки: конвейер, как и исходный поток, ленив. Ошибка в операторе превращается в уведомление `error` и закрывает поток.

```mermaid
flowchart LR
  S[source] --> F["filter"]
  F --> M["map"]
  M --> A["scan"]
  A --> O["subscriber"]
```

## pipe, map, filter

```ts
import { filter, map, of } from 'rxjs';

const source$ = of(1, 2, 3, 4, 5);
const squaresOfOdd$ = source$.pipe(
  filter((x) => x % 2 === 1),
  map((x) => x * x),
);

squaresOfOdd$.subscribe((v) => console.log(v));
source$.subscribe((v) => console.log('source is unchanged:', v));
```

```text
1
9
25
source is unchanged: 1
source is unchanged: 2
source is unchanged: 3
source is unchanged: 4
source is unchanged: 5
```

## Как идут значения

```ts
import { filter, map, of, tap } from 'rxjs';

of(1, 2, 3)
  .pipe(
    tap((x) => console.log('in', x)),
    filter((x) => x !== 2),
    map((x) => x * 10),
    tap((x) => console.log('  out', x)),
  )
  .subscribe();
```

```text
in 1
  out 10
in 2
in 3
  out 30
```

В отличие от методов массива, здесь не создаётся промежуточных коллекций.

## scan и reduce

```ts
import { of, reduce, scan, toArray } from 'rxjs';

const payments$ = of(10, 25, 5);

payments$.pipe(scan((total, x) => total + x, 0)).subscribe((v) => console.log('scan', v));
payments$.pipe(reduce((total, x) => total + x, 0)).subscribe((v) => console.log('reduce', v));
payments$.pipe(toArray()).subscribe((v) => console.log('toArray', v));
```

```text
scan 10
scan 35
scan 40
reduce 40
toArray [ 10, 25, 5 ]
```

`reduce` и `toArray` ждут завершения: на бесконечном потоке они ничего не выдадут.

## take, skip, first, last

```ts
import { first, last, Observable, skip, take, takeLast, takeWhile } from 'rxjs';

const source$ = new Observable<number>((subscriber) => {
  for (const x of [1, 2, 3, 4, 1]) {
    if (subscriber.closed) return;
    subscriber.next(x);
  }
  subscriber.complete();
});
const show = (name: string) => (v: number) => console.log(name, v);

source$.pipe(take(2)).subscribe(show('take'));
source$.pipe(takeWhile((x) => x < 3)).subscribe(show('takeWhile'));
source$.pipe(takeWhile((x) => x < 3, true)).subscribe(show('takeWhile inclusive'));
source$.pipe(takeLast(2)).subscribe(show('takeLast'));
source$.pipe(skip(3)).subscribe(show('skip'));
source$.pipe(first((x) => x > 1)).subscribe(show('first'));
source$.pipe(last()).subscribe(show('last'));
```

```text
take 1
take 2
takeWhile 1
takeWhile 2
takeWhile inclusive 1
takeWhile inclusive 2
takeWhile inclusive 3
takeLast 4
takeLast 1
skip 4
skip 1
first 2
last 1
```

## Ошибки в операторах

```ts
import { map, of } from 'rxjs';

of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 2) throw new Error('cannot handle 2');
      return x;
    }),
  )
  .subscribe({
    next: (v) => console.log(v),
    error: (e: Error) => console.log('error:', e.message),
    complete: () => console.log('complete'),
  });
```

```text
1
error: cannot handle 2
```

## Сценарий: выручка по событиям заказов

События заказов проходят конвейер: оставить оплаченные, взять сумму, накопить итог. Дополнительно показаны `distinctUntilChanged` (отбрасывает подряд идущие повторы) и `takeUntil` (останавливает поток по сигналу другого потока).

```ts
import { distinctUntilChanged, filter, interval, map, scan, take, takeUntil, tap, timer, from } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

interface OrderEvent { id: number; status: 'new' | 'paid' | 'cancelled'; amount: number }

const events: OrderEvent[] = [
  { id: 1, status: 'new', amount: 40 },
  { id: 1, status: 'paid', amount: 40 },
  { id: 2, status: 'paid', amount: 25 },
  { id: 3, status: 'cancelled', amount: 10 },
  { id: 4, status: 'paid', amount: 5 },
];

// Revenue pipeline: keep paid orders, take the amount, keep a running total
from(events)
  .pipe(
    filter((e) => e.status === 'paid'),
    map((e) => e.amount),
    scan((total, amount) => total + amount, 0),
  )
  .subscribe((total) => console.log('revenue so far:', total));

// distinctUntilChanged: report only changes of the status
from(['new', 'new', 'paid', 'paid', 'new'])
  .pipe(distinctUntilChanged())
  .subscribe((s) => console.log('status changed to', s));

// takeUntil: stop a ticker when a signal stream emits (virtual time makes it repeatable)
new TestScheduler(() => {}).run(() => {
  interval(10)
    .pipe(
      takeUntil(timer(35)),
      tap({ complete: () => console.log('ticker stopped by the signal') }),
    )
    .subscribe((n) => console.log('tick', n));
});
```

```text
revenue so far: 40
revenue so far: 65
revenue so far: 70
status changed to new
status changed to paid
status changed to new
tick 0
tick 1
tick 2
ticker stopped by the signal
```

### Разбор

- Из пяти событий оплаченных три (`40`, `25`, `5`), поэтому `scan` выдаёт три нарастающих итога. В отличие от `reduce`, он выдаёт итог после каждого значения, а не только в конце.
- Порядок операторов важен: `filter` стоит до `map`, и в `map` попадают только оплаченные; перестановка изменила бы итог.
- `distinctUntilChanged` сравнивает значение с предыдущим: второй `new` и второй `paid` отброшены, а возврат к `new` в конце пропущен как изменение.
- `takeUntil(timer(35))` завершает тикер на отметке 35 мс виртуального времени: успевают три тика (10, 20, 30). Операторы не трогают исходные потоки: каждый `pipe` создаёт новый поток.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| преобразовать или отфильтровать значения потока | `map`, `filter` | ручной `if` в `subscribe` |
| нарастающий итог по событиям | `scan` | внешняя переменная-счётчик |
| итог по завершении конечного потока | `reduce`, `toArray` | `scan` (выдаёт промежуточные значения) |
| первые `n` значений, остановка по условию или сигналу | `take`, `takeWhile`, `takeUntil` | ручная отписка в `next` |
| подавить подряд идущие повторы | `distinctUntilChanged` | сравнение в `subscribe` |
| обработка готового конечного набора | методы массивов ([JavaScript](../../../javascript/modules/07-arrays-and-collections/basics.ru.md)) | `Observable` (избыточно) |

Сравнение с аналогами: Операторы RxJS повторяют методы массивов (`map`, `filter`, `reduce`), но работают над значениями, приходящими во времени, и ленивы; массив обрабатывается целиком сразу. Асинхронные итераторы тоже умеют `for await`, но не имеют готовых операторов времени и отмены. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выдаст сценарий, если поменять местами `filter` и `map` в первом конвейере (`map` берёт `e.amount`)?
2. Что выдаст `reduce` вместо `scan` на потоке `10, 25, 5` и почему?
3. Сколько тиков успеет пройти, если заменить `timer(35)` на `timer(30)`?

<details>
<summary>Ответы</summary>

1. Ошибка типов: после `map` значения становятся числами, у которых нет `status`. Порядок операторов важен.
2. Одно значение 40 в конце потока: `reduce` ждёт `complete`. На бесконечном потоке он не выдал бы ничего.
3. Два тика (10 и 20): тик в момент 30 совпадает с сигналом, и при совпадении во времени порядок определяется подпиской; не полагайтесь на такой случай.

</details>

## Итоги

- `pipe` соединяет операторы в конвейер и возвращает новый поток; исходный не меняется.
- `map` и `filter` преобразуют и отбирают значения, `scan` накапливает с промежуточными итогами, `reduce` — только итог на завершении.
- `take`, `takeWhile`, `takeUntil`, `first` ограничивают поток и завершают его.
- `distinctUntilChanged` отбрасывает подряд идущие повторы.
- Ошибка внутри оператора превращается в уведомление `error` и закрывает поток.

**Дальше:** как работать со временем: ждать паузы в событиях, ограничивать частоту, задерживать — в [модуле 04](../04-time-operators/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Массивы и коллекции в JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.ru.md)

## Источники

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)

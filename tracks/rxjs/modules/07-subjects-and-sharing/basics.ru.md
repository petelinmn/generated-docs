---
title: "07 · Subject и разделение потока: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 07 · Subject и разделение потока: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

До сих пор каждый подписчик запускал [производителя](../01-observables-and-subscriptions/basics.ru.md) заново: [операторы](../03-basic-operators/basics.ru.md) и [`switchMap`](../06-higher-order-mapping/basics.ru.md) не меняли этого, и запрос в потоке выполнялся бы столько раз, сколько подписчиков. Нужен способ раздать результат нескольким подписчикам. К концу модуля читатель умеет:

- различать холодные и горячие потоки;
- выбирать `Subject`, `BehaviorSubject`, `ReplaySubject`, `AsyncSubject` под задачу;
- делиться результатом (`share`, `shareReplay`) и скрывать запись в `Subject` через `asObservable()`.

## Модель: радиоканал и подкаст

**Холодный** поток — подкаст: каждый слушатель запускает запись с начала. **Горячий** — радиоэфир: передача идёт независимо от слушателей, а кто включился позже, пропустил начало. `Subject` — и наблюдатель, и поток: в него можно писать (`next`) и на него подписываться; он превращает один источник в «эфир» для многих. Виды различаются тем, что получает **поздний** подписчик: `Subject` — ничего из прошлого, `BehaviorSubject` — текущее значение, `ReplaySubject(n)` — последние `n`, `AsyncSubject` — последнее значение после `complete`.

```mermaid
flowchart LR
  P[producer] --> S["Subject / share"]
  S --> A[subscriber A]
  S --> B[subscriber B]
  S --> C["late subscriber C"]
```

## Холодный источник

```ts
import { Observable } from 'rxjs';

let runs = 0;
const cold$ = new Observable<number>((subscriber) => {
  runs += 1;
  console.log('producer runs', runs);
  subscriber.next(runs);
  subscriber.complete();
});

cold$.subscribe((v) => console.log('A', v));
cold$.subscribe((v) => console.log('B', v));
```

```text
producer runs 1
A 1
producer runs 2
B 2
```

Каждый подписчик получает собственный запуск. HTTP-запрос из такого потока выполнится дважды.

## Subject

```ts
import { Subject } from 'rxjs';

const subject = new Subject<number>();

subject.next(0); // nobody is listening yet
subject.subscribe((v) => console.log('A', v));
subject.next(1);
subject.subscribe((v) => console.log('B', v));
subject.next(2);
subject.complete();
subject.next(3); // ignored after complete
subject.subscribe({ complete: () => console.log('C: already complete') });
```

```text
A 1
A 2
B 2
C: already complete
```

`Subject` горячий: значения идут независимо от подписчиков, пропущенное не повторяется.

## BehaviorSubject

```ts
import { BehaviorSubject } from 'rxjs';

const theme$ = new BehaviorSubject('light'); // needs an initial value

theme$.subscribe((v) => console.log('A', v));
theme$.next('dark');
theme$.subscribe((v) => console.log('B', v)); // gets the current value at once
console.log('value:', theme$.value);
```

```text
A light
A dark
B dark
value: dark
```

## ReplaySubject и AsyncSubject

```ts
import { AsyncSubject, ReplaySubject } from 'rxjs';

const replay$ = new ReplaySubject<number>(2); // keeps the last two
const async$ = new AsyncSubject<number>(); // only the last one, on complete

for (const s of [replay$, async$]) [1, 2, 3].forEach((v) => s.next(v));

replay$.subscribe((v) => console.log('replay', v));
async$.subscribe((v) => console.log('async', v));
console.log('completing');
async$.complete();
```

```text
replay 2
replay 3
completing
async 3
```

## Инкапсуляция

```ts
import { BehaviorSubject, distinctUntilChanged, map, type Observable } from 'rxjs';

class CartStore {
  readonly #items = new BehaviorSubject<readonly string[]>([]);

  // Consumers can read but cannot call next().
  readonly items$: Observable<readonly string[]> = this.#items.asObservable();
  readonly count$ = this.items$.pipe(
    map((items) => items.length),
    distinctUntilChanged(),
  );

  add(item: string): void {
    this.#items.next([...this.#items.value, item]);
  }
}

const store = new CartStore();
store.count$.subscribe((n) => console.log('count', n));
store.add('tea');
store.add('jam');
```

```text
count 0
count 1
count 2
```

Наружу отдавайте `Observable`, а изменения — только через методы.

## Сценарий: корзина и общий запрос курсов

Две задачи, где нужно «раздать» значения нескольким подписчикам: состояние корзины, которое читают разные компоненты, и дорогой запрос курсов валют, который нельзя дублировать.

```ts
import { BehaviorSubject, Observable, defer, map, shareReplay, share, timer } from 'rxjs';

// 1. A shared state: the cart. Components read it, only the store writes it.
class CartStore {
  private readonly items = new BehaviorSubject<string[]>([]);
  readonly items$: Observable<string[]> = this.items.asObservable();   // no next() for outsiders
  readonly count$ = this.items$.pipe(map((list) => list.length));

  add(product: string) {
    this.items.next([...this.items.value, product]);
  }
}

const cart = new CartStore();
cart.add('book');
cart.count$.subscribe((n) => console.log('header badge:', n));        // gets the current value at once
cart.add('pen');
cart.count$.subscribe((n) => console.log('checkout page:', n));       // a late subscriber also gets the latest
cart.add('lamp');

// 2. An expensive request used by three components
let requests = 0;
const loadRates$ = defer(() => {
  requests += 1;
  console.log('  GET /rates, request', requests);
  return timer(10).pipe(map(() => ({ usd: 1, eur: 0.9 })));
});

loadRates$.subscribe();
loadRates$.subscribe();
setTimeout(() => {
  console.log('cold, two subscribers -> requests:', requests);

  requests = 0;
  const shared$ = loadRates$.pipe(shareReplay({ bufferSize: 1, refCount: true }));
  shared$.subscribe((r) => console.log('component A got', JSON.stringify(r)));
  shared$.subscribe((r) => console.log('component B got', JSON.stringify(r)));
  setTimeout(() => {
    shared$.subscribe((r) => console.log('late component C got', JSON.stringify(r)));
    console.log('shareReplay, three subscribers -> requests:', requests);
  }, 30);
}, 40);
```

```text
header badge: 1
header badge: 2
checkout page: 2
header badge: 3
checkout page: 3
  GET /rates, request 1
  GET /rates, request 2
cold, two subscribers -> requests: 2
  GET /rates, request 1
component A got {"usd":1,"eur":0.9}
component B got {"usd":1,"eur":0.9}
late component C got {"usd":1,"eur":0.9}
shareReplay, three subscribers -> requests: 1
```

### Разбор

- `BehaviorSubject` хранит текущее значение и отдаёт его каждому новому подписчику: бейдж в шапке сразу получил 1, а страница оплаты, подписавшаяся позже, — актуальные 2. Обычный `Subject` пропустил бы это значение.
- Наружу отдаётся `asObservable()`: у компонентов нет `next`, менять корзину можно только методом `add`. Так состояние не ломается снаружи.
- Холодный `loadRates$` с двумя подписчиками делает два запроса. `shareReplay({ bufferSize: 1, refCount: true })` запускает один запрос на всех и запоминает последний результат: подписчик C, пришедший позже, получил его без запроса. Итого один запрос вместо трёх.
- `refCount: true` закрывает источник, когда подписчиков не осталось; без него `shareReplay` держит подписку на источник бесконечно.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| состояние, которое читают многие, нужно текущее значение сразу | `BehaviorSubject` | `Subject` (поздний подписчик ничего не получит) |
| события для нескольких слушателей (шина сообщений) | `Subject` | `BehaviorSubject` |
| один запрос на нескольких подписчиков | `share`, `shareReplay` | отдельные подписки (много запросов) |
| подписчик должен получить последние `n` значений | `ReplaySubject(n)`, `shareReplay(n)` | `Subject` |
| современное состояние в Angular-компонентах | сигналы ([Angular](../../../angular/overview.ru.md)) | `BehaviorSubject` в каждом компоненте |

Сравнение с аналогами: `BehaviorSubject` как хранилище прост и достаточен для небольших приложений; сигналы Angular и библиотеки состояния (NgRx, Redux) добавляют структуру. `shareReplay` запоминает результат, а `share` — нет: поздний подписчик без повтора запустит источник заново. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что получит подписчик `Subject`, подписавшийся после трёх вызовов `next`?
2. Почему из хранилища наружу отдают `asObservable()`, а не сам `BehaviorSubject`?
3. Что произойдёт при `shareReplay(1)` без `refCount`, если подписчиков не осталось?

<details>
<summary>Ответы</summary>

1. Ничего из прошлого: `Subject` не хранит значений; только последующие `next`.
2. У `Observable` нет `next`: компоненты не смогут записать значение в обход методов хранилища.
3. Подписка на источник остаётся открытой и держит ресурсы (утечка), а последнее значение остаётся в буфере для следующих.

</details>

## Итоги

- Холодный поток запускает производителя для каждого подписчика, горячий работает независимо от них.
- `Subject` — и поток, и точка записи; `BehaviorSubject` хранит текущее значение, `ReplaySubject` — последние `n`, `AsyncSubject` — последнее при завершении.
- `share` раздаёт один запуск источника, `shareReplay` ещё и запоминает результат для поздних подписчиков.
- `refCount: true` отписывается от источника, когда не осталось подписчиков.
- Наружу отдают `asObservable()`, чтобы запись шла только через методы владельца.

**Дальше:** что делать, когда источник падает с ошибкой: перехватить, повторить, очистить ресурсы — в [модуле 08](../08-error-handling/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [Замыкания](../../../javascript/modules/10-closures-and-functional/overview.ru.md)

## Источники

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)

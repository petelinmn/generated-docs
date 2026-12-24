---
title: "06 · Операторы высшего порядка: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 06 · Операторы высшего порядка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 05](../05-combination/basics.ru.md) потоки объединялись, но заранее известные. Часто новый поток возникает из значения: ввод пользователя запускает запрос, клик запускает сохранение. Результат такого `map` — поток потоков, который нужно «разгладить». К концу модуля читатель умеет:

- объяснять, зачем нужно сглаживание (flattening) и что такое внутренний (inner) поток;
- выбирать из `mergeMap`, `switchMap`, `concatMap`, `exhaustMap` по тому, что делать с пересекающимися запросами;
- распознавать гонку запросов и устранять её.

## Модель: касса и очередь

Каждое значение внешнего потока — клиент, для которого открывается внутренний поток (запрос). Четыре стратегии отличаются тем, что делают, когда пришёл новый клиент, а прежний не закончен. `mergeMap` — открыть ещё одну кассу: обслуживаются все параллельно. `switchMap` — бросить предыдущего и обслужить нового. `concatMap` — поставить в очередь: по одному в порядке прихода. `exhaustMap` — не принимать новых, пока не закончен текущий.

```mermaid
flowchart LR
  O["outer values: 1, 2"] --> M{strategy}
  M -- mergeMap --> A["both run in parallel"]
  M -- switchMap --> B["1 cancelled, 2 runs"]
  M -- concatMap --> C["1, then 2"]
  M -- exhaustMap --> D["1 runs, 2 ignored"]
```

## Зачем разворачивать

```ts
import { map, of, switchMap } from 'rxjs';

const user$ = of({ id: 7 });
const orders = (userId: number) => of([`order of ${userId}`]);

// Mapping to an Observable gives a stream of streams.
user$.pipe(map((u) => orders(u.id))).subscribe((v) => console.log(typeof v.subscribe));

// A flattening operator subscribes to the inner stream for you.
user$.pipe(switchMap((u) => orders(u.id))).subscribe((v) => console.log(v.join()));
```

```text
function
order of 7
```

## mergeMap

Во всех четырёх примерах клики в 0, 100 и 500 мс, а запрос длится 300 мс.

```ts
import { map, merge, mergeMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(mergeMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
100 start 2
300 result 1
400 result 2
500 start 3
800 result 3
800 complete
```

## switchMap

```ts
import { map, merge, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(switchMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
100 start 2
400 result 2
500 start 3
800 result 3
800 complete
```

Результата 1 нет: клик 2 отменил первый запрос.

## concatMap

```ts
import { map, merge, concatMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(concatMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
300 result 1
300 start 2
600 result 2
600 start 3
900 result 3
900 complete
```

Второй запрос начался только после первого.

## exhaustMap

```ts
import { map, merge, exhaustMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(exhaustMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
300 result 1
500 start 3
800 result 3
800 complete
```

Клик 2 пропущен: первый запрос ещё выполнялся.

## Что можно вернуть

```ts
import { concatMap, of, toArray } from 'rxjs';

// The inner value may be an Observable, a promise or an array.
of(1, 2)
  .pipe(
    concatMap((x) => [x, x * 10]),
    concatMap((x) => Promise.resolve(x + 1)),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
2 11 3 21
```

## Сценарий: гонка запросов и кнопка «Сохранить»

Один и тот же приём, «для каждого значения запустить запрос», по-разному ведёт себя при пересечении запросов. Часть A — строка поиска с гонкой: ответ на «a» медленнее ответа на «ab». Часть B — кнопка сохранения с тремя нажатиями.

```ts
import { concatMap, exhaustMap, map, merge, mergeMap, switchMap, timer, Observable } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);
const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

scheduler.run(() => {
  // A. The race of requests in a search box: the answer for "a" is slow, for "ab" is fast
  const typing$ = merge(at(0, 'a'), at(100, 'ab'));
  const search = (q: string) => timer(q === 'a' ? 300 : 50).pipe(map(() => `results for "${q}"`));

  typing$.pipe(mergeMap(search)).subscribe((r) => console.log(now(), 'mergeMap    ', r));
  typing$.pipe(switchMap(search)).subscribe((r) => console.log(now(), 'switchMap   ', r));

  // B. Clicks on "save" at 0, 100 and 500 ms; every request takes 300 ms
  const clicks$ = merge(at(0, 1), at(100, 2), at(500, 3));
  const save = (id: number): Observable<string> => timer(300).pipe(map(() => `saved #${id}`));

  clicks$.pipe(concatMap(save)).subscribe((r) => console.log(now(), 'concatMap   ', r));
  clicks$.pipe(exhaustMap(save)).subscribe((r) => console.log(now(), 'exhaustMap  ', r));
});
```

```text
 150 mergeMap     results for "ab"
 150 switchMap    results for "ab"
 300 mergeMap     results for "a"
 300 concatMap    saved #1
 300 exhaustMap   saved #1
 600 concatMap    saved #2
 800 exhaustMap   saved #3
 900 concatMap    saved #3
```

### Разбор

- `mergeMap` запускает запросы параллельно и выдаёт ответы по мере готовности: ответ на устаревший «a» пришёл **после** ответа на «ab» (момент 300 против 150) и перезаписал бы экран устаревшими данными. Это классическая гонка.
- `switchMap` отписывается от предыдущего запроса при новом значении: ответ на «a» отброшен, остаётся только «ab». Стратегия для поиска по мере ввода и автодополнения.
- `concatMap` обрабатывает значения строго по очереди: сохранения выполнены по одному в порядке нажатий (моменты 300, 600, 900), ни одно не потеряно. Подходит, когда важен порядок и нельзя терять работу.
- `exhaustMap` игнорирует нажатия, пока выполняется текущий запрос: второе нажатие в момент 100 потеряно, третье в 500 сработало, когда первое уже завершилось. Подходит для кнопки «Отправить», чтобы не отправить форму дважды.

## Когда что использовать

| Сценарий | Подходит | Не подходит, лучше |
|---|---|---|
| поиск и автодополнение (важен последний запрос) | `switchMap` | `mergeMap` (гонка, устаревшие ответы) |
| сохранение, где нельзя терять и менять порядок | `concatMap` | `switchMap` (отменит запись) |
| отправка формы, кнопка «Оплатить» | `exhaustMap` | `mergeMap` (двойная отправка) |
| независимые запросы (загрузка миниатюр), порядок не важен | `mergeMap` (с ограничением параллелизма) | `concatMap` (медленно) |
| значение превращается в `Promise` или массив | любой из них (внутренний источник может быть `Promise`) | — |

Сравнение с аналогами: Вложенная подписка в `subscribe` решает ту же задачу, но не отменяет запросы и ведёт к утечкам; `await` в цикле — аналог `concatMap`; `Promise.all` — аналог `mergeMap` для известного набора. Отмена запроса при `switchMap` работает только если внутренний источник умеет отменяться (например, `fromFetch` прерывает HTTP-запрос). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выдаст часть B, если заменить `exhaustMap` на `switchMap`?
2. Как ограничить `mergeMap` пятью параллельными запросами?
3. Почему `map` с запросом внутри не заменяет `switchMap`?

<details>
<summary>Ответы</summary>

1. Первое сохранение будет отменено вторым нажатием (в момент 100), и `#1` пропадёт. Придут `#2` в момент 400 и `#3` в момент 800: каждый ответ через 300 мс после своего клика.
2. Вторым аргументом: `mergeMap(fn, 5)`; остальные значения ждут своей очереди.
3. `map` вернёт поток потоков, и подписчик получит `Observable`, а не результат; запрос тоже не стартует без подписки на внутренний поток.

</details>

## Итоги

- Сглаживание (flattening) подписывается на внутренний поток и выдаёт его значения во внешний.
- `switchMap` отменяет прежний запрос — выбор для поиска; `concatMap` сохраняет порядок; `exhaustMap` игнорирует новые, пока идёт текущий; `mergeMap` запускает всё параллельно.
- `mergeMap` на поиске даёт гонку: устаревший ответ может прийти последним.
- У `mergeMap` есть параметр числа параллельных внутренних потоков.
- Внутренним источником может быть `Observable`, `Promise`, массив или итератор.

**Дальше:** как раздать один результат нескольким подписчикам и не запускать запрос заново — в [модуле 07](../07-subjects-and-sharing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Комбинирование потоков](../../modules/05-combination/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [mergeMap](https://rxjs.dev/api/operators/mergeMap)
- [concatMap](https://rxjs.dev/api/operators/concatMap)
- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [groupBy](https://rxjs.dev/api/operators/groupBy)
- [expand](https://rxjs.dev/api/operators/expand)

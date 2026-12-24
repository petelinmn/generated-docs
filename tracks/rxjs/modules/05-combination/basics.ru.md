---
title: "05 · Комбинирование потоков: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 05 · Комбинирование потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Один поток редко решает задачу: страница собирается из нескольких запросов, результат зависит от нескольких фильтров. [Операторы](../03-basic-operators/basics.ru.md) и [время](../04-time-operators/basics.ru.md) из прошлых модулей работали с одним потоком. К концу модуля читатель умеет:

- объединять потоки в один (`merge`) или выстраивать их друг за другом (`concat`);
- комбинировать последние значения (`combineLatest`, `withLatestFrom`), пары по порядку (`zip`) и итог параллельных запросов (`forkJoin`);
- выбирать самый быстрый источник (`race`).

## Модель: слияние рек и сборка заказа

Операторы объединения отличаются тем, **когда** выдаётся результат. `merge` — слияние рек: значения идут по мере прихода. `concat` — очередь: второй поток начинается после завершения первого. `combineLatest` — табло: показывает последние значения каждого источника и обновляется при любом изменении. `zip` — пары «молния»: n-е значение с n-м. `forkJoin` — сборка заказа: ждёт, пока все источники завершатся, и выдаёт итог один раз. `withLatestFrom` — основной поток с подглядыванием в последнее значение побочного. `race` — гонка: побеждает первый, остальные отменяются.

```mermaid
flowchart TD
  A[merge: as values arrive] --> R[result]
  B[concat: one after another] --> R
  C[combineLatest: latest of each] --> R
  D[forkJoin: last of each at the end] --> R
  E[race: the first wins] --> R
```

## Как читать примеры

В примерах два потока: `letters$` отдаёт A, B, C в 100, 200, 300 мс; `numbers$` — 1 и 2 в 150 и 350 мс.

## merge и concat

```ts
import { concat, merge, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  merge(letters$, numbers$).subscribe(show('merge'));
  concat(letters$, numbers$).subscribe(show('concat'));
});
```

```text
 100 merge "A"
 100 concat "A"
 150 merge 1
 200 merge "B"
 200 concat "B"
 300 merge "C"
 300 concat "C"
 350 merge 2
 350 merge complete
 450 concat 1
 650 concat 2
 650 concat complete
```

`concat` подписывается на второй поток только после завершения первого, поэтому расписание `numbers$` отсчитывается заново.

## combineLatest

```ts
import { combineLatest, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  combineLatest([letters$, numbers$]).subscribe(show('latest'));
});
```

```text
 150 latest ["A",1]
 200 latest ["B",1]
 300 latest ["C",1]
 350 latest ["C",2]
 350 latest complete
```

Значение A не дало результата: от `numbers$` ещё ничего не было.

## forkJoin

```ts
import { delay, forkJoin, of } from 'rxjs';

const user$ = of({ name: 'Ann' }).pipe(delay(20));
const orders$ = of(1, 2, 3).pipe(delay(10)); // only the last value is kept

forkJoin({ user: user$, lastOrder: orders$ }).subscribe({
  next: (result) => console.log(JSON.stringify(result)),
  complete: () => console.log('complete'),
});
```

```text
{"user":{"name":"Ann"},"lastOrder":3}
complete
```

`forkJoin` похож на `Promise.all`: берёт последнее значение каждого после завершения.

## zip, withLatestFrom, race

```ts
import { zip, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  zip(letters$, numbers$).subscribe(show('zip'));
});
```

```text
 150 zip ["A",1]
 350 zip ["B",2]
 350 zip complete
```

```ts
import { withLatestFrom, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  letters$.pipe(withLatestFrom(numbers$)).subscribe(show('letters drive'));
  numbers$.pipe(withLatestFrom(letters$)).subscribe(show('numbers drive'));
});
```

```text
 150 numbers drive [1,"A"]
 200 letters drive ["B",1]
 300 letters drive ["C",1]
 300 letters drive complete
 350 numbers drive [2,"C"]
 350 numbers drive complete
```

```ts
import { race, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  race(numbers$, letters$).subscribe(show('race'));
});
```

```text
 100 race "A"
 200 race "B"
 300 race "C"
 300 race complete
```

`race` выбирает поток, первым приславший уведомление, и отписывается от остальных.

## Сценарий: страница магазина

Страница собирается из нескольких независимых источников: данные профиля, корзины и акций загружаются параллельно; список товаров зависит от двух фильтров; ответ берётся от кэша или сети, смотря кто быстрее. Время виртуальное.

```ts
import { combineLatest, forkJoin, map, merge, of, race, delay, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);
const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

scheduler.run(() => {
  // 1. forkJoin: load the page data in parallel, render when ALL parts are ready
  forkJoin({
    user: of('Ann').pipe(delay(120)),
    cart: of(3).pipe(delay(200)),
    offers: of('spring sale').pipe(delay(80)),
  }).subscribe((page) => console.log(now(), 'page ready ->', JSON.stringify(page)));

  // 2. combineLatest: a product list depends on two filters; recompute on any change
  const category$ = merge(at(0, 'books'), at(500, 'music'));
  const sort$ = merge(at(100, 'price'), at(300, 'rating'));
  combineLatest([category$, sort$]).subscribe(([c, s]) =>
    console.log(now(), 'query ->', `${c} sorted by ${s}`));

  // 3. race: take the answer of whoever is faster, the cache or the network
  const cache$ = at(30, 'from cache');
  const network$ = at(250, 'from network');
  race(network$, cache$).subscribe((v) => console.log(now(), 'data ->', v));
});
```

```text
  30 data -> from cache
 100 query -> books sorted by price
 200 page ready -> {"user":"Ann","cart":3,"offers":"spring sale"}
 300 query -> books sorted by rating
 500 query -> music sorted by rating
```

### Разбор

- `forkJoin` ждёт завершения всех источников и выдаёт объект с последним значением каждого: страница готова в момент 200 мс, когда пришла самая медленная часть (корзина). Как `Promise.all`, он завершается ошибкой, если упал любой из источников.
- `combineLatest` не выдаёт ничего, пока каждый источник не прислал хотя бы одно значение (первый запрос — в момент 100, после `price`), затем выдаёт новую комбинацию при каждом значении любого источника: `rating` в 300 и `music` в 500 дали новые запросы.
- `race` подписывается на оба потока, первым ответил кэш (30 мс): остальные отписаны, и сетевой ответ не придёт.
- `merge` из примера объединяет два потока в один, чтобы задать расписание значений «`books` в 0, `music` в 500».

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| значения нескольких событий в одном обработчике | `merge` | отдельные подписки |
| строго по очереди (шаги по порядку) | `concat` | `merge` |
| результат зависит от нескольких меняющихся значений (фильтры, форма) | `combineLatest` | `zip` |
| несколько запросов, нужно дождаться всех | `forkJoin` | `combineLatest` (выдаёт промежуточные) |
| основной поток с учётом последнего значения другого | `withLatestFrom` | `combineLatest` (запускается и от второго) |
| самый быстрый из источников (кэш или сеть, зеркала) | `race` | `forkJoin` |

Сравнение с аналогами: `forkJoin` — аналог `Promise.all` ([асинхронный JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.ru.md)), а `race` — `Promise.race`; `combineLatest` и `merge` не имеют аналогов у `Promise`, потому что работают с несколькими значениями. Для одиночных запросов `Promise.all` проще; потоки нужны, когда значения приходят во времени. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выдаст `combineLatest`, если `sort$` не пришлёт ни одного значения?
2. Почему `forkJoin` не подходит для бесконечного потока?
3. Какой результат даст `zip`, если один поток выдал три значения, а другой два?

<details>
<summary>Ответы</summary>

1. Ничего: `combineLatest` ждёт хотя бы по одному значению от каждого источника.
2. `forkJoin` выдаёт итог только при завершении всех источников; бесконечный никогда не завершится, и результата не будет.
3. Две пары: лишнее значение первого потока остаётся без пары, поток завершается вместе с более коротким.

</details>

## Итоги

- `merge` пропускает значения по мере прихода, `concat` подписывается на следующий поток после завершения предыдущего.
- `combineLatest` выдаёт комбинацию последних значений при каждом новом, но только когда есть значения у всех.
- `forkJoin` выдаёт последнее значение каждого потока один раз после завершения всех (как `Promise.all`).
- `zip` связывает значения по порядку, `withLatestFrom` добавляет к основному потоку последнее значение побочного.
- `race` оставляет самый быстрый источник и отписывается от остальных.

**Дальше:** как запускать новый поток по каждому значению (запрос на каждый ввод) и что делать с гонками запросов — в [модуле 06](../06-higher-order-mapping/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Базовые операторы](../../modules/03-basic-operators/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [combineLatest](https://rxjs.dev/api/index/function/combineLatest)
- [forkJoin](https://rxjs.dev/api/index/function/forkJoin)
- [merge](https://rxjs.dev/api/index/function/merge)
- [concat](https://rxjs.dev/api/index/function/concat)
- [withLatestFrom](https://rxjs.dev/api/operators/withLatestFrom)
- [zip](https://rxjs.dev/api/index/function/zip)
- [race](https://rxjs.dev/api/index/function/race)

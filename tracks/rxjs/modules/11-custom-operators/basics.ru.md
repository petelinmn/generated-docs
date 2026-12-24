---
title: "11 · Свои операторы и устройство: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 11 · Свои операторы и устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Встроенных операторов из [модулей 03–08](../03-basic-operators/basics.ru.md) хватает не всегда: одни и те же цепочки повторяются по проекту. К концу модуля читатель умеет:

- понимать, что оператор — обычная функция из `Observable` в `Observable`;
- собирать собственный оператор из готовых через `pipe` и типизировать его;
- писать оператор с нуля на `new Observable` и выполнять его обязанности: передавать `error` и `complete` и возвращать очистку.

## Модель: переходник

Оператор — переходник между двумя розетками: берёт поток и возвращает новый. Поэтому «оператор» — это функция вида `(source$) => Observable`. Фабрика оператора (например, `retryWithBackoff(3, 100)`) принимает параметры и возвращает такую функцию. Составной оператор получается из других операторов через `pipe()`. Низкоуровневый оператор подписывается на источник внутри `new Observable` и сам отвечает за передачу уведомлений и отписку.

```mermaid
flowchart LR
  S["source$"] --> O["operator: (source$) => Observable"]
  O --> R["new Observable"]
  P["parameters"] --> F["factory: retryWithBackoff(3, 100)"]
  F --> O
```

## Оператор — функция

```ts
import { map, Observable, of } from 'rxjs';

// An operator is a function from Observable to Observable.
const double = (source$: Observable<number>) => source$.pipe(map((x) => x * 2));

of(1, 2).pipe(double, double).subscribe((v) => console.log(v));
```

```text
4
8
```

## Композиция через pipe

```ts
import { filter, from, map, type OperatorFunction, pipe, toArray } from 'rxjs';

// A custom operator is usually just a named pipe().
const lengthsAbove = (min: number): OperatorFunction<string, number> =>
  pipe(
    map((s: string) => s.length),
    filter((n) => n > min),
  );

from(['a', 'abc', 'abcde'])
  .pipe(lengthsAbove(2), toArray())
  .subscribe((v) => console.log(v.join(' ')));
```

```text
3 5
```

## Типы

```ts
import { filter, from, type MonoTypeOperatorFunction, type OperatorFunction, tap, toArray } from 'rxjs';

const debug = <T>(label: string): MonoTypeOperatorFunction<T> => tap((v) => console.log(label, v));

const compact = <T>(): OperatorFunction<T | null | undefined, T> =>
  filter((v): v is T => v !== null && v !== undefined);

from([1, null, 0, undefined])
  .pipe(compact(), debug('seen'), toArray())
  .subscribe((v: number[]) => console.log(v.join(' ')));
```

```text
seen 1
seen 0
1 0
```

`MonoTypeOperatorFunction<T>` не меняет тип, `OperatorFunction<T, R>` меняет.

## pipe создаёт новый поток

```ts
import { map, Observable, of } from 'rxjs';

const source$ = of(1);
const mapped$ = source$.pipe(map((x) => x));

console.log(mapped$ === source$, mapped$ instanceof Observable);
console.log(source$.pipe() === source$);
```

```text
false true
true
```

## Сценарий: операторы для приложения магазина

Три способа написать оператор, от простого к сложному: собрать из готовых (`retryWithBackoff`), добавить типы (`paidAmounts`) и написать с нуля на `new Observable` (`everyNth`). Время виртуальное.

```ts
import { Observable, type MonoTypeOperatorFunction, type OperatorFunction, catchError, defer, filter, from, interval, map, of, pipe, retry, take, throwError, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

// 1. An operator from existing ones: retry with growing pauses (100, 200, 400 ... ms)
const retryWithBackoff = <T>(retries: number, baseMs: number): MonoTypeOperatorFunction<T> =>
  retry({ count: retries, delay: (_e, n) => timer(baseMs * 2 ** (n - 1)) });

// 2. A typed operator: keep only paid orders and return their amounts
interface Order { id: number; paid: boolean; amount: number }
const paidAmounts = (): OperatorFunction<Order, number> =>
  pipe(filter((o: Order) => o.paid), map((o) => o.amount));

// 3. An operator from scratch: every n-th value. It must pass errors and completion on
//    and return the teardown, otherwise the source is never unsubscribed.
const everyNth = <T>(n: number): MonoTypeOperatorFunction<T> => (source$) =>
  new Observable<T>((subscriber) => {
    let index = 0;
    const subscription = source$.subscribe({
      next: (value) => { if (++index % n === 0) subscriber.next(value); },
      error: (e) => subscriber.error(e),
      complete: () => subscriber.complete(),
    });
    return () => { console.log('  everyNth: unsubscribed from the source'); subscription.unsubscribe(); };
  });

new TestScheduler(() => {}).run(() => {
  let attempt = 0;
  const flaky$ = defer(() => (++attempt < 4 ? throwError(() => new Error('503')) : of('ok')));
  flaky$.pipe(retryWithBackoff(3, 100), catchError(() => of('gave up'))).subscribe((v) => console.log('backoff result:', v, `after ${attempt} attempts`));

  from([
    { id: 1, paid: true, amount: 40 },
    { id: 2, paid: false, amount: 15 },
    { id: 3, paid: true, amount: 25 },
  ] satisfies Order[]).pipe(paidAmounts()).subscribe((v) => console.log('paid amount:', v));

  interval(10).pipe(everyNth(3), take(2)).subscribe((v) => console.log('every 3rd tick index:', v));
});
```

```text
paid amount: 40
paid amount: 25
every 3rd tick index: 2
every 3rd tick index: 5
  everyNth: unsubscribed from the source
backoff result: ok after 4 attempts
```

### Разбор

- `retryWithBackoff` — функция, которая возвращает готовый оператор: параметры (число повторов, базовая пауза) фиксируются при создании. Паузы растут как 100, 200, 400 мс; результат `ok` пришёл после четвёртой попытки, на отметке 700 мс виртуального времени.
- `paidAmounts` собирает `filter` и `map` через `pipe` и объявляет типы `OperatorFunction<Order, number>`: компилятор знает, что на входе заказы, а на выходе числа. Для операторов, которые не меняют тип, есть `MonoTypeOperatorFunction<T>`.
- `everyNth` написан с нуля и показывает три обязанности настоящего оператора: передавать дальше `error` и `complete`, не выдавать значения после завершения и **вернуть функцию очистки**. Сообщение `unsubscribed from the source` появилось, когда `take(2)` закрыл поток: без возвращённой очистки таймер `interval` остался бы работать.
- Правило: сначала попробовать собрать оператор из готовых; `new Observable` нужен, когда логику иначе не выразить.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| одна и та же цепочка операторов в нескольких местах | именованный оператор через `pipe` | копирование цепочки |
| нужен тип «вход → выход» | `OperatorFunction`, `MonoTypeOperatorFunction` | `any` |
| логика, которую не выразить готовыми операторами | оператор на `new Observable` | вложенные подписки в `subscribe` |
| разовое преобразование | обычная цепочка в `pipe` | отдельный оператор |
| повторяющаяся логика Angular | оператор или сигнал/`toSignal` | дублирование в компонентах |

Сравнение с аналогами: Именованный `pipe` проще и безопаснее, чем оператор с нуля: тот легко забывает про отписку и передачу ошибок. Функции высшего порядка в [JavaScript](../../../javascript/modules/10-closures-and-functional/basics.ru.md) решают ту же задачу для обычных функций; генераторы ([итераторы и генераторы](../../../javascript/modules/11-iterators-and-generators/basics.ru.md)) — для pull-потоков. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `retryWithBackoff(3, 100)`, если источник падает пять раз подряд?
2. Что случится с `everyNth`, если убрать `return () => …` из `new Observable`?
3. Почему `source$.pipe()` без аргументов возвращает тот же объект?

<details>
<summary>Ответы</summary>

1. После трёх повторов (четырёх попыток) последняя ошибка уйдёт подписчику: `retry` с `count: 3` сдаётся.
2. Источник перестанет отписываться при завершении подписчика: таймер `interval` будет работать, а значения уходить в никуда — утечка.
3. Пустой `pipe()` возвращает сам источник: цепочки операторов нет, создавать новый поток не из чего.

</details>

## Итоги

- Оператор — функция `(source$) => Observable`; фабрика оператора возвращает такую функцию.
- Составной оператор получают из готовых через `pipe()`; типы — `OperatorFunction<T, R>` и `MonoTypeOperatorFunction<T>`.
- Оператор с нуля на `new Observable` обязан передавать `error` и `complete` и возвращать функцию очистки.
- Сначала пробуют готовые операторы, и только потом пишут свои.
- `pipe` создаёт новый поток, исходный не меняется.

**Дальше:** какие ловушки встречаются на практике и как их обойти — в [модуле 12](../12-patterns-and-pitfalls/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [10 · Планировщики](../../modules/10-schedulers/overview.ru.md)
- [Итераторы и генераторы](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)

## Источники

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)

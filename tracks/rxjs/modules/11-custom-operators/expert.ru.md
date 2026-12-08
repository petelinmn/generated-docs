---
title: "11 · Свои операторы и устройство: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Свои операторы и устройство: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядок подписки и доставки

```ts
import { Observable } from 'rxjs';

// A minimal map, to show the order of subscription and delivery.
const myMap =
  <T, R>(name: string, project: (value: T) => R) =>
  (source$: Observable<T>) =>
    new Observable<R>((subscriber) => {
      console.log('subscribe', name);
      const subscription = source$.subscribe({
        next: (value) => {
          console.log('next', name);
          subscriber.next(project(value));
        },
        error: (error) => subscriber.error(error),
        complete: () => subscriber.complete(),
      });
      return () => subscription.unsubscribe();
    });

const source$ = new Observable<number>((subscriber) => {
  console.log('subscribe source');
  subscriber.next(1);
});

source$.pipe(myMap('A', (x) => x), myMap('B', (x) => x)).subscribe();
```

```text
subscribe B
subscribe A
subscribe source
next A
next B
```

Подписка идёт снизу вверх, значения — сверху вниз.

## Перегрузка

```ts
import { concatMap, exhaustMap, from, interval, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  // The producer is ten times faster than the consumer.
  const fast$ = interval(10).pipe(take(30));
  const slow = (v: number) => timer(100).pipe(map(() => v));

  const queued: number[] = [];
  fast$.pipe(concatMap(slow)).subscribe({
    next: (v) => queued.push(v),
    complete: () => console.log('concatMap:', queued.length, 'values, done at', scheduler.now()),
  });

  const dropped: number[] = [];
  fast$.pipe(exhaustMap(slow)).subscribe({
    next: (v) => dropped.push(v),
    complete: () => console.log('exhaustMap:', dropped.join(','), 'done at', scheduler.now()),
  });
});
```

```text
exhaustMap: 0,11,22 done at 330
concatMap: 30 values, done at 3010
```

Производитель не замедляется: `concatMap` копит очередь, `exhaustMap` теряет значения. Выбирайте осознанно.

## Вытягивание против проталкивания

```ts
// An async generator is pull-based: it runs only when asked.
async function* numbers() {
  for (let i = 1; i <= 3; i++) {
    console.log('produce', i);
    yield i;
  }
}

for await (const n of numbers()) {
  await new Promise((resolve) => setTimeout(resolve, 5)); // slow consumer
  console.log('consume', n);
}
```

```text
produce 1
consume 1
produce 2
consume 2
produce 3
consume 3
```

```ts
import { concatMap, delay, from, of } from 'rxjs';

async function* numbers() {
  for (let i = 1; i <= 3; i++) {
    console.log('produce', i);
    yield i;
  }
}

// The consumer is just as slow, but RxJS does not wait for it.
from(numbers())
  .pipe(concatMap((n) => of(n).pipe(delay(5))))
  .subscribe((v) => console.log('consume', v));
```

```text
produce 1
produce 2
produce 3
consume 1
consume 2
consume 3
```

В первом случае следующее значение производится только когда потребитель освободился. Во втором `from` забирает значения, не дожидаясь медленного `concatMap`, и они копятся в его очереди.

## Необработанные ошибки

```ts
import { config, of } from 'rxjs';

config.onUnhandledError = (error: Error) => console.log('global handler:', error.message);

of(1).subscribe(() => {
  throw new Error('bug in next');
});
console.log('script continues');
```

```text
script continues
global handler: bug in next
```

## Справочник

| Часть | Назначение |
|---|---|
| `OperatorFunction<T, R>` | тип оператора |
| `MonoTypeOperatorFunction<T>` | оператор без смены типа |
| `UnaryFunction<T, R>` | результат `pipe` общего вида |
| `pipe(a, b)` | композиция функций |
| `subscriber.closed` | подписка уже закрыта |
| `subscriber.add(fn)` | дополнительная очистка |
| `config.onUnhandledError` | перехват неперехваченного |
| `config.onStoppedNotification` | уведомления после завершения |

Подписка может вернуть из функции `new Observable` функцию, `Subscription` или ничего. Внутренние `operate` и `createOperatorSubscriber`, на которых написаны встроенные операторы, не входят в публичный API. Свойство `Observable.lift` тоже внутреннее.

> ⚠️ Проверить: 

## Подвохи

- Переменная вне `defer` или конструктора общая для всех подписок.
- Забытый возврат подписки из `new Observable` оставляет источник работать.
- Синхронный источник может выдать всё до того, как вы получите объект подписки.
- Не передали `error` — ошибка уходит в глобальный обработчик, а ваш поток молчит.
- Исключение в своём `next`-колбэке стоит ловить и передавать в `subscriber.error`.
- Бесконечный синхронный цикл без проверки `closed` не остановить даже `take`.
- Оператор, меняющий входные объекты, ломает других подписчиков того же источника.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое оператор?</summary>

Функция из `Observable` в `Observable`.

→ [основы](basics.ru.md#оператор--функция)

</details>

<details><summary>2. Как проще всего сделать свой оператор?</summary>

Собрать через `pipe`.

→ [основы](basics.ru.md#композиция-через-pipe)

</details>

<details><summary>3. Меняет ли `pipe` исходный поток?</summary>

Нет.

→ [основы](basics.ru.md#pipe-создаёт-новый-поток)

</details>

<details><summary>4. Что нужно передать из источника?</summary>

`next`, `error`, `complete`.

→ [продвинутая](advanced.ru.md#new-observable)

</details>

<details><summary>5. Где хранить состояние?</summary>

Внутри функции подписки или `defer`.

→ [продвинутая](advanced.ru.md#состояние-на-подписку)

</details>

<details><summary>6. Когда вызывается teardown?</summary>

При отписке, ошибке и завершении.

→ [продвинутая](advanced.ru.md#освобождение-ресурсов)

</details>

<details><summary>7. Что после `complete`?</summary>

Ничего.

→ [продвинутая](advanced.ru.md#контракт)

</details>

<details><summary>8. В каком порядке подписываются операторы?</summary>

Снизу вверх.

→ [эксперт](expert.ru.md#порядок-подписки-и-доставки)

</details>

<details><summary>9. Есть ли в RxJS backpressure?</summary>

Встроенного нет; регулируют операторами.

→ [эксперт](expert.ru.md#перегрузка)

</details>

<details><summary>10. Куда уходит ошибка без обработчика?</summary>

В `config.onUnhandledError` или перевыбрасывается.

→ [эксперт](expert.ru.md#необработанные-ошибки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [10 · Планировщики](../../modules/10-schedulers/overview.ru.md)
- [Итераторы и генераторы](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)

## Источники

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)

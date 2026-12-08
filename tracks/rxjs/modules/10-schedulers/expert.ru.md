---
title: "10 · Планировщики: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 10 · Планировщики: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Очередь против рекурсии

```ts
import { queueScheduler } from 'rxjs';

console.log('--- direct recursion');
const direct = (n: number): void => {
  console.log('enter', n);
  if (n < 2) direct(n + 1);
  console.log('leave', n);
};
direct(0);

console.log('--- queueScheduler');
queueScheduler.schedule(function (n) {
  console.log('enter', n);
  if (n! < 2) this.schedule(n! + 1);
  console.log('leave', n);
}, 0, 0);
```

```text
--- direct recursion
enter 0
enter 1
enter 2
leave 2
leave 1
leave 0
--- queueScheduler
enter 0
leave 0
enter 1
leave 1
enter 2
leave 2
```

`queueScheduler` не входит во вложенный вызов, а ставит задачу в очередь и выполняет её после возврата из текущей.

## Длинная цепочка expand

```ts
import { EMPTY, expand, type Observable, of, queueScheduler, scheduled } from 'rxjs';

const LIMIT = 100_000;
const countUp = (step: (n: number) => Observable<number>) =>
  of(0).pipe(expand((n) => (n < LIMIT ? step(n + 1) : EMPTY)));

let plain = 0;
countUp((n) => of(n)).subscribe({ next: (v) => (plain = v), error: () => {} });
console.log('plain reached the limit:', plain === LIMIT);

let queued = 0;
countUp((n) => scheduled([n], queueScheduler)).subscribe((v) => (queued = v));
console.log('queued reached:', queued);
```

```text
plain reached the limit: false
queued reached: 100000
```

Синхронный `expand` вкладывает вызовы друг в друга и переполняет стек. Опасно то, что `RangeError` при этом может не дойти даже до обработчика `error`: поток просто обрывается.

## VirtualTimeScheduler

```ts
import { VirtualTimeScheduler, interval, take } from 'rxjs';

const scheduler = new VirtualTimeScheduler();

interval(1000, scheduler)
  .pipe(take(3))
  .subscribe((v) => console.log(v, 'at', scheduler.now()));

console.log('nothing yet');
scheduler.flush();
```

```text
nothing yet
0 at 1000
1 at 2000
2 at 3000
```

Для тестов обычно удобнее `TestScheduler` — наследник этого класса.

## Справочник

| Планировщик | Механизм в браузере и Node | Когда |
|---|---|---|
| без планировщика | прямой вызов | по умолчанию |
| `queueScheduler` | очередь внутри текущего стека | рекурсия |
| `asapScheduler` | микрозадача | сразу после текущего кода |
| `asyncScheduler` | `setInterval` | задержки и периоды |
| `animationFrameScheduler` | `requestAnimationFrame` | отрисовка |
| `VirtualTimeScheduler` | вручную через `flush` | тесты |

`asapScheduler`, `asyncScheduler` и `animationFrameScheduler` при ненулевой задержке сводятся к работе по таймеру. Аргумент `scheduler` у `of`, `from`, `range` объявлен устаревшим: вместо него `scheduled`. У `merge`, `concat`, `startWith` такой аргумент тоже устаревший.

> ⚠️ Проверить: 

## Подвохи

- `observeOn` не переносит работу в другой поток: JavaScript остаётся однопоточным.
- `observeOn(asyncScheduler)` создаёт таймер на каждое значение — дорого для больших потоков.
- Быстрый синхронный источник перед `observeOn` копит очередь задач.
- Долгая синхронная обработка блокирует цикл событий при любом планировщике; нужен Web Worker.
- Порядок `asap` относительно промисов зависит от того, что запланировано раньше.
- Таймеры в фоновой вкладке браузера замедляются.
- Планировщик «чтобы починить порядок» обычно маскирует ошибку в логике подписок.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Асинхронен ли `of`?</summary>

Нет.

→ [основы](basics.ru.md#синхронно-по-умолчанию)

</details>

<details><summary>2. Что делает `observeOn`?</summary>

Доставляет уведомления через планировщик.

→ [основы](basics.ru.md#observeon)

</details>

<details><summary>3. Что выполнится раньше: `asap` или `async`?</summary>

`asap`.

→ [основы](basics.ru.md#четыре-планировщика)

</details>

<details><summary>4. Что переносит `subscribeOn`?</summary>

Подписку на источник.

→ [основы](basics.ru.md#subscribeon)

</details>

<details><summary>5. Влияет ли `observeOn` на операторы выше?</summary>

Нет.

→ [продвинутая](advanced.ru.md#где-стоит-observeon)

</details>

<details><summary>6. Как отменить запланированное?</summary>

`unsubscribe`.

→ [продвинутая](advanced.ru.md#отмена-задачи)

</details>

<details><summary>7. Как задача повторяет себя?</summary>

`this.schedule`.

→ [продвинутая](advanced.ru.md#самопланирование)

</details>

<details><summary>8. Зачем принимать планировщик параметром?</summary>

Управлять временем в тестах.

→ [продвинутая](advanced.ru.md#передача-планировщика)

</details>

<details><summary>9. Что делает `queueScheduler` при вложенном планировании?</summary>

Ставит в очередь.

→ [эксперт](expert.ru.md#очередь-против-рекурсии)

</details>

<details><summary>10. Когда выполняет `VirtualTimeScheduler`?</summary>

При `flush`.

→ [эксперт](expert.ru.md#virtualtimescheduler)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Тестирование потоков](../../modules/09-testing/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)

## Источники

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)

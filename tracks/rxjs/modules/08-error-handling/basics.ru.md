---
title: "08 · Обработка ошибок: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 08 · Обработка ошибок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Потоки из [модуля 07](../07-subjects-and-sharing/basics.ru.md) живут долго, и сбой источника случается в любой момент. [Ошибка в операторе](../03-basic-operators/basics.ru.md) закрывает поток, а `try/catch` вокруг `subscribe` её не поймает. К концу модуля читатель умеет:

- перехватывать ошибку (`catchError`): заменить значением, проглотить или пробросить дальше;
- повторять запрос с паузами (`retry`) и очищать ресурсы в любом исходе (`finalize`);
- ставить `catchError` так, чтобы внешний поток переживал сбой одного запроса.

## Модель: предохранитель

Ошибка в потоке — перегоревший предохранитель: цепь дальше не работает. **Уведомление `error`** — конец потока, как и `complete`: после него значений не будет. Операторы обработки ошибок — запасные цепи: `catchError` подменяет сбойный источник другим, `retry` пробует подписаться заново, `finalize` выполняется при любом завершении, как блок `finally`. Исключения не вылетают из `subscribe`: они идут по цепочке как уведомления, и без обработчика `error` исключение выбрасывается отдельно (в Node — как `uncaughtException`).

```mermaid
flowchart LR
  S[source] -->|error| R["retry: subscribe again"]
  R -->|still failing| C["catchError: fallback value"]
  C --> F["finalize: always"]
  F --> O[subscriber]
```

## Ошибка завершает поток

```ts
import { map, of } from 'rxjs';

of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 2) throw new Error('bad value');
      return x;
    }),
  )
  .subscribe({
    next: (v) => console.log('next', v),
    error: (e: Error) => console.log('error', e.message),
    complete: () => console.log('complete'), // never runs
  });
```

```text
next 1
error bad value
```

## try не помогает

```ts
import { map, of } from 'rxjs';

const broken$ = of(1).pipe(
  map(() => {
    throw new Error('boom');
  }),
);

process.on('uncaughtException', (e) => console.log('uncaught:', e.message));

try {
  broken$.subscribe(); // no error handler
  console.log('subscribe returned normally');
} catch {
  console.log('never reached');
}
```

```text
subscribe returned normally
uncaught: boom
```

RxJS не пробрасывает ошибку из `subscribe`, а перевыбрасывает её отдельно. Передавайте обработчик `error` или используйте `catchError`.

## catchError

```ts
import { catchError, EMPTY, of, throwError } from 'rxjs';

const failing$ = throwError(() => new Error('404'));
const log = {
  next: (v: string) => console.log('next', v),
  error: (e: Error) => console.log('error', e.message),
  complete: () => console.log('complete'),
};

console.log('--- replace');
failing$.pipe(catchError(() => of('default'))).subscribe(log);

console.log('--- swallow');
failing$.pipe(catchError(() => EMPTY)).subscribe(log);

console.log('--- rethrow');
failing$
  .pipe(catchError((e: Error) => throwError(() => new Error(`load failed: ${e.message}`))))
  .subscribe(log);
```

```text
--- replace
next default
complete
--- swallow
complete
--- rethrow
error load failed: 404
```

## finalize

```ts
import { finalize, NEVER, of, throwError } from 'rxjs';

const watch = (name: string) => finalize(() => console.log('finalize', name));

of(1).pipe(watch('complete')).subscribe();
throwError(() => new Error('x')).pipe(watch('error')).subscribe({ error: () => {} });

const subscription = NEVER.pipe(watch('unsubscribe')).subscribe();
console.log('unsubscribing');
subscription.unsubscribe();
```

```text
finalize complete
finalize error
unsubscribing
finalize unsubscribe
```

## retry

```ts
import { defer, of, retry, throwError } from 'rxjs';

let attempt = 0;
const request$ = defer(() => {
  attempt += 1;
  console.log('attempt', attempt);
  return attempt < 3 ? throwError(() => new Error('503')) : of('ok');
});

request$.pipe(retry(2)).subscribe((v) => console.log(v));
```

```text
attempt 1
attempt 2
attempt 3
ok
```

`retry(2)` — это до двух повторов, то есть до трёх попыток.

## Сценарий: нестабильный сервис профилей

Сервис отвечает ошибкой 503 на первые две попытки. Нужно повторить запрос с паузами, при неудаче показать запасное значение и в любом случае выключить индикатор загрузки. Отдельно показано, как место `catchError` решает судьбу внешнего потока.

```ts
import { catchError, concat, defer, finalize, map, of, retry, switchMap, throwError, timer, from } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);

scheduler.run(() => {
  // A flaky service: attempts 1 and 2 fail with 503, attempt 3 succeeds
  let attempt = 0;
  const loadProfile$ = defer(() => {
    attempt += 1;
    console.log(now(), `attempt ${attempt}`);
    return attempt < 3 ? throwError(() => new Error('503')) : of('profile of Ann');
  });

  let spinner = true;
  loadProfile$
    .pipe(
      retry({ count: 3, delay: (_error, n) => timer(100 * n) }),   // wait 100, 200, ... ms between attempts
      catchError(() => of('default profile')),                     // the last resort
      finalize(() => { spinner = false; console.log(now(), 'finalize: spinner off'); }),
    )
    .subscribe((v) => console.log(now(), 'result:', v));

  // Where catchError stands decides whether the OUTER stream survives
  const clicks$ = from([1, 2, 3]);
  const call = (id: number) => (id === 2 ? throwError(() => new Error(`id ${id} failed`)) : of(`ok ${id}`));

  console.log('-- catchError outside: the first failure ends everything');
  clicks$.pipe(switchMap(call), catchError((e) => of(`stopped: ${e.message}`)))
    .subscribe((v) => console.log('  ', v));

  console.log('-- catchError inside: the outer stream continues');
  clicks$.pipe(switchMap((id) => call(id).pipe(catchError((e) => of(`recovered: ${e.message}`)))))
    .subscribe((v) => console.log('  ', v));
});
```

```text
   0 attempt 1
-- catchError outside: the first failure ends everything
   ok 1
   stopped: id 2 failed
-- catchError inside: the outer stream continues
   ok 1
   recovered: id 2 failed
   ok 3
 100 attempt 2
 300 attempt 3
 300 result: profile of Ann
 300 finalize: spinner off
```

### Разбор

- `retry({ count: 3, delay })` повторяет подписку на источник после ошибки. Фабрика `delay` получает номер повтора и возвращает поток-таймер: паузы 100 и 200 мс (виртуальное время). Третья попытка на отметке 300 успешна, и `catchError` не понадобился.
- `defer` необходим: без него повтор подписался бы на тот же готовый результат. `defer` заново вызывает функцию и делает новую попытку.
- `finalize` выполнился один раз в конце, после результата: он срабатывает при завершении, ошибке и отписке, поэтому подходит для выключения индикатора.
- В части «снаружи» ошибка на `id 2` завершила весь внешний поток: `3` не обработан. В части «внутри» `catchError` стоит внутри `switchMap`, ошибка превращается в значение внутреннего потока, и внешний поток продолжает работу. Правило: чтобы поток событий жил после сбоя одного запроса, перехватывать нужно внутри.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| запасное значение при сбое | `catchError(() => of(default))` | `try/catch` вокруг `subscribe` |
| временный сбой сети | `retry` с задержкой | немедленный повтор в цикле |
| выключить индикатор в любом исходе | `finalize` | код в `next` и `error` |
| внешний поток должен пережить сбой запроса | `catchError` внутри `switchMap` | `catchError` снаружи |
| сообщить об ошибке выше | `catchError` + `throwError` | проглатывание без следа |

Сравнение с аналогами: `catchError` соответствует `catch` у `Promise` и `try/catch` в `async`-функции, но не завершает цепочку насовсем: может подменить источник. `retry` не имеет прямого аналога у `Promise`: повтор приходится писать вручную. `finalize` — аналог `finally`. Подробнее — в [продвинутой теории](advanced.ru.md); о повторах и сбоях в распределённых системах — [распределённые системы](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

1. Что выведет сценарий, если убрать `defer` вокруг `loadProfile$`?
2. Что произойдёт при `retry({ count: 3 })` без `delay`, если источник падает мгновенно?
3. Почему `catchError(() => EMPTY)` проглатывает ошибку, и чем это опасно?

<details>
<summary>Ответы</summary>

1. Функция вызовется один раз при создании потока, `retry` будет подписываться на один и тот же готовый `throwError`, и все повторы закончатся ошибкой.
2. Три повторные подписки подряд без пауз: запрос нагрузит сервис мгновенными повторами; задержка нужна.
3. `EMPTY` завершает поток без значения и без ошибки: подписчик не узнает о сбое. Ошибку нужно хотя бы залогировать.

</details>

## Итоги

- Ошибка заканчивает поток; `try/catch` вокруг `subscribe` её не ловит, нужен обработчик `error` или `catchError`.
- `catchError` подменяет источник: значением, пустым потоком или новой ошибкой.
- `retry({ count, delay })` подписывается заново, источник для повтора нужно оборачивать в `defer`.
- `finalize` срабатывает при завершении, ошибке и отписке.
- `catchError` внутри `switchMap`/`mergeMap` сохраняет внешний поток.

**Дальше:** как проверять такие потоки без реального времени — в [модуле 09](../09-testing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [Ошибки и отладка](../../../javascript/modules/14-errors-and-debugging/overview.ru.md)

## Источники

- [catchError](https://rxjs.dev/api/operators/catchError)
- [retry](https://rxjs.dev/api/operators/retry)
- [repeat](https://rxjs.dev/api/operators/repeat)
- [finalize](https://rxjs.dev/api/operators/finalize)
- [timeout](https://rxjs.dev/api/operators/timeout)
- [Observer](https://rxjs.dev/guide/observer)

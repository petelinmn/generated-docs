---
title: "08 · Обработка ошибок: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 08 · Обработка ошибок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## repeat

```ts
import { defer, of, repeat } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  let n = 0;
  defer(() => of(++n))
    .pipe(repeat({ count: 3, delay: 100 }))
    .subscribe({ next: (v) => log('poll', v), complete: () => log('complete') });
});
```

```text
0 poll 1
100 poll 2
200 poll 3
200 complete
```

`repeat` подписывается заново после `complete`, `retry` — после `error`.

## Второй аргумент catchError

```ts
import { catchError, map, of, take } from 'rxjs';

// The second argument of catchError is the stream that failed.
of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 3) throw new Error('boom');
      return x;
    }),
    catchError((_error, caught) => caught),
    take(5),
  )
  .subscribe((v) => console.log(v));
```

```text
1
2
1
2
1
```

Это бесконечный повтор. Без ограничения постоянная ошибка зациклит программу.

## materialize

```ts
import { concat, dematerialize, materialize, of, throwError } from 'rxjs';

const source$ = concat(of(1), throwError(() => new Error('x')));

source$.pipe(materialize()).subscribe((n) => console.log(n.kind, n.kind === 'N' ? n.value : ''));

source$
  .pipe(materialize(), dematerialize())
  .subscribe({ next: (v) => console.log('back', v), error: () => console.log('back error') });
```

```text
N 1
E 
back 1
back error
```

## Логирование

```ts
import { tap, throwError } from 'rxjs';

throwError(() => new Error('disk full'))
  .pipe(tap({ error: (e: Error) => console.log('logged:', e.message), finalize: () => console.log('done') }))
  .subscribe({ error: (e: Error) => console.log('handled:', e.message) });
```

```text
logged: disk full
handled: disk full
done
```

## Справочник

| `retry({ … })` | Значение |
|---|---|
| `count` | сколько повторов; по умолчанию без ограничения |
| `delay` | число миллисекунд или функция `(error, retryCount)`, возвращающая поток-сигнал |
| `resetOnSuccess` | обнулять счётчик после успешного значения; по умолчанию `false` |

| `repeat({ … })` | Значение |
|---|---|
| `count` | общее число подписок, включая первую |
| `delay` | число или функция, возвращающая поток-сигнал |

| `timeout({ … })` | Значение |
|---|---|
| `first` | предел до первого значения |
| `each` | предел между значениями |
| `with` | поток-замена вместо ошибки `TimeoutError` |

`count` у `retry` и `repeat` считается по-разному: `retry(3)` даёт до четырёх подписок, `repeat(3)` — три. `retryWhen` и `repeatWhen` объявлены устаревшими.

> ⚠️ Проверить: 

## Подвохи

- `catchError` во внешнем конвейере после `switchMap` останавливает весь поток; ставьте его внутри.
- `retry` без `count` и `delay` над постоянной ошибкой крутится без пауз.
- `retry` выше по конвейеру переподписывает только то, что стоит перед ним.
- `finalize` не получает ни значения, ни причины окончания.
- `forkJoin` падает целиком из-за одной ошибки: ловите внутри каждого входа.
- Ошибка внутри обработчика `next` не попадает в обработчик `error` той же подписки.
- Одновременные повторы многих клиентов добивают сервер: добавляйте случайный разброс к задержке.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Придёт ли `complete` после `error`?</summary>

Нет.

→ [основы](basics.ru.md#ошибка-завершает-поток)

</details>

<details><summary>2. Что должна вернуть функция `catchError`?</summary>

Поток-замену.

→ [основы](basics.ru.md#catcherror)

</details>

<details><summary>3. Когда срабатывает `finalize`?</summary>

При завершении, ошибке и отписке.

→ [основы](basics.ru.md#finalize)

</details>

<details><summary>4. Сколько попыток даёт `retry(2)`?</summary>

До трёх.

→ [основы](basics.ru.md#retry)

</details>

<details><summary>5. Что возвращает `delay`-функция?</summary>

Поток, чьё первое значение запускает повтор.

→ [продвинутая](advanced.ru.md#растущая-задержка)

</details>

<details><summary>6. Как прекратить повторы для 4xx?</summary>

Вернуть из `delay` `throwError`.

→ [продвинутая](advanced.ru.md#повторять-не-всё)

</details>

<details><summary>7. Почему значения повторились?</summary>

Переподписка начинает источник сначала.

→ [продвинутая](advanced.ru.md#повтор-начинает-сначала)

</details>

<details><summary>8. Чем `repeat` отличается от `retry`?</summary>

Реагирует на `complete`.

→ [эксперт](expert.ru.md#repeat)

</details>

<details><summary>9. Что такое `caught`?</summary>

Сам упавший поток.

→ [эксперт](expert.ru.md#второй-аргумент-catcherror)

</details>

<details><summary>10. Что делает `materialize`?</summary>

Превращает уведомления в значения.

→ [эксперт](expert.ru.md#materialize)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

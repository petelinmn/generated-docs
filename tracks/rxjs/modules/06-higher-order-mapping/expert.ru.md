---
title: "06 · Операторы высшего порядка: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Операторы высшего порядка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## map плюс All

```ts
import { concatAll, from, map, of, toArray } from 'rxjs';

from([1, 2])
  .pipe(
    map((x) => of(`${x}a`, `${x}b`)), // a stream of streams
    concatAll(), // concatMap = map + concatAll
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
1a 1b 2a 2b
```

## mergeScan и switchScan

```ts
import { from, mergeScan, of, switchScan } from 'rxjs';

const add = (total: number, x: number) => of(total + x);

from([1, 2, 3]).pipe(mergeScan(add, 0)).subscribe((v) => console.log('mergeScan', v));
from([1, 2, 3]).pipe(switchScan(add, 100)).subscribe((v) => console.log('switchScan', v));
```

```text
mergeScan 1
mergeScan 3
mergeScan 6
switchScan 101
switchScan 103
switchScan 106
```

Это `scan`, у которого накопитель возвращает поток.

## Индекс значения

```ts
import { of, from, mergeMap } from 'rxjs';

from(['a', 'b'])
  .pipe(mergeMap((value, index) => of(`${index}:${value}`)))
  .subscribe((v) => console.log(v));
```

```text
0:a
1:b
```

## Справочник

| Оператор | Пока занят | Порядок результатов | Память |
|---|---|---|---|
| `mergeMap` | запускает ещё | по готовности | растёт при медленных внутренних |
| `concatMap` | кладёт в очередь | как у источника | очередь не ограничена |
| `switchMap` | отменяет старый | только последний | один внутренний |
| `exhaustMap` | отбрасывает новое | как у источника, с пропусками | один внутренний |

| Оператор потока потоков | Соответствует |
|---|---|
| `mergeAll(n)` | `mergeMap(x => x, n)` |
| `concatAll()` | `concatMap(x => x)` |
| `switchAll()` | `switchMap(x => x)` |
| `exhaustAll()` | `exhaustMap(x => x)` |

Результат завершается, когда завершились источник и все нужные внутренние потоки. `flatMap` — устаревшее имя `mergeMap`; у `mergeMap` и `concatMap` есть устаревший аргумент `resultSelector`.

> ⚠️ Проверить: 

## Подвохи

- `switchMap` на сохранении теряет результаты и оставляет неясным, что сохранилось.
- `mergeMap` на вводе пользователя показывает устаревший ответ поверх нового.
- `concatMap` с бесконечным внутренним потоком не перейдёт к следующему значению.
- `map` с `subscribe` внутри — вложенные подписки без отмены и обработки ошибок.
- Бесконечный внутренний поток не даст завершиться внешнему.
- `expand` без выхода в `EMPTY` зациклится; синхронный источник может переполнить стек.
- `forkJoin` внутри `mergeMap` на большом списке без предела параллельности перегружает сервер.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что даст `map`, возвращающий `Observable`?</summary>

Поток потоков.

→ [основы](basics.ru.md#зачем-разворачивать)

</details>

<details><summary>2. Что делает `switchMap` с предыдущим?</summary>

Отписывается.

→ [основы](basics.ru.md#switchmap)

</details>

<details><summary>3. Какой оператор сохраняет порядок и не теряет значений?</summary>

`concatMap`.

→ [основы](basics.ru.md#concatmap)

</details>

<details><summary>4. Когда `exhaustMap` отбрасывает значение?</summary>

Пока внутренний поток активен.

→ [основы](basics.ru.md#exhaustmap)

</details>

<details><summary>5. Чем является `concatMap` через `mergeMap`?</summary>

`mergeMap` с пределом 1.

→ [продвинутая](advanced.ru.md#ограничение-параллельности)

</details>

<details><summary>6. Откатывает ли отмена запись на сервере?</summary>

Нет.

→ [продвинутая](advanced.ru.md#отмена)

</details>

<details><summary>7. Где перехватывать ошибку запроса?</summary>

Внутри внутреннего потока.

→ [продвинутая](advanced.ru.md#ошибки-внутренних-потоков)

</details>

<details><summary>8. Для чего `expand`?</summary>

Рекурсивной загрузки.

→ [продвинутая](advanced.ru.md#expand)

</details>

<details><summary>9. Что такое `switchMap` через `switchAll`?</summary>

`map` и затем `switchAll`.

→ [эксперт](expert.ru.md#map-плюс-all)

</details>

<details><summary>10. Что растёт у `concatMap` при быстром источнике?</summary>

Очередь.

→ [эксперт](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

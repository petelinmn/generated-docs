---
title: "05 · Комбинирование потоков: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Комбинирование потоков: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Синхронные источники

```ts
import { combineLatest, of } from 'rxjs';

// The first source emits everything before the second one is even subscribed.
combineLatest([of(1, 2, 3), of('a', 'b')]).subscribe((v) => console.log(JSON.stringify(v)));
```

```text
[3,"a"]
[3,"b"]
```

Подписка идёт по порядку аргументов, поэтому значения 1 и 2 «пропущены».

## Ромбовидная зависимость

```ts
import { combineLatest, map, Subject, withLatestFrom } from 'rxjs';

const source$ = new Subject<number>();
const double$ = source$.pipe(map((x) => x * 2));
const square$ = source$.pipe(map((x) => x * x));

combineLatest([double$, square$]).subscribe((v) => console.log('combineLatest', JSON.stringify(v)));
source$.next(2);
source$.next(3); // one input, two emissions: the first mixes old and new
```

```text
combineLatest [4,4]
combineLatest [6,4]
combineLatest [6,9]
```

Одно изменение источника проходит по двум веткам по очереди, и между ними виден несогласованный результат. Лечится объединением вычислений в один `map`.

## partition

```ts
import { of, partition } from 'rxjs';

const [even$, odd$] = partition(of(1, 2, 3, 4), (x) => x % 2 === 0);
even$.subscribe((v) => console.log('even', v));
odd$.subscribe((v) => console.log('odd', v));
```

```text
even 2
even 4
odd 1
odd 3
```

`partition` создаёт два потока поверх одного источника: на холодном источнике это два выполнения.

## Справочник

| Функция | Подписка | Выдаёт | Завершается |
|---|---|---|---|
| `merge` / `mergeWith` | сразу на все (или с пределом) | каждое значение | когда завершатся все |
| `concat` / `concatWith` | по очереди | каждое значение | после последнего источника |
| `combineLatest` / `…With` | сразу | массив или объект последних | когда завершатся все; сразу, если источник завершился без значений |
| `zip` / `zipWith` | сразу | наборы по номеру | когда пары уже не составить |
| `forkJoin` | сразу | один набор последних | после всех |
| `race` / `raceWith` | сразу, потом только победитель | значения победителя | как победитель |
| `withLatestFrom` | на вспомогательный раньше главного | по значению главного | как главный |

`combineLatest` и `forkJoin` принимают массив или объект; перечисление аргументами объявлено устаревшим. Для потока потоков есть `mergeAll`, `concatAll`, `combineLatestAll`, `switchAll`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем `merge` отличается от `concat`?</summary>

Одновременно против по очереди.

→ [основы](basics.ru.md#merge-и-concat)

</details>

<details><summary>2. Когда `combineLatest` выдаст первый результат?</summary>

Когда есть значение от каждого.

→ [основы](basics.ru.md#combinelatest)

</details>

<details><summary>3. Аналог `forkJoin` в мире промисов?</summary>

`Promise.all`.

→ [основы](basics.ru.md#forkjoin)

</details>

<details><summary>4. Кто управляет выдачей в `withLatestFrom`?</summary>

Главный поток.

→ [основы](basics.ru.md#zip-withlatestfrom-race)

</details>

<details><summary>5. Как ограничить параллельность `merge`?</summary>

Последним числовым аргументом.

→ [продвинутая](advanced.ru.md#ограничение-параллельности)

</details>

<details><summary>6. Что если один вход `forkJoin` пуст?</summary>

Результата не будет.

→ [продвинутая](advanced.ru.md#крайние-случаи-forkjoin)

</details>

<details><summary>7. Что с остальными при ошибке?</summary>

Отписываются.

→ [продвинутая](advanced.ru.md#обработка-ошибок)

</details>

<details><summary>8. Как сделать часть необязательной?</summary>

`catchError` на внутреннем потоке.

→ [продвинутая](advanced.ru.md#обработка-ошибок)

</details>

<details><summary>9. Почему `combineLatest` пропускает значения синхронного источника?</summary>

Подписывается по порядку.

→ [эксперт](expert.ru.md#синхронные-источники)

</details>

<details><summary>10. Что такое ромбовидная зависимость?</summary>

Один источник через две ветки даёт промежуточное несогласованное значение.

→ [эксперт](expert.ru.md#ромбовидная-зависимость)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

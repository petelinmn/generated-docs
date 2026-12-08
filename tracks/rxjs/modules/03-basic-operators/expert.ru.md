---
title: "03 · Базовые операторы: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Базовые операторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Состояние в конвейере

```ts
import { map, Observable, of } from 'rxjs';

// A counter outside the pipeline is shared by every subscriber.
let outside = 0;
const shared$ = of('x').pipe(map(() => ++outside));

// scan keeps its state per subscription.
import { scan } from 'rxjs';
const isolated$: Observable<number> = of('x').pipe(scan((n) => n + 1, 0));

shared$.subscribe((v) => console.log('shared', v));
shared$.subscribe((v) => console.log('shared', v));
isolated$.subscribe((v) => console.log('isolated', v));
isolated$.subscribe((v) => console.log('isolated', v));
```

```text
shared 1
shared 2
isolated 1
isolated 1
```

## Справочник

| Группа | Операторы |
|---|---|
| Преобразование | `map`, `scan`, `mergeScan`, `pairwise`, `timestamp`, `timeInterval` |
| Фильтрация | `filter`, `distinct`, `distinctUntilChanged`, `distinctUntilKeyChanged`, `ignoreElements` |
| Начало потока | `take`, `first`, `find`, `findIndex`, `elementAt`, `skip`, `skipWhile`, `skipUntil` |
| Конец потока | `takeLast`, `last`, `skipLast`, `takeWhile`, `takeUntil` |
| Добавить значения | `startWith`, `endWith`, `defaultIfEmpty`, `throwIfEmpty` |
| Итог после завершения | `reduce`, `toArray`, `count`, `min`, `max`, `isEmpty`, `every` |
| Побочные эффекты | `tap`, `finalize` |

`tap` принимает функцию или объект с `next`, `error`, `complete`, `subscribe`, `unsubscribe`, `finalize`. Операторы `mapTo` и `pluck` объявлены устаревшими: используйте `map`.

> ⚠️ Проверить: 

## Подвохи

- `scan` без начального значения пропускает первый элемент как есть.
- `first()` на пустом потоке — ошибка `EmptyError`, `take(1)` — просто завершение.
- `distinctUntilChanged` сравнивает объекты по ссылке.
- Изменение объекта внутри `map` меняет его для всех, кто держит ссылку.
- `tap` не должен менять значения: для этого есть `map`.
- `toArray` перед бесконечным источником не даст ничего.
- `startWith` отдаёт значение при подписке, ещё до источника.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Меняет ли оператор исходный поток?</summary>

Нет.

→ [основы](basics.ru.md#pipe-map-filter)

</details>

<details><summary>2. Идут ли значения пачками по этапам?</summary>

Нет, по одному через весь конвейер.

→ [основы](basics.ru.md#как-идут-значения)

</details>

<details><summary>3. Чем `scan` отличается от `reduce`?</summary>

Выдаёт каждое промежуточное значение.

→ [основы](basics.ru.md#scan-и-reduce)

</details>

<details><summary>4. Что с исключением в `map`?</summary>

Станет `error`.

→ [основы](basics.ru.md#ошибки-в-операторах)

</details>

<details><summary>5. Куда ставить `takeUntil`?</summary>

В конец конвейера.

→ [продвинутая](advanced.ru.md#takeuntil)

</details>

<details><summary>6. `first()` против `take(1)` на пустом?</summary>

Ошибка против завершения.

→ [продвинутая](advanced.ru.md#пустой-поток)

</details>

<details><summary>7. Что опасно в `distinct`?</summary>

Растущая память.

→ [продвинутая](advanced.ru.md#distinct-и-distinctuntilchanged)

</details>

<details><summary>8. Что отдаёт `pairwise`?</summary>

Пары соседних значений.

→ [продвинутая](advanced.ru.md#startwith-endwith-pairwise)

</details>

<details><summary>9. Как сузить тип в `filter`?</summary>

Предикатом типа.

→ [продвинутая](advanced.ru.md#типы-и-filter)

</details>

<details><summary>10. Где хранить состояние конвейера?</summary>

Внутри оператора, например `scan`.

→ [эксперт](expert.ru.md#состояние-в-конвейере)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Массивы и коллекции в JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.ru.md)

## Источники

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)

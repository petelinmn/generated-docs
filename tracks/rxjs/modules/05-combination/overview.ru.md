---
title: "05 · Комбинирование потоков"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 05-combination
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 05 · Комбинирование потоков

🌐 **Русский** · [English](overview.en.md)

> Комбинирующие функции соединяют несколько потоков. Различаются они двумя вопросами: когда выдаётся результат и когда выполняется подписка на каждый источник.

## Коротко

Поведение показано на двух потоках с известным расписанием в виртуальном времени RxJS 7.8.2.

## Ключевые идеи

- `merge` — всё по мере поступления, `concat` — по очереди.
- `combineLatest` ждёт первое значение от каждого, дальше реагирует на любое.
- `forkJoin` отдаёт один результат после завершения всех.
- `zip` соединяет по номеру, `withLatestFrom` — по требованию главного потока.
- Ошибка любого источника завершает комбинацию.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Функция |
|---|---|
| Несколько запросов, нужен общий результат | `forkJoin` |
| Пересчитывать при изменении любого входа | `combineLatest` |
| По событию взять текущее состояние | `withLatestFrom` |
| Слить события из разных источников | `merge` |
| Выполнить по порядку | `concat` |
| Первый ответивший | `race` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | merge, concat, combineLatest, forkJoin |
| [2. Продвинутая теория](advanced.ru.md) | zip, withLatestFrom, race, ошибки и пустые потоки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 05-combination level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 05-combination level 6` |

## Связанные материалы

- [03 · Базовые операторы](../../modules/03-basic-operators/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
- [RxJS: операторы высшего порядка](../06-higher-order-mapping/overview.ru.md)

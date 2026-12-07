---
title: "06 · Операторы высшего порядка"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 06-higher-order-mapping
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 06 · Операторы высшего порядка

🌐 **Русский** · [English](overview.en.md)

> Операторы высшего порядка превращают каждое значение в новый поток и «разворачивают» результат. Различие между ними — что делать, если новое значение пришло, пока старый поток ещё работает.

## Коротко

Четыре стратегии показаны на одном расписании кликов в виртуальном времени RxJS 7.8.2.

## Ключевые идеи

- `mergeMap` выполняет всё параллельно.
- `switchMap` отменяет предыдущий и берёт новый.
- `concatMap` ставит в очередь и сохраняет порядок.
- `exhaustMap` игнорирует новое, пока занят.
- Ошибку внутреннего потока перехватывают внутри него.

## Минимальный пример

```ts
import { map, merge, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(switchMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
100 start 2
400 result 2
500 start 3
800 result 3
800 complete
```

## Когда использовать и когда нет

| Задача | Оператор |
|---|---|
| Поиск по вводу, переход по маршруту | `switchMap` |
| Независимые параллельные запросы | `mergeMap` |
| Записи, порядок которых важен | `concatMap` |
| Повторные клики по кнопке отправки | `exhaustMap` |
| Постраничная загрузка | `expand` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | switchMap, mergeMap, concatMap, exhaustMap |
| [2. Продвинутая теория](advanced.ru.md) | ошибки внутренних потоков, groupBy, expand |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 06-higher-order-mapping level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 06-higher-order-mapping level 6` |

## Связанные материалы

- [05 · Комбинирование потоков](../../modules/05-combination/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
- [RxJS: Subject и разделение потока](../07-subjects-and-sharing/overview.ru.md)
- [RxJS: обработка ошибок](../08-error-handling/overview.ru.md)
- [Angular: маршрутизация](../../../angular/modules/07-routing/overview.ru.md)
- [Angular: RxJS в Angular](../../../angular/modules/10-rxjs-in-angular/overview.ru.md)

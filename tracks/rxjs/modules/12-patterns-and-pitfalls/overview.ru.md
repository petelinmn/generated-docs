---
title: "12 · Паттерны и подвохи"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 12-patterns-and-pitfalls
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 12 · Паттерны и подвохи

🌐 **Русский** · [English](overview.en.md)

> Несколько приёмов закрывают большинство задач на RxJS: состояние через `scan`, поиск через `switchMap`, опрос через `timer`, остановка через `takeUntil`. Здесь они собраны вместе с типичными ошибками.

## Коротко

Все паттерны запускаются целиком на RxJS 7.8.2.

## Ключевые идеи

- Состояние — это `scan` по потоку действий.
- Поиск: `debounceTime`, `distinctUntilChanged`, `switchMap`.
- Каждая долгая подписка должна заканчиваться.
- `takeUntil` ставят в конец.
- Побочные эффекты — в `tap`, не в `map`.

## Минимальный пример

```ts
import { catchError, debounceTime, distinctUntilChanged, filter, map, merge, NEVER, of, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  const type = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const input$ = merge(type(0, 'r'), type(100, 'rx'), type(200, 'rxj'), type(900, 'rxj '), type(1500, 'boom'), type(2000, 'rxjs'), NEVER); // an input field never completes

  const search = (q: string) =>
    timer(100).pipe(
      map(() => {
        if (q === 'boom') throw new Error('500');
        return `results for ${q}`;
      }),
    );

  input$
    .pipe(
      map((text) => text.trim()),
      filter((text) => text.length >= 2),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap((q) => search(q).pipe(catchError(() => of(`failed for ${q}`)))),
    )
    .subscribe((v) => log(v));
});
```

```text
600 results for rxj
1900 failed for boom
2400 results for rxjs
```

## Когда использовать и когда нет

| Задача | Паттерн |
|---|---|
| Небольшое состояние | `BehaviorSubject` или `scan` |
| Поиск по вводу | `debounceTime` + `switchMap` |
| Опрос статуса | `timer` + `exhaustMap` + `takeWhile` |
| Остановка вместе с компонентом | `takeUntil` |
| Кэш по ключу | `Map` и `shareReplay` |
| Один запрос без отмены | `async`/`await` проще |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | состояние, поиск, опрос, отписка |
| [2. Продвинутая теория](advanced.ru.md) | кэш, утечки, переход на новые версии |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 12-patterns-and-pitfalls level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 12-patterns-and-pitfalls level 6` |

## Связанные материалы

- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md)
- [Angular: RxJS в Angular](../../../angular/modules/10-rxjs-in-angular/overview.ru.md)

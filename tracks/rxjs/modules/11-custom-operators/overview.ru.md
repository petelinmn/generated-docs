---
title: "11 · Свои операторы и устройство"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 11-custom-operators
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 11 · Свои операторы и устройство

🌐 **Русский** · [English](overview.en.md)

> Оператор — это обычная функция из `Observable` в `Observable`. Чаще всего свой оператор собирают из готовых через `pipe`, а `new Observable` нужен, когда готовых не хватает, и тогда за контракт отвечаете вы.

## Коротко

Состояние на подписку, освобождение ресурсов, порядок подписки и перегрузка показаны на RxJS 7.8.2.

## Ключевые идеи

- Композиция через `pipe` — первый выбор.
- Состояние создаётся на каждую подписку.
- Функция очистки освобождает ресурсы.
- После `complete` и `error` уведомлений нет.
- RxJS проталкивает значения: перегрузку решают операторы.

## Минимальный пример

```ts
import { filter, from, map, type OperatorFunction, pipe, toArray } from 'rxjs';

// A custom operator is usually just a named pipe().
const lengthsAbove = (min: number): OperatorFunction<string, number> =>
  pipe(
    map((s: string) => s.length),
    filter((n) => n > min),
  );

from(['a', 'abc', 'abcde'])
  .pipe(lengthsAbove(2), toArray())
  .subscribe((v) => console.log(v.join(' ')));
```

```text
3 5
```

## Когда использовать и когда нет

| Задача | Способ |
|---|---|
| Повторяющаяся цепочка | `pipe(...)` |
| Нужно состояние | `defer` или `new Observable` |
| Новый источник событий | `new Observable`, `fromEventPattern` |
| Слишком быстрый поток | `throttle`, `sample`, `buffer`, `exhaustMap` |
| Потребитель управляет темпом | асинхронный итератор, не RxJS |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | композиция и new Observable |
| [2. Продвинутая теория](advanced.ru.md) | teardown, backpressure, контракт |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 11-custom-operators level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 11-custom-operators level 6` |

## Связанные материалы

- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [10 · Планировщики](../../modules/10-schedulers/overview.ru.md)
- [Итераторы и генераторы](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)

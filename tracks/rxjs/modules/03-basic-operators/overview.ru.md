---
title: "03 · Базовые операторы"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 03-basic-operators
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 03 · Базовые операторы

🌐 **Русский** · [English](overview.en.md)

> Оператор — это функция, которая получает один поток и возвращает новый. `pipe` соединяет их в конвейер, который начинает работать только при подписке.

## Коротко

Преобразование, фильтрация, накопление и ограничение потока проверены запуском на RxJS 7.8.2.

## Ключевые идеи

- Операторы не меняют источник, а создают новый поток.
- Каждое значение проходит весь конвейер, прежде чем пойдёт следующее.
- `scan` выдаёт промежуточные результаты, `reduce` — только итог.
- `take` и `takeUntil` завершают поток и освобождают источник.
- Исключение в операторе превращается в уведомление `error`.

## Минимальный пример

```ts
import { filter, map, of } from 'rxjs';

const source$ = of(1, 2, 3, 4, 5);
const squaresOfOdd$ = source$.pipe(
  filter((x) => x % 2 === 1),
  map((x) => x * x),
);

squaresOfOdd$.subscribe((v) => console.log(v));
source$.subscribe((v) => console.log('source is unchanged:', v));
```

```text
1
9
25
source is unchanged: 1
source is unchanged: 2
source is unchanged: 3
source is unchanged: 4
source is unchanged: 5
```

## Когда использовать и когда нет

| Задача | Оператор |
|---|---|
| Преобразовать значение | `map` |
| Отсеять | `filter` |
| Посмотреть, не меняя | `tap` |
| Накапливать состояние | `scan` |
| Ограничить количество или время жизни | `take`, `takeUntil` |
| Убрать повторы подряд | `distinctUntilChanged` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | pipe, map, filter, scan, take |
| [2. Продвинутая теория](advanced.ru.md) | takeUntil, distinct, ленивость конвейера |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 03-basic-operators level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 03-basic-operators level 6` |

## Связанные материалы

- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Массивы и коллекции в JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.ru.md)
- [RxJS: операторы времени](../04-time-operators/overview.ru.md)
- [RxJS: комбинирование потоков](../05-combination/overview.ru.md)

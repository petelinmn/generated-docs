---
title: "07 · Subject и разделение потока"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 07-subjects-and-sharing
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 07 · Subject и разделение потока

🌐 **Русский** · [English](overview.en.md)

> `Subject` — это одновременно `Observable` и наблюдатель: в него можно писать, и все подписчики получают одно и то же. На нём построены `share` и `shareReplay`, позволяющие не запускать источник заново для каждого подписчика.

## Коротко

Разновидности `Subject`, холодные и горячие источники и настройки разделения проверены на RxJS 7.8.2.

## Ключевые идеи

- Холодный `Observable` запускает производителя на каждую подписку.
- `Subject` раздаёт значения всем текущим подписчикам.
- `BehaviorSubject` хранит текущее значение.
- `share` держит один запуск, пока есть подписчики.
- `shareReplay` ещё и повторяет последние значения.

## Минимальный пример

```ts
import { BehaviorSubject } from 'rxjs';

const theme$ = new BehaviorSubject('light'); // needs an initial value

theme$.subscribe((v) => console.log('A', v));
theme$.next('dark');
theme$.subscribe((v) => console.log('B', v)); // gets the current value at once
console.log('value:', theme$.value);
```

```text
A light
A dark
B dark
value: dark
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| События без состояния | `Subject` |
| Состояние с текущим значением | `BehaviorSubject` |
| История для опоздавших | `ReplaySubject` |
| Один запрос на нескольких подписчиков | `share`, `shareReplay` |
| Ручной момент запуска | `connectable` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Subject, BehaviorSubject, hot и cold |
| [2. Продвинутая теория](advanced.ru.md) | share, shareReplay, connectable |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 07-subjects-and-sharing level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 07-subjects-and-sharing level 6` |

## Связанные материалы

- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [Замыкания](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- [RxJS: обработка ошибок](../08-error-handling/overview.ru.md)
- [RxJS: паттерны и подвохи](../12-patterns-and-pitfalls/overview.ru.md)
- [Angular: сигналы](../../../angular/modules/03-signals/overview.ru.md)

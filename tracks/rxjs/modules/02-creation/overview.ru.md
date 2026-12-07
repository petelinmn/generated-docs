---
title: "02 · Создание потоков"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 02-creation
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 02 · Создание потоков

🌐 **Русский** · [English](overview.en.md)

> Функции создания превращают значения, коллекции, события, таймеры и колбэки в `Observable`. Выбор функции определяет, когда выполнится работа и как отменить подписку.

## Коротко

`of`, `from`, `fromEvent`, таймеры, `defer`, колбэки и `fromFetch` проверены запуском на RxJS 7.8.2.

## Ключевые идеи

- `of` отдаёт аргументы, `from` разбирает коллекцию или промис.
- `fromEvent` добавляет слушателя при подписке и убирает при отписке.
- `interval` и `timer` не завершаются сами, кроме одноразового `timer`.
- `defer` откладывает создание до подписки.
- Промис и аргументы `of` вычисляются сразу.

## Минимальный пример

```ts
import { from, of } from 'rxjs';

const show = (label: string) => (value: unknown) => console.log(label, value);

of(1, 2, 3).subscribe(show('of'));
of([1, 2, 3]).subscribe(show('of(array)')); // the array is one value
from([1, 2, 3]).subscribe(show('from'));
from('hi').subscribe(show('from(string)'));
from(new Map([['a', 1]])).subscribe(show('from(map)'));
```

```text
of 1
of 2
of 3
of(array) [ 1, 2, 3 ]
from 1
from 2
from 3
from(string) h
from(string) i
from(map) [ 'a', 1 ]
```

## Когда использовать и когда нет

| Источник | Функция |
|---|---|
| Готовые значения | `of` |
| Массив, итерируемое, промис | `from` |
| События DOM или `EventEmitter` | `fromEvent` |
| Подписка через свои `add`/`remove` | `fromEventPattern` |
| Периодические значения | `interval`, `timer` |
| Отложить создание | `defer` |
| API с колбэком | `bindCallback`, `bindNodeCallback` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | of, from, fromEvent, таймеры |
| [2. Продвинутая теория](advanced.ru.md) | defer, колбэки, fetch, generate |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 02-creation level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 02-creation level 6` |

## Связанные материалы

- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [DOM и события в браузере](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [Итераторы и генераторы в JavaScript](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)
- [RxJS: базовые операторы](../03-basic-operators/overview.ru.md)
- [RxJS: операторы времени](../04-time-operators/overview.ru.md)

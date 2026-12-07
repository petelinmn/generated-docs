---
title: "10 · Планировщики"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 10-schedulers
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 10 · Планировщики

🌐 **Русский** · [English](overview.en.md)

> Планировщик решает, когда выполнить работу: синхронно, в микрозадаче, по таймеру или перед кадром отрисовки. По умолчанию большинство операторов синхронны, а временные используют `asyncScheduler`.

## Коротко

Порядок выполнения показан запуском в Node 24 на RxJS 7.8.2.

## Ключевые идеи

- RxJS сам по себе не асинхронен.
- `observeOn` переносит доставку значений.
- `subscribeOn` переносит момент подписки.
- `asap` — микрозадача, `async` — таймер.
- Передача планировщика делает код тестируемым.

## Минимальный пример

```ts
import { asapScheduler, asyncScheduler, queueScheduler } from 'rxjs';

asyncScheduler.schedule(() => console.log('async (macrotask)'));
asapScheduler.schedule(() => console.log('asap (microtask)'));
Promise.resolve().then(() => console.log('promise (microtask)'));
queueScheduler.schedule(() => console.log('queue (synchronous)'));
console.log('end of script');
```

```text
queue (synchronous)
end of script
asap (microtask)
promise (microtask)
async (macrotask)
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Отдать управление после подписки | `observeOn(asyncScheduler)` |
| Отложить старт источника | `subscribeOn` |
| Анимация | `animationFrames`, `animationFrameScheduler` |
| Глубокая рекурсия без переполнения | `queueScheduler` |
| Управление временем в тестах | `TestScheduler`, `VirtualTimeScheduler` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | asyncScheduler, observeOn, subscribeOn |
| [2. Продвинутая теория](advanced.ru.md) | очереди задач, рекурсия, свой планировщик |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 10-schedulers level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 10-schedulers level 6` |

## Связанные материалы

- [09 · Тестирование потоков](../../modules/09-testing/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)
- [RxJS: свои операторы и устройство](../11-custom-operators/overview.ru.md)

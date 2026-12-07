---
title: "01 · Observable и подписки"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 01-observables-and-subscriptions
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 01 · Observable и подписки

🌐 **Русский** · [English](overview.en.md)

> `Observable` — это описание того, как получать значения. Ничего не происходит, пока на него не подписались; подписка запускает отдельное выполнение и позволяет его отменить.

## Коротко

Подписка, завершение, ошибки, отписка и связь с промисами проверены запуском на RxJS 7.8.2.

## Ключевые идеи

- `Observable` ленив: каждый `subscribe` запускает производителя заново.
- Три вида уведомлений: `next`, `error`, `complete`; после двух последних ничего не приходит.
- Значения могут приходить синхронно или позже.
- Функция очистки (teardown) освобождает ресурсы.
- Отписка — это способ отмены, которого нет у `Promise`.

## Минимальный пример

```ts
import { Observable } from 'rxjs';

const numbers$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  subscriber.next(2);
  subscriber.complete();
  subscriber.next(3); // ignored: the stream has completed
});

numbers$.subscribe({
  next: (value) => console.log('next', value),
  error: (error) => console.log('error', error),
  complete: () => console.log('complete'),
});
```

```text
next 1
next 2
complete
```

## Когда использовать и когда нет

| Задача | Что взять |
|---|---|
| Один результат запроса | `Promise` и `await` |
| Много значений во времени | `Observable` |
| Нужна отмена и повтор | `Observable` |
| Библиотека уже отдаёт `Observable` | оставаться в нём до конца цепочки |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Observable, Observer, subscribe, отписка |
| [2. Продвинутая теория](advanced.ru.md) | teardown, промисы, необработанные ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 01-observables-and-subscriptions level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 01-observables-and-subscriptions level 6` |

## Связанные материалы

- [Замыкания в JavaScript](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
- [RxJS: создание потоков](../02-creation/overview.ru.md)
- [RxJS: базовые операторы](../03-basic-operators/overview.ru.md)
- [RxJS: Subject и разделение потока](../07-subjects-and-sharing/overview.ru.md)
- [RxJS: свои операторы и устройство](../11-custom-operators/overview.ru.md)

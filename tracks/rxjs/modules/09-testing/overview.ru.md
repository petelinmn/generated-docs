---
title: "09 · Тестирование потоков"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 09 · Тестирование потоков

🌐 **Русский** · [English](overview.en.md)

> Код на RxJS тестируют двумя способами: синхронные потоки — обычными сравнениями, а потоки со временем — в `TestScheduler`, где время виртуальное, а ожидания записываются marble-диаграммами.

## Коротко

Все тесты в модуле запускаются на `node:assert` и `TestScheduler` из RxJS 7.8.2; в проекте то же работает внутри любого тестового фреймворка.

## Ключевые идеи

- Синхронное проверяют без планировщика.
- В `run` один символ — одна миллисекунда.
- `cold` начинает при подписке, `hot` идёт сам.
- Проверять можно значения, время и подписки.
- Промисы не подчиняются виртуальному времени.

## Минимальный пример

```ts
import assert from 'node:assert/strict';
import { filter, map } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const source$ = cold('-a-b-c|', { a: 1, b: 2, c: 3 });
  const result$ = source$.pipe(
    filter((x) => x % 2 === 1),
    map((x) => x * 10),
  );

  expectObservable(result$).toBe('-a---c|', { a: 10, c: 30 });
});
console.log('passed');
```

```text
passed
```

## Когда использовать и когда нет

| Что проверяется | Способ |
|---|---|
| Преобразование значений | `toArray` и сравнение |
| Один результат | `firstValueFrom`, `lastValueFrom` |
| Задержки, `debounce`, повторы | `TestScheduler` |
| Отмену и отписку | `expectSubscriptions` |
| Настоящий HTTP | интеграционный тест |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | TestScheduler, marble-диаграммы |
| [2. Продвинутая теория](advanced.ru.md) | подписки, ошибки, асинхронный код |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 09-testing level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 09-testing level 6` |

## Связанные материалы

- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)
- [RxJS: планировщики](../10-schedulers/overview.ru.md)

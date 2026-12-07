---
title: "04 · Операторы времени"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 04-time-operators
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 04 · Операторы времени

🌐 **Русский** · [English](overview.en.md)

> Операторы времени управляют темпом: ждут паузы, пропускают лишнее, задерживают, собирают в пачки и ограничивают время ожидания.

## Коротко

Все временные диаграммы получены в виртуальном времени `TestScheduler` на RxJS 7.8.2.

## Ключевые идеи

- `debounceTime` ждёт тишины и отдаёт последнее значение.
- `throttleTime` пропускает первое и закрывается на заданный интервал.
- `auditTime` и `sampleTime` отдают последнее значение с разной точкой отсчёта.
- `bufferTime` и `bufferCount` собирают значения в массивы.
- `timeout` превращает молчание в ошибку или запасной поток.

## Минимальный пример

```ts
import { map, merge, debounceTime, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  events$.pipe(debounceTime(300)).subscribe(show('debounce'));
});
```

```text
 500 debounce "c"
 750 debounce "e"
 750 debounce complete
```

## Когда использовать и когда нет

| Задача | Оператор |
|---|---|
| Поиск по мере ввода | `debounceTime` |
| Защита от повторных кликов | `throttleTime` |
| Обновлять интерфейс не чаще интервала | `auditTime` |
| Снимать показания по часам | `sampleTime` |
| Отправлять пачками | `bufferTime` |
| Не ждать вечно | `timeout` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | debounceTime, throttleTime, delay |
| [2. Продвинутая теория](advanced.ru.md) | audit, sample, timeout, буферы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 04-time-operators level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 04-time-operators level 6` |

## Связанные материалы

- [03 · Базовые операторы](../../modules/03-basic-operators/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Цикл событий в JavaScript](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)
- [RxJS: комбинирование потоков](../05-combination/overview.ru.md)
- [RxJS: операторы высшего порядка](../06-higher-order-mapping/overview.ru.md)
- [RxJS: тестирование потоков](../09-testing/overview.ru.md)
- [RxJS: планировщики](../10-schedulers/overview.ru.md)

---
title: "04 · Операторы времени: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Операторы времени: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Метки времени

```ts
import { map, merge, take, timeInterval, timestamp, timer } from 'rxjs';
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
  events$.pipe(take(3), timeInterval()).subscribe(show('interval'));
  events$.pipe(take(2), timestamp()).subscribe(show('timestamp'));
});
```

```text
   0 interval {"value":"a","interval":0}
   0 timestamp {"value":"a","timestamp":0}
 100 interval {"value":"b","interval":100}
 100 timestamp {"value":"b","timestamp":100}
 100 timestamp complete
 200 interval {"value":"c","interval":100}
 200 interval complete
```

## Окна

Операторы `window…` похожи на `buffer…`, но отдают не массивы, а потоки: значения можно обрабатывать по мере поступления.

```ts
import { map, merge, mergeMap, toArray, windowTime, timer } from 'rxjs';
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
  events$
    .pipe(
      windowTime(400), // emits Observables, not arrays
      mergeMap((window$) => window$.pipe(toArray())),
    )
    .subscribe(show('window'));
});
```

```text
 400 window ["a","b","c"]
 750 window ["d","e"]
 750 window complete
```

## Справочник

| Оператор | Интервал начинается | Что отдаёт | При завершении источника |
|---|---|---|---|
| `debounceTime` | заново с каждым значением | последнее после паузы | отдаёт отложенное |
| `throttleTime` | с пропущенного значения | первое (по настройке и последнее) | завершается |
| `auditTime` | с первого значения после паузы | последнее в конце интервала | отдаёт отложенное в конце интервала |
| `sampleTime` | по часам с подписки | последнее новое | остаток теряется |
| `delay` | для каждого значения | то же, позже | после задержанных |
| `bufferTime` | по часам | массив за интервал | отдаёт остаток |
| `timeout` | между значениями | значения или ошибка `TimeoutError` | завершается |

У `debounce`, `throttle`, `audit`, `sample` есть формы, где длительность задаётся потоком. Все операторы времени принимают планировщик — это позволяет тестам управлять часами.

## Подвохи

- `debounceTime` на непрерывном потоке не выдаст ничего, пока не появится пауза.
- `throttleTime` по умолчанию теряет последнее значение серии.
- `delay` не задерживает ошибку: она доходит сразу.
- `bufferTime` в тишине выдаёт пустые массивы.
- `timeout` отменяет источник: запрос будет прерван, если источник это умеет.
- Операторы времени после `toArray` или `reduce` бессмысленны: значение одно.
- Фоновая вкладка браузера замедляет таймеры.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что отдаёт `debounceTime`?</summary>

Последнее значение после паузы.

→ [основы](basics.ru.md#debouncetime)

</details>

<details><summary>2. Что отдаёт `throttleTime` по умолчанию?</summary>

Первое значение интервала.

→ [основы](basics.ru.md#throttletime)

</details>

<details><summary>3. Меняет ли `delay` интервалы между значениями?</summary>

Нет.

→ [основы](basics.ru.md#delay)

</details>

<details><summary>4. Чем `bufferCount` отличается от `bufferTime`?</summary>

Закрывает буфер по числу элементов.

→ [основы](basics.ru.md#буферы)

</details>

<details><summary>5. Чем `auditTime` отличается от `sampleTime`?</summary>

Началом отсчёта интервала.

→ [продвинутая](advanced.ru.md#audittime-и-sampletime)

</details>

<details><summary>6. Что делает `timeout` с `with`?</summary>

Переключается на запасной поток.

→ [продвинутая](advanced.ru.md#timeout)

</details>

<details><summary>7. Чем `first` отличается от `each`?</summary>

Ограничивает только ожидание первого значения.

→ [продвинутая](advanced.ru.md#timeout)

</details>

<details><summary>8. Зачем `filter` после `bufferTime`?</summary>

Убрать пустые пачки.

→ [продвинутая](advanced.ru.md#пакетная-обработка)

</details>

<details><summary>9. Чем `windowTime` отличается от `bufferTime`?</summary>

Отдаёт потоки, а не массивы.

→ [эксперт](expert.ru.md#окна)

</details>

<details><summary>10. Как тестировать операторы времени?</summary>

Виртуальными часами планировщика.

→ [эксперт](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Базовые операторы](../../modules/03-basic-operators/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Цикл событий в JavaScript](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md)

## Источники

- [debounceTime](https://rxjs.dev/api/operators/debounceTime)
- [throttleTime](https://rxjs.dev/api/operators/throttleTime)
- [auditTime](https://rxjs.dev/api/operators/auditTime)
- [sampleTime](https://rxjs.dev/api/operators/sampleTime)
- [timeout](https://rxjs.dev/api/operators/timeout)
- [bufferTime](https://rxjs.dev/api/operators/bufferTime)

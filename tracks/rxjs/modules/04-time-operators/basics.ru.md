---
title: "04 · Операторы времени: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 04 · Операторы времени: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Операторы из [модуля 03](../03-basic-operators/basics.ru.md) работали со значениями, а не с моментами их прихода. Реальные события — ввод текста, прокрутка, ответы сервера — важны именно по времени. К концу модуля читатель умеет:

- ждать паузы в событиях (`debounceTime`) и ограничивать частоту (`throttleTime`, `auditTime`);
- задерживать значения (`delay`, `delayWhen`) и собирать их в пачки (`bufferTime`, `bufferCount`);
- ставить предел ожидания (`timeout`) и проверять код со временем в виртуальных часах `TestScheduler`.

## Модель: светофор и лифт

`debounceTime` — лифт, который не закрывает двери, пока заходят люди: он едет, только когда за заданное время никто не вошёл. `throttleTime` — турникет: пропускает одного, затем закрыт на период. `auditTime` — турникет, который по истечении периода пропускает последнего ожидавшего. **Виртуальное время** (`TestScheduler.run`) — часы, где «секунды» пролетают мгновенно: тест не ждёт реального времени.

```mermaid
flowchart LR
  K["keys: s, se, sea, sear"] --> D["debounceTime 300: wait for silence"]
  D --> R["one request: sear"]
```

## Как читать примеры

Источник `events$` в примерах один и тот же: значения в 0, 100, 200, 700 и 750 мс. Число слева — виртуальное время.

## debounceTime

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

`c` вышло через 300 мс тишины. `e` — в момент завершения источника: отложенное значение не теряется.

## throttleTime

```ts
import { map, merge, throttleTime, timer } from 'rxjs';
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
  events$.pipe(throttleTime(300)).subscribe(show('throttle'));
});
```

```text
   0 throttle "a"
 700 throttle "d"
 750 throttle complete
```

С опцией `trailing` отдаётся и последнее значение интервала:

```ts
import { map, merge, asyncScheduler, throttleTime, timer } from 'rxjs';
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
    .pipe(throttleTime(300, asyncScheduler, { leading: true, trailing: true }))
    .subscribe(show('leading+trailing'));
});
```

```text
   0 leading+trailing "a"
 300 leading+trailing "c"
 700 leading+trailing "d"
1000 leading+trailing "e"
1000 leading+trailing complete
```

## delay

```ts
import { map, merge, delay, delayWhen, timer } from 'rxjs';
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
  events$.pipe(delay(1000)).subscribe(show('delay'));
  events$
    .pipe(delayWhen((v) => timer(v < 'c' ? 500 : 0)))
    .subscribe(show('delayWhen'));
});
```

```text
 200 delayWhen "c"
 500 delayWhen "a"
 600 delayWhen "b"
 700 delayWhen "d"
 750 delayWhen "e"
 750 delayWhen complete
1000 delay "a"
1100 delay "b"
1200 delay "c"
1700 delay "d"
1750 delay "e"
1750 delay complete
```

`delay` сохраняет интервалы между значениями, `delayWhen` задерживает каждое по-своему и может менять порядок.

## Буферы

```ts
import { map, merge, bufferCount, bufferTime, timer } from 'rxjs';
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
  events$.pipe(bufferTime(400)).subscribe(show('bufferTime'));
  events$.pipe(bufferCount(2)).subscribe(show('bufferCount'));
});
```

```text
 100 bufferCount ["a","b"]
 400 bufferTime ["a","b","c"]
 700 bufferCount ["c","d"]
 750 bufferTime ["d","e"]
 750 bufferTime complete
 750 bufferCount ["e"]
 750 bufferCount complete
```

## Сценарий: строка поиска

Пользователь набирает «search», а сервис должен отправлять запросы разумно. Одни и те же нажатия клавиш пропускаются через `debounceTime`, `throttleTime` и `auditTime`, а медленный ответ ограничивается `timeout`. Время виртуальное (`TestScheduler`): прогон мгновенный и воспроизводимый.

```ts
import { auditTime, catchError, debounceTime, distinctUntilChanged, map, merge, of, throttleTime, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

  // Keystrokes in a search box: the text after each key press
  const typing$ = merge(at(0, 's'), at(80, 'se'), at(160, 'sea'), at(240, 'sear'), at(900, 'searc'), at(960, 'search'));

  // Without limiting: one request per key press
  typing$.subscribe((q) => console.log(now(), 'every key  ->', q));

  // debounceTime: ask only after 300 ms of silence
  typing$
    .pipe(debounceTime(300), distinctUntilChanged())
    .subscribe((q) => console.log(now(), 'debounced  ->', q));

  // throttleTime: at most one value per 500 ms, the first one wins
  typing$.pipe(throttleTime(500)).subscribe((q) => console.log(now(), 'throttled  ->', q));

  // auditTime: at most one value per 500 ms, the last one in the window wins
  typing$.pipe(auditTime(500)).subscribe((q) => console.log(now(), 'audited    ->', q));

  // timeout: an answer must arrive within 200 ms
  at(300, 'slow answer')
    .pipe(
      timeout(200),
      catchError((e) => of(`failed: ${e.name}`)),
    )
    .subscribe((v) => console.log(now(), 'request    ->', v));
});
```

```text
   0 every key  -> s
   0 throttled  -> s
  80 every key  -> se
 160 every key  -> sea
 200 request    -> failed: TimeoutError
 240 every key  -> sear
 500 audited    -> sear
 540 debounced  -> sear
 900 every key  -> searc
 900 throttled  -> searc
 960 every key  -> search
 960 debounced  -> search
1400 audited    -> search
```

### Разбор

- Без ограничения уходит шесть запросов, по одному на нажатие. `debounceTime(300)` отправил два: `sear` после тишины в 300 мс (в момент 540) и `search` в момент 960, когда источник завершился и ожидавшее значение выдалось сразу. Это стандартное решение для поиска по мере ввода.
- `throttleTime(500)` пропускает первое значение окна и игнорирует остальные до его конца; `auditTime(500)` ждёт конца окна и выдаёт последнее. Первый подходит, когда важна быстрая реакция (кнопка, прокрутка), второй — когда нужно актуальное значение (позиция курсора).
- `timeout(200)` выбросил ошибку `TimeoutError`, потому что ответ пришёл через 300 мс; `catchError` превратил её в запасное значение. Без `catchError` ошибка дошла бы до подписчика и закрыла поток.
- `distinctUntilChanged` после `debounceTime` отбрасывает повторный запрос того же текста.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поиск по мере ввода | `debounceTime` + `distinctUntilChanged` | запрос на каждое нажатие |
| прокрутка, изменение размера, кнопка «отправить» | `throttleTime` (первое значение) | `debounceTime` (реакция только после паузы) |
| периодическая запись последнего значения (позиция мыши) | `auditTime`, `sampleTime` | `throttleTime` |
| пакетная отправка событий | `bufferTime`, `bufferCount` | запрос на каждое событие |
| предел ожидания ответа | `timeout` | бесконечное ожидание |
| тест кода со временем | `TestScheduler` | реальные `setTimeout` и `sleep` |

Сравнение с аналогами: `debounceTime` откладывает до паузы (может не выдать ничего при непрерывном потоке), `throttleTime` и `auditTime` выдают регулярно; `delay` сдвигает все значения на одно время. В JavaScript без RxJS то же делают вручную через `setTimeout`/`clearTimeout` ([цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/basics.ru.md)); библиотеки утилит (`lodash.debounce`) решают это для функций, но не для потоков.

## Попробуйте сами

1. Что выдаст сценарий, если заменить `debounceTime(300)` на `debounceTime(1000)`?
2. В чём разница между `throttleTime(500)` и `auditTime(500)` для значений `s`, `se`, `sea`?
3. Что произойдёт, если убрать `catchError` после `timeout(200)`?

<details>
<summary>Ответы</summary>

1. Одно значение «search» — в конце ввода: пауза между сериями (660 мс) короче 1000 мс, и обе серии сливаются в одну.
2. `throttleTime` выдаст `s` (первое в окне), `auditTime` — последнее значение окна (`sea`): первый реагирует сразу, второй — актуальностью.
3. Ошибка `TimeoutError` дойдёт до подписчика (в сценарии — без обработчика `error`, то есть необработанное исключение), и поток закроется.

</details>

## Итоги

- `debounceTime(t)` выдаёт значение после тишины в `t` мс; идеален для поиска по мере ввода.
- `throttleTime` пропускает первое значение окна, `auditTime` — последнее; оба ограничивают частоту.
- `delay` сдвигает значения, `bufferTime` и `bufferCount` собирают их в пачки.
- `timeout` превращает слишком долгое ожидание в ошибку, которую обрабатывают через `catchError`.
- `TestScheduler` проверяет время без реального ожидания.

**Дальше:** как объединять несколько потоков в один — в [модуле 05](../05-combination/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

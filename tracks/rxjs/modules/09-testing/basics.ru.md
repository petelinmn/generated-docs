---
title: "09 · Тестирование потоков: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 09 · Тестирование потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

[Потоки со временем](../04-time-operators/basics.ru.md) и [повторами](../08-error-handling/basics.ru.md) трудно проверить обычным тестом: он ждал бы реальные секунды и был бы нестабилен. К концу модуля читатель умеет:

- проверять синхронные потоки и результат через `firstValueFrom`/`lastValueFrom`;
- запускать код с таймерами в виртуальном времени (`TestScheduler.run`);
- читать и писать мраморные диаграммы (marble diagrams) для значений, горячих и холодных источников, подписок.

## Модель: плёнка вместо часов

Мраморная диаграмма — раскадровка потока: строка символов, где каждый кадр — одна миллисекунда виртуального времени. `TestScheduler` подменяет часы: таймеры «срабатывают» мгновенно, когда планировщик перематывает плёнку, поэтому тест на час ожидания занимает миллисекунды и всегда даёт одно и то же. Ожидаемый результат тоже записывается диаграммой, и планировщик сравнивает кадры.

```mermaid
flowchart LR
  I["input marble: hot('a-b 30ms c')"] --> U["code under test"]
  A["stub API: cold('---r|')"] --> U
  U --> E["expectObservable(...).toBe('- 24ms a 30ms b')"]
  E --> C["compare frame by frame"]
```

## Синхронный поток

```ts
import assert from 'node:assert/strict';
import { from, map, toArray } from 'rxjs';

// A synchronous stream needs no scheduler: collect and compare.
const result: number[][] = [];
from([1, 2, 3])
  .pipe(
    map((x) => x * 10),
    toArray(),
  )
  .subscribe((v) => result.push(v));

assert.deepStrictEqual(result, [[10, 20, 30]]);
console.log('passed');
```

```text
passed
```

## Через промисы

```ts
import assert from 'node:assert/strict';
import { delay, firstValueFrom, lastValueFrom, of, toArray } from 'rxjs';

assert.equal(await firstValueFrom(of('a', 'b')), 'a');
assert.deepStrictEqual(await lastValueFrom(of(1, 2).pipe(delay(10), toArray())), [1, 2]);
console.log('passed');
```

```text
passed
```

Тест должен дождаться результата: проверка внутри `subscribe` у асинхронного потока без ожидания может не выполниться вовсе.

## Виртуальное время

```ts
import { delay, of } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const started = performance.now();

scheduler.run(() => {
  of('done')
    .pipe(delay(60 * 60 * 1000)) // one hour
    .subscribe((v) => console.log(v, 'at virtual', scheduler.now(), 'ms'));
});

console.log('real time under a second:', performance.now() - started < 1000);
```

```text
done at virtual 3600000 ms
real time under a second: true
```

## Первая marble-диаграмма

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

`-` — один кадр (1 мс), буква — значение, `|` — завершение. `TestScheduler` получает функцию сравнения: в проекте это `expect(actual).toEqual(expected)` вашего фреймворка.

## Время в миллисекундах

```ts
import assert from 'node:assert/strict';
import { debounceTime } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const input$ = cold('a-b-c 100ms |');
  const output$ = input$.pipe(debounceTime(10));

  expectObservable(output$).toBe('14ms c 90ms |');
});
console.log('passed');
```

```text
passed
```

Запись `100ms` сдвигает на 100 кадров; сам символ значения тоже занимает кадр.

## Сценарий: тест строки поиска

Тестируется функция `search`: ввод проходит через `debounceTime`, `distinctUntilChanged` и `switchMap` к API. API передан параметром, поэтому тест подменяет его потоком-заглушкой, а время — виртуальное. Проверяются две вещи: результаты по времени и отмена устаревшего запроса.

```ts
import assert from 'node:assert/strict';
import { Observable, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

// The code under test: search-as-you-type. The API is a parameter, so a test can replace it.
function search(input$: Observable<string>, api: (q: string) => Observable<string>) {
  return input$.pipe(debounceTime(20), distinctUntilChanged(), switchMap(api));
}

function makeScheduler() {
  return new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));
}

// Test 1: a pause of 20 ms after "b" triggers one request; the answer takes 3 frames
makeScheduler().run(({ hot, cold, expectObservable }) => {
  const input$ = hot('a-b 30ms c', { a: 'a', b: 'ab', c: 'abc' });
  const api = (q: string) => cold('---r|', { r: `results for ${q}` });

  expectObservable(search(input$, api)).toBe('- 24ms a 30ms b', {
    a: 'results for ab',
    b: 'results for abc',
  });
});
console.log('test 1 passed');

// Test 2: a new query cancels the previous request (switchMap)
makeScheduler().run(({ hot, cold, expectObservable, expectSubscriptions }) => {
  const input$ = hot('a 25ms b', { a: 'a', b: 'ab' });
  const slow = cold('50ms r|', { r: 'late' });          // would answer 50 ms after the request
  const api = (q: string) => (q === 'a' ? slow : cold('r|', { r: 'fast' }));

  expectObservable(search(input$, api)).toBe('- 45ms r', { r: 'fast' });
  expectSubscriptions(slow.subscriptions).toBe('20ms ^ 25ms !');   // unsubscribed when "ab" arrived
});
console.log('test 2 passed');

// Test 3: a wrong expectation is reported as an AssertionError
try {
  makeScheduler().run(({ cold, expectObservable }) => {
    expectObservable(cold('-a|', { a: 1 })).toBe('-b|', { b: 2 });
  });
} catch (error) {
  console.log('test 3 failed as expected:', (error as Error).name);
}
```

```text
test 1 passed
test 2 passed
test 3 failed as expected: AssertionError
```

### Разбор

- Мраморная диаграмма записывает поток строкой: `-` — один кадр (1 мс), буква — значение, `|` — завершение, `Nms` — пропуск N кадров, `^` и `!` — подписка и отписка. `hot` задаёт горячий источник (события идут независимо от подписки), `cold` — холодный (запускается при подписке).
- Тест 1: `ab` дебаунсится до кадра 22, ответ заглушки идёт ещё 3 кадра и появляется на кадре 25; `abc` приходит на кадре 33, ответ — на 56. Часы не тратят реальное время.
- Тест 2: `expectSubscriptions` проверяет, что медленный запрос был подписан в кадре 20 и отписан в кадре 46, когда пришёл новый ввод: это и есть отмена в `switchMap`. Реальный ответ `late` не появился в результате.
- Тест 3 показывает, что неверное ожидание даёт `AssertionError` с различиями по кадрам: функция сравнения передаётся в конструктор `TestScheduler`, в проекте это `expect(actual).toEqual(expected)` вашего фреймворка.
- Зависимость (API) принимается параметром: без этого код нельзя проверить без сети.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| конечный синхронный поток | `toArray` и сравнение массива | `TestScheduler` (избыточно) |
| один результат асинхронного потока | `await firstValueFrom` / `lastValueFrom` | `subscribe` без ожидания |
| операторы со временем (`debounceTime`, `delay`, `retry` с задержкой) | `TestScheduler.run` и диаграммы | реальные `setTimeout` и `sleep` |
| проверка отмены и числа подписок | `expectSubscriptions` | флаг в побочном эффекте |
| сквозная проверка в браузере | E2E-инструменты | диаграммы |

Сравнение с аналогами: Юнит-тест с мраморными диаграммами быстр, детерминирован и проверяет **время**; тест с `await` проверяет только итог. Реальные таймеры (`jest.useFakeTimers`) подменяют часы глобально, но не знают о подписках и не дают диаграмм. Асинхронный код на `Promise` обычно тестируют `await` ([тесты JavaScript](../../../javascript/modules/15-testing/basics.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт в тесте 1, если заменить `debounceTime(20)` на `debounceTime(5)`?
2. Как изменить тест 2, чтобы проверить, что медленный запрос НЕ отменяется?
3. Зачем `search` принимает `api` параметром?

<details>
<summary>Ответы</summary>

1. Дебаунс срабатывает раньше: `a` и `ab` пройдут отдельно, результаты сместятся, а ожидаемая диаграмма перестанет совпадать, и тест сообщит о различиях по кадрам.
2. Заменить `switchMap` на `mergeMap` в `search` и ожидать оба значения (`late` и `fast`); подписка на `slow` не закончится на кадре 46.
3. Чтобы подставить заглушку: тест не должен ходить в сеть и зависеть от скорости сервера.

</details>

## Итоги

- Конечный синхронный поток проверяют `toArray`; асинхронный — `await firstValueFrom` или `lastValueFrom`.
- `TestScheduler.run` выполняет таймеры в виртуальном времени: быстро и детерминированно.
- Мраморная диаграмма: `-` кадр, буква значение, `|` завершение, `#` ошибка, `Nms` пропуск, `^`/`!` подписка и отписка.
- `hot` — горячий источник, `cold` — холодный; `expectObservable` и `expectSubscriptions` проверяют значения и подписки.
- Зависимости передаются параметрами, чтобы подменять их заглушками.

**Дальше:** как управлять тем, где и когда выполняются значения (планировщики), — в [модуле 10](../10-schedulers/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)

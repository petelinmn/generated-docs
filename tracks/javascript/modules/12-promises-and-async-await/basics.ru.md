---
title: "Промисы и async/await: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 12-promises-and-async-await
part: 2
tags: [promise, then, catch, finally, async-await, error-handling, thenable]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Промисы и async/await: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Функции](../04-functions/overview.ru.md), [11 · Итераторы и генераторы](../11-iterators-and-generators/overview.ru.md) · **Время:** ~3 ч

Все примеры запускались на Node.js 24.15; файлы лежат рядом с `package.json` (`{"type": "module"}`). Везде используется помощник:

```js
const sleep = (ms, v) => new Promise(r => setTimeout(r, ms, v));
```

## О чём этот модуль

Сетевой запрос, чтение файла и запрос к базе занимают время, а программа не должна стоять и ждать. Модуль объясняет промисы (promises) — объекты, представляющие результат, который появится позже, и синтаксис `async`/`await`, позволяющий писать такой код как обычный последовательный. Колбэки из [модуля 04](../04-functions/basics.ru.md) — старый способ получить результат позже; генераторы из [модуля 11](../11-iterators-and-generators/basics.ru.md) уже умеют приостанавливать функцию, и `await` устроен похожим образом.

К концу модуля читатель умеет:

- объяснить состояния промиса (ожидание, выполнен, отклонён) и цепочки `then`/`catch`/`finally`;
- писать `async`-функции и обрабатывать ошибки через `try/catch`;
- выбирать между последовательным и параллельным выполнением, `Promise.all`, `allSettled`, `race`, `any`;
- назвать порядок вывода синхронного кода, микрозадач и таймеров.

## Зачем это нужно

Чтение файла, сетевой запрос, таймер выполняются «в фоне», а результат приходит позже. Промис — единый способ описать такой результат и скомбинировать несколько операций, не вкладывая обратные вызовы друг в друга.

## Состояния промиса

Промис находится в одном из трёх состояний: ожидание (pending), выполнен (fulfilled), отклонён (rejected). Переход происходит один раз:

```js
const p = new Promise((res, rej) => { console.log('executor sync'); res(1); res(2); rej(new Error('x')); });
console.log(p);
p.then(v => console.log('then', v));
console.log('after then registered');
```

```text
executor sync
Promise { 1 }
after then registered
then 1
```

- Функция-исполнитель (executor) выполняется **синхронно**, сразу при создании.
- Повторные `res(2)` и `rej(...)` игнорируются: первое значение — `1`.
- Обработчик `then` вызван **после** синхронного кода (`after then registered` напечатано раньше `then 1`), даже если промис уже выполнен.
- Исключение в исполнителе превращается в отклонение: `new Promise(() => { throw new Error('executor throws') }).catch(...)` перехватывает его.

## then, catch, finally

```js
Promise.resolve(1)
  .then(v => v + 1)
  .then(v => { throw new Error('boom ' + v) })
  .then(() => console.log('skipped'))
  .catch(e => { console.log('caught', e.message); return 'rec' })
  .then(v => console.log('after catch', v))
  .finally(() => console.log('finally'));
```

```text
caught boom 2
after catch rec
finally
```

- `then` возвращает **новый** промис: значение, которое вернул обработчик, становится его результатом.
- Исключение в обработчике отклоняет следующий промис; цепочка пропускает `then` без обработчика ошибок (`skipped` не напечатано) до ближайшего `catch`.
- После `catch` цепочка продолжается: `catch` вернул `'rec'`, и следующий `then` получил его.
- `finally` выполняется в любом случае и не получает значение; результат цепочки он не меняет.

Если обработчик возвращает промис, цепочка ждёт его (результат «выпрямляется»):

```js
Promise.resolve().then(() => Promise.resolve('flat')).then(v => console.log(v));
```

```text
flat
```

## async и await

`async function` всегда возвращает промис. Внутри `await` приостанавливает функцию, пока промис не завершится, и возвращает его значение (или бросает ошибку):

```js
async function f() { return 1 }
console.log(f() instanceof Promise, Object.prototype.toString.call(f));
async function bad() { throw new Error('async boom') }
async function useTry() { try { await bad() } catch (e) { return 'handled ' + e.message } finally { console.log('fin') } }
useTry().then(console.log);
```

```text
true [object AsyncFunction]
fin
handled async boom
```

- Значение `return` оборачивается в промис; `throw` внутри — отклонённый промис.
- Ошибки ловятся обычным `try/catch/finally`.
- `await` можно применить к любому значению: не-промис возвращается как есть, а thenable (объект с методом `then`) ждётся (`await 5` → `5`).
- `await` допустим только внутри `async`-функции или на верхнем уровне ES-модуля ([модуль 09](../09-modules/basics.ru.md#await-на-верхнем-уровне)).

## Последовательно и одновременно

Два `await` подряд выполняются **по очереди**; запустить операции одновременно можно, начав обе до первого `await`:

```js
const t = async (ms, tag) => { await sleep(ms); return tag };
let t0 = Date.now(); await t(30, 'a'); await t(30, 'b'); const seq = Date.now() - t0;
t0 = Date.now(); await Promise.all([t(30, 'a'), t(30, 'b')]); const par = Date.now() - t0;
console.log('seq>=55', seq >= 55, 'par<55', par < 55);
```

```text
seq>=55 true par<55 true
```

Последовательно — около 60 мс, одновременно — около 30 мс (границы в выводе нестрогие, точное время зависит от машины). Подробнее — [продвинутая теория](advanced.ru.md#последовательно-и-параллельно).

## Аналогия: талон в очереди

Промис — талон из электронной очереди: услуга ещё не оказана, но у вас на руках талон, по которому её получат позже. Талон может «сработать» (выполнен) или «отказать» (отклонён), и на каждое из двух событий можно заранее оставить инструкцию (`then`, `catch`). `await` — «подожду у окошка этого талона, а все остальные дела пока идут своим чередом». Пока вы ждёте один талон, другие уже могут обслуживаться: именно поэтому три запроса надо брать одновременно, а не по очереди.

```mermaid
gantt
    dateFormat X
    axisFormat %L
    section sequential
    cart     :0, 100
    user     :100, 200
    shipping :200, 300
    section parallel
    cart     :0, 100
    user     :0, 100
    shipping :0, 100
```

## Сценарий: загрузка страницы оформления заказа

Для страницы нужны корзина, пользователь и способ доставки; каждый запрос занимает около 100 мс (имитация через `setTimeout`). Файл `checkout.js` загружает их последовательно и параллельно, показывает поведение при ошибке, `race` и `any`, порядок вывода и типичные ловушки. Время округлено до 50 мс, чтобы вывод не зависел от случайных колебаний:

```js
// Promises and async/await: loading data for a checkout page.
const sleep = (ms, value, fail) => new Promise((resolve, reject) =>
  setTimeout(() => (fail ? reject(new Error(fail)) : resolve(value)), ms));

const t0 = Date.now();
const since = () => `${Math.round((Date.now() - t0) / 50) * 50}ms`;

const getCart = () => sleep(100, { id: 1, items: 2 });
const getUser = () => sleep(100, { name: 'Ann' });
const getShipping = () => sleep(100, { method: 'courier' });

// sequential: three awaits one after another
const a = await getCart(); const b = await getUser(); const c = await getShipping();
console.log('sequential:', since(), [a.items, b.name, c.method]);

// parallel: start all, then wait together
const t1 = Date.now();
const [cart, user, ship] = await Promise.all([getCart(), getUser(), getShipping()]);
console.log('parallel:  ', `${Math.round((Date.now() - t1) / 50) * 50}ms`, [cart.items, user.name, ship.method]);

// a failure: Promise.all rejects at once; allSettled reports every result
const calls = [getCart(), sleep(50, null, 'payment service down'), getUser()];
try { await Promise.all(calls); } catch (e) { console.log('all rejected:', e.message); }
const settled = await Promise.allSettled([getCart(), sleep(50, null, 'payment service down')]);
console.log(settled.map((r) => r.status), settled[1].reason.message);

// race and any
console.log(await Promise.race([sleep(100, 'slow'), sleep(50, 'fast')]), await Promise.any([sleep(50, null, 'x'), sleep(100, 'backup')]));
try { await Promise.any([sleep(10, null, 'a'), sleep(10, null, 'b')]); } catch (e) { console.log(e.constructor.name, e.errors.map((x) => x.message)); }

// errors: a forgotten await and the order of logs
async function risky() { throw new Error('boom'); }
const p = risky();            // not awaited: the error is still a pending rejection
await p.catch((e) => console.log('caught later:', e.message));
console.log('1 sync');
setTimeout(() => console.log('4 timer'), 0);
Promise.resolve().then(() => console.log('3 microtask'));
(async () => { console.log('2 sync part of async fn'); await null; console.log('3b after await'); })();
await sleep(20);

// timeout pattern
const withTimeout = (promise, ms) => Promise.race([promise, new Promise((_, rej) => setTimeout(() => rej(new Error(`timeout after ${ms}ms`)), ms))]);
try { await withTimeout(sleep(200, 'late'), 50); } catch (e) { console.log(e.message); }

// async functions always return promises; await in a forEach does not wait
console.log(risky.constructor.name, (async () => 1)() instanceof Promise);
const out = [];
[1, 2, 3].forEach(async (n) => { await sleep(10); out.push(n); });
console.log('after forEach:', out.length);
await sleep(50);
console.log('later:', out);
```

```text
sequential: 300ms [ 2, 'Ann', 'courier' ]
parallel:   100ms [ 2, 'Ann', 'courier' ]
all rejected: payment service down
[ 'fulfilled', 'rejected' ] payment service down
fast backup
AggregateError [ 'a', 'b' ]
caught later: boom
1 sync
2 sync part of async fn
3 microtask
3b after await
4 timer
timeout after 50ms
AsyncFunction true
after forEach: 0
later: [ 1, 2, 3 ]
```

### Разбор

- Последовательные `await` заняли `300ms`: каждый следующий запрос начинается только после ответа предыдущего. `Promise.all([...])` запускает три запроса сразу и ждёт их вместе: `100ms`. Если запросы независимы, всегда выбирают параллельный вариант; последовательный нужен, когда запрос зависит от результата предыдущего.
- `Promise.all` отклоняется при первой ошибке (`payment service down`), результаты остальных теряются, а сами запросы продолжают выполняться. `Promise.allSettled` ждёт все и возвращает статус каждого (`fulfilled`/`rejected`) — подходит для независимых необязательных данных. `Promise.race` возвращает самый быстрый результат (`fast`), `Promise.any` — первый успешный (`backup`), а если не успел ни один, бросает `AggregateError` со списком ошибок в `errors`.
- `async`-функция всегда возвращает промис: `risky()` без `await` не бросает ошибку сразу, а возвращает отклонённый промис. Если на него не навесить `catch`, Node.js завершит процесс с ошибкой необработанного отклонения (unhandled rejection). Поэтому каждый промис либо ожидается через `await`, либо получает `.catch`.
- Порядок вывода: сначала синхронный код (`1 sync`, `2 sync part of async fn` — часть `async`-функции до первого `await` выполняется синхронно), затем микрозадачи (`3 microtask`, `3b after await` — колбэки `then` и продолжения после `await`), и только потом таймеры (`4 timer`, даже с задержкой 0). Подробнее об очередях — в [модуле 13](../13-event-loop-and-concurrency/basics.ru.md).
- Таймаут строится через `Promise.race` с промисом, который отклоняется через `ms`: результат — ошибка `timeout after 50ms`. Сам медленный запрос при этом не отменяется (для отмены нужен `AbortController`, [модуль 13](../13-event-loop-and-concurrency/basics.ru.md)).
- Ловушка `forEach(async ...)`: `forEach` не ждёт возвращаемые промисы, поэтому сразу после него `out.length` равно `0`, а результаты появляются позже. Для последовательного ожидания берут `for...of` с `await`, для параллельного — `await Promise.all(items.map(async ...))`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| независимые запросы | `await Promise.all([...])` | время самого долгого |
| запрос зависит от предыдущего | последовательные `await` | порядок |
| нужны все результаты, ошибки терпимы | `Promise.allSettled` | статус каждого |
| взять самый быстрый ответ | `Promise.race` | первый завершившийся |
| взять первый успешный | `Promise.any` | игнорирует отказы |
| ограничить время | `race` с таймером или `AbortSignal.timeout` | нет вечного ожидания |
| обработка массива | `for...of` с `await` или `Promise.all(map)` | не `forEach` |
| очень много задач | пакетами с лимитом | не перегрузить сервис |

Сравнение: `async`/`await` в JavaScript, C# (`Task`) и Python (`asyncio`) выглядят похоже ([Python: asyncio](../../../python/modules/14-asyncio/basics.ru.md)), но промис в JavaScript начинает работу сразу при создании, а корутина Python — только когда её запустят или дождутся. Поток в JavaScript один, и параллелизм здесь означает ожидание нескольких операций ввода-вывода одновременно, а не вычисления на нескольких ядрах (для них нужны worker-потоки, [модуль 13](../13-event-loop-and-concurrency/basics.ru.md)).

## Попробуйте сами

1. Что выведет `await Promise.all([])` и `await Promise.race([])`?
2. Замените `Promise.all` на три отдельных `await` без `Promise.all`, но запустите вызовы заранее: `const p1 = getCart(), p2 = getUser(); await p1; await p2;`. Сколько будет длиться?
3. Что произойдёт, если `risky()` вызвать без `await` и без `.catch`?

<details>
<summary>Ответы</summary>

1. `Promise.all([])` сразу выполняется пустым массивом `[]`, а `Promise.race([])` никогда не завершится: ждать нечего, вечное ожидание.
2. Около 100 мс: промис начинает работу при создании, поэтому оба запроса идут одновременно, а `await` лишь ждёт их по очереди.
3. Промис отклоняется без обработчика, и Node.js завершает процесс с ошибкой `unhandledRejection` (код выхода 1).

</details>

## Ошибки новичков

- ❌ Забыть `await` и работать с промисом как со значением → ✅ `await` или `.then`.
- ❌ Оставить промис без `catch` → ✅ обрабатывать ошибки (иначе процесс завершится).
- ❌ Вложенные `then` («лесенка») → ✅ плоская цепочка или `async`/`await`.
- ❌ `await` по очереди для независимых операций → ✅ `Promise.all`.
- ❌ Считать, что `finally` меняет результат → ✅ он только выполняет действие.
- ❌ Рассчитывать, что код в `then` выполнится сразу → ✅ он выполняется после синхронного кода.

## Итоги

- Промис — результат, который появится позже: ожидание, выполнен или отклонён.
- `async`-функция всегда возвращает промис; `await` приостанавливает её без блокировки потока, ошибки ловятся `try/catch`.
- Независимые операции запускают вместе (`Promise.all`), а не по очереди; `allSettled`, `race`, `any` покрывают остальные сценарии.
- Порядок: синхронный код, микрозадачи, таймеры.
- Каждый промис нужно ожидать или обрабатывать; `forEach(async ...)` ожидания не даёт.

**Дальше:** в сценарии порядок `sync → микрозадача → таймер` пришлось принять на веру. Как устроены очереди и цикл событий, как отменять операции и считать на нескольких ядрах, объясняет [модуль 13](../13-event-loop-and-concurrency/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — комбинаторы, таймаут, отмена, пул, повтор
- Ранее: [11 · Итераторы и генераторы](../11-iterators-and-generators/advanced.ru.md#асинхронные-итераторы-и-генераторы)

## Источники

- [MDN: Using promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)
- [MDN: Promise](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise)
- [MDN: async function](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/async_function)
- [MDN: await](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/await)

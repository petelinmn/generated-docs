---
title: "Цикл событий и параллелизм: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 13-event-loop-and-concurrency
part: 2
tags: [event-loop, call-stack, macrotask, microtask, set-timeout, set-immediate, next-tick, blocking]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Цикл событий и параллелизм: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md) · **Время:** ~2.5 ч

Все примеры запускались на Node.js 24.15; файлы лежат рядом с `package.json` (`{"type": "module"}`), если не сказано иное. Задержки в выводе нестрогие: точное время зависит от машины.

## О чём этот модуль

JavaScript выполняет код в одном потоке, но успевает ждать сотни запросов одновременно. Этим управляет цикл событий (event loop): он берёт готовые задачи из очередей одну за другой. Модуль объясняет порядок очередей, почему тяжёлый цикл «замораживает» программу и как отменять операции и считать на нескольких ядрах. Промисы и `await` из [модуля 12](../12-promises-and-async-await/basics.ru.md) — часть этого механизма: колбэки промисов попадают в очередь микрозадач, а таймеры — в очередь макрозадач.

К концу модуля читатель умеет:

- назвать порядок выполнения синхронного кода, микрозадач, таймеров и `setImmediate`;
- объяснить, почему блокирующий цикл задерживает таймеры, и вынести тяжёлую работу в worker-поток;
- отменять ожидание через `AbortController` и `AbortSignal.timeout`;
- ограничивать число одновременных задач.

## Зачем это нужно

Чтобы понимать, **когда** выполняется код, почему «зависает» сервер и в каком порядке срабатывают таймеры и промисы. Без этого асинхронные ошибки кажутся случайными.

## Один поток

JavaScript выполняет код в одном потоке: есть **стек вызовов** (call stack), и пока он не опустеет, никакая другая задача не начнётся. Ввод-вывод, таймеры и сеть среда выполнения обрабатывает в фоне, а результат возвращает через **очереди**, из которых **цикл событий** (event loop) берёт задачи, когда стек свободен.

## Макрозадачи и микрозадачи

```js
console.log('1 sync');
setTimeout(() => console.log('4 timeout'), 0);
Promise.resolve().then(() => console.log('3 microtask'));
console.log('2 sync');
```

```text
1 sync
2 sync
3 microtask
4 timeout
```

- **Макрозадачи** (macrotasks): таймеры, ввод-вывод, `setImmediate`. Цикл берёт по одной.
- **Микрозадачи** (microtasks): обработчики `then`/`catch`/`finally`, продолжения после `await`, `queueMicrotask`. После каждой макрозадачи очередь микрозадач выполняется **целиком**, прежде чем начнётся следующая макрозадача.
- Поэтому промис всегда срабатывает раньше таймера `0`.

Подробности про промисы — в [модуле 12](../12-promises-and-async-await/expert.ru.md#внутреннее-устройство).

## Таймеры

```js
setTimeout((a, b) => console.log('args', a, b), 100, 'x', 'y');
let n = 0; const iv = setInterval(() => { if (++n === 3) { clearInterval(iv); console.log('interval x3'); } }, 3);
const t = setTimeout(() => {}, 1000);
console.log(typeof t, typeof t.ref, t.hasRef());
t.unref(); console.log(t.hasRef()); clearTimeout(t);
```

```text
object function true
false
interval x3
args x y
```

- `setTimeout(fn, ms, ...args)` вызывает `fn` не раньше чем через `ms` миллисекунд; дополнительные аргументы передаются в `fn`.
- `setInterval` повторяет вызов; его останавливают `clearInterval`.
- В Node.js таймер — **объект** (`typeof t` — `object`, не число, как в браузере) с методами `ref()`, `unref()`, `hasRef()`. `unref()` разрешает процессу завершиться, даже если таймер ещё не сработал.
- `ms` — **минимальная** задержка: фактическое срабатывание зависит от загрузки цикла.

## Блокировка цикла

Долгий синхронный код задерживает всё:

```js
const t0 = Date.now();
setTimeout(() => console.log('timer fired late:', Date.now() - t0 >= 80), 10);
while (Date.now() - t0 < 80);
console.log('blocked');
```

```text
blocked
timer fired late: true
```

Таймер на 10 мс сработал только после 80 мс блокирующего цикла. В сервере это значит, что один тяжёлый запрос тормозит все остальные.

**Как не блокировать:** разбейте работу на порции и отдавайте управление циклу через `setImmediate`:

```js
function heavy(n) { let s = 0; for (let i = 0; i < n; i++) s += i; return s; }
let ticks = 0; const iv = setInterval(() => ticks++, 1);
let done = 0;
await new Promise(res => { function step() { heavy(2e6); if (++done < 20) setImmediate(step); else res(); } step(); });
clearInterval(iv); console.log('chunked: timer ran during work', ticks > 0);
```

```text
chunked: timer ran during work true
```

Тот же объём работы одним блоком не дал бы таймеру сработать ни разу (в опыте — `blocking: timer ran during work false`). Для тяжёлых вычислений лучше [рабочий поток](advanced.ru.md#рабочие-потоки-worker-threads).

## setImmediate и process.nextTick

- `setImmediate(fn)` — вызвать `fn` на следующей итерации цикла, **после** текущего ввода-вывода.
- `process.nextTick(fn)` — вызвать `fn` **сразу после текущей операции**, раньше микрозадач промисов (в CommonJS).

```js
// CommonJS (.cjs)
Promise.resolve().then(() => { console.log('p1'); process.nextTick(() => console.log('tick from p1')); }).then(() => console.log('p2'));
process.nextTick(() => { console.log('n1'); Promise.resolve().then(() => console.log('promise from n1')); });
console.log('sync end');
```

```text
sync end
n1
p1
promise from n1
p2
tick from p1
```

Сначала очередь `nextTick` (`n1`), затем очередь промисов целиком (`p1`, `promise from n1`, `p2`), и только потом `nextTick`, поставленный из промиса (`tick from p1`). Рекурсивный `nextTick` может «заморозить» цикл, не пуская ни ввод-вывод, ни таймеры. В ES-модуле порядок отличается ([модуль 12](../12-promises-and-async-await/expert.ru.md#внутреннее-устройство)).

## Аналогия: один официант и кухня

Официант один, но ресторан не стоит: он принимает заказ, передаёт его на кухню (ввод-вывод выполняет система) и сразу идёт к следующему столу. Когда блюдо готово, оно ставится в очередь выдачи, и официант забирает его, как только освободится. Если официант решит сам час готовить сложный десерт у стола (тяжёлый цикл), все остальные столы ждут. «Повар на стороне» — это worker-поток: отдельный работник со своей памятью, который готовит и присылает записку.

```mermaid
flowchart TB
    S["synchronous code (call stack)"] --> M["microtasks: promise then, queueMicrotask"]
    M --> N["process.nextTick queue"]
    N --> T["timers: setTimeout / setInterval"]
    T --> I["I/O callbacks"]
    I --> C["setImmediate (check phase)"]
    C --> S2["next iteration"]
```

## Сценарий: порядок очередей, блокировка и worker

Файл `loop.js` показывает порядок очередей, блокирующий цикл, который задерживает таймер, отмену ожидания, подсчёт в worker-потоке (файл запускает сам себя как worker) и ограничение числа одновременных задач двумя «работниками». Запуск как ES-модуля, Node.js 24:

```js
// Event loop: ordering, blocking, cancellation and worker threads.
import { Worker, isMainThread, parentPort, workerData } from 'node:worker_threads';
import { setTimeout as sleep } from 'node:timers/promises';

if (!isMainThread) {
  // worker side: CPU-heavy work off the main thread
  let sum = 0;
  for (let i = 0; i < workerData.n; i++) sum += i % 7;
  parentPort.postMessage(sum);
} else {
  // 1. order of queues
  setTimeout(() => console.log('setTimeout 0'), 0);
  setImmediate(() => console.log('setImmediate'));
  process.nextTick(() => console.log('nextTick'));
  Promise.resolve().then(() => console.log('promise microtask'));
  console.log('sync');
  queueMicrotask(() => console.log('queueMicrotask'));
  await sleep(30);

  // 2. a blocking loop delays a timer
  const t = Date.now();
  setTimeout(() => console.log('timer planned for 10ms fired after', Math.round((Date.now() - t) / 100) * 100, 'ms'), 10);
  while (Date.now() - t < 300) { /* busy wait: nothing else runs */ }
  await sleep(30);

  // 3. cancellation with AbortController
  const ac = new AbortController();
  const slow = sleep(1000, 'done', { signal: ac.signal });
  setTimeout(() => ac.abort(), 50);
  try { await slow; } catch (e) { console.log(e.name, e.code); }
  try { await sleep(1000, null, { signal: AbortSignal.timeout(100) }); } catch (e) { console.log(e.name, e.code); }

  // 4. a worker thread keeps the main loop responsive
  let ticks = 0;
  const timer = setInterval(() => ticks++, 10);
  const result = await new Promise((resolve, reject) => {
    const w = new Worker(new URL(import.meta.url), { workerData: { n: 3e8 } });
    w.once('message', resolve); w.once('error', reject);
  });
  clearInterval(timer);
  console.log('worker result:', result, '| main thread kept ticking:', ticks > 5);

  // 5. concurrency limit: 6 tasks, 2 at a time
  let running = 0, peak = 0;
  const task = async (i) => { running++; peak = Math.max(peak, running); await sleep(20); running--; return i; };
  const queue = [1, 2, 3, 4, 5, 6];
  const workers = Array.from({ length: 2 }, async () => { const done = []; while (queue.length) done.push(await task(queue.shift())); return done; });
  console.log((await Promise.all(workers)).flat().sort(), 'peak concurrency:', peak);
}
```

```text
sync
promise microtask
queueMicrotask
nextTick
setTimeout 0
setImmediate
timer planned for 10ms fired after 300 ms
AbortError ABORT_ERR
AbortError ABORT_ERR
worker result: 899999997 | main thread kept ticking: true
[ 1, 2, 3, 4, 5, 6 ] peak concurrency: 2
```

### Разбор

- Сначала синхронный код (`sync`), затем микрозадачи (`promise microtask`, `queueMicrotask`), потом очередь `process.nextTick`, затем таймеры и `setImmediate`. В ES-модуле порядок «микрозадача раньше `nextTick`» отличается от обычного CommonJS-скрипта, где `nextTick` выполняется первым: основной код модуля сам исполняется внутри микрозадачи. Главное правило: микрозадачи полностью опустошаются перед следующей макрозадачей, и бесконечная цепочка микрозадач «замораживает» таймеры.
- Таймер на 10 мс сработал через `300 ms`: цикл `while` занимал единственный поток, и цикл событий не мог взять задачу из очереди. Время в `setTimeout` — это «не раньше», а не «ровно через». Пока код считает, не обрабатываются ни запросы, ни таймеры, ни события пользователя.
- `AbortController` отменяет ожидание: `ac.abort()` через 50 мс отклонил `sleep(1000)` ошибкой `AbortError` с кодом `ABORT_ERR` задолго до тысячи миллисекунд. `AbortSignal.timeout(ms)` создаёт сигнал, который срабатывает сам. Те же сигналы принимают `fetch`, чтение файлов и таймеры из `node:timers/promises`.
- Worker выполнил цикл на 300 миллионов итераций и прислал результат через `postMessage`, а главный поток за это время продолжал тикать (`ticks > 5`). Worker работает в отдельном потоке с собственной памятью: данные копируются сообщениями (или передаются через `SharedArrayBuffer`). Worker-потоки оправданы для вычислений, но не для ожидания ввода-вывода: для него хватает одного потока.
- Шесть задач обработали два «работника», берущих из общей очереди: `peak concurrency: 2`. Так ограничивают нагрузку на внешний сервис, не создавая сотни запросов сразу (`Promise.all` над шестью задачами запустил бы все).

## Как заметить блокировку

Признаки заблокированного цикла: таймеры срабатывают с большим опозданием, сервер перестаёт отвечать на простые запросы во время одного тяжёлого. Измерить задержку цикла можно через `perf_hooks.monitorEventLoopDelay()`, а профиль показывает, какая функция занимает поток ([модуль 19](../19-performance-and-memory/overview.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| выполнить после текущего кода | `queueMicrotask`, `Promise.then` | микрозадача |
| выполнить после ввода-вывода | `setImmediate` | следующая фаза цикла |
| отложить на время | `setTimeout` | «не раньше» |
| тяжёлое вычисление | `worker_threads` | не блокирует цикл |
| ожидание сети и диска | `async`/`await` | один поток справляется |
| отменить операцию | `AbortController` | единый механизм |
| ограничить параллелизм | очередь с N работниками | защита сервиса |
| несколько ядер для сервера | `cluster`, процессы | отдельные процессы ([модуль 16](../16-nodejs-files-streams-processes/basics.ru.md)) |

Сравнение: в C# и Java «параллелизм» обычно означает потоки с общей памятью и блокировками, а в JavaScript основной поток один и гонок за переменные внутри него нет; цена — нельзя блокировать цикл. Python `asyncio` устроен так же ([Python: asyncio](../../../python/modules/14-asyncio/basics.ru.md)), а Go использует лёгкие потоки (goroutines) вместо одного цикла. Браузер использует тот же цикл событий, а вместо `worker_threads` — Web Workers.

## Попробуйте сами

1. Замените `while (...)` на `await sleep(300)`. Через сколько миллисекунд сработает таймер на 10 мс?
2. Увеличьте число работников с 2 до 3. Какой будет `peak concurrency`?
3. Что произойдёт с таймерами, если микрозадача постоянно создаёт новую микрозадачу?

<details>
<summary>Ответы</summary>

1. Примерно через 10 мс: `await` отдаёт управление циклу событий, и таймер срабатывает вовремя. Блокирует только синхронный код.
2. `3`: очередь делится на три потока выборки, и одновременно выполняются три задачи.
3. Таймеры не получат управления: очередь микрозадач опустошается полностью, а она не пустеет, поэтому программа «зависает» без блокирующего цикла.

</details>

## Ошибки новичков

- ❌ Ждать, что `setTimeout(fn, 0)` выполнится сразу → ✅ после синхронного кода и микрозадач.
- ❌ Долгий синхронный цикл в обработчике запроса → ✅ порции или рабочий поток.
- ❌ Рассчитывать на точное время `setTimeout` → ✅ считать задержку минимальной.
- ❌ Рекурсивный `process.nextTick` → ✅ `setImmediate`.
- ❌ Использовать число-идентификатор таймера как в браузере → ✅ в Node.js это объект.
- ❌ Забыть `clearInterval` → ✅ процесс не завершится.

## Итоги

- JavaScript исполняет код в одном потоке; ожидание ввода-вывода выполняет система, а цикл событий возвращает результаты в очереди.
- Порядок: синхронный код, микрозадачи, `nextTick`, таймеры и `setImmediate`; микрозадачи опустошаются полностью.
- Тяжёлый синхронный код блокирует всё; его выносят в worker-поток.
- `AbortController` и `AbortSignal.timeout` отменяют операции единообразно.
- Число одновременных задач ограничивают очередью с фиксированным числом работников.

**Дальше:** в сценарии любая необработанная ошибка в промисе или worker завершала бы процесс. Как создавать, оборачивать и находить причину ошибок, объясняет [модуль 14](../14-errors-and-debugging/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — фазы цикла Node.js, рабочие потоки, общая память
- Ранее: [12 · Промисы и async/await](../12-promises-and-async-await/basics.ru.md)

## Источники

- [Node.js: The Node.js Event Loop](https://nodejs.org/en/learn/asynchronous-work/event-loop-timers-and-nexttick)
- [Node.js: Timers](https://nodejs.org/docs/latest-v24.x/api/timers.html)
- [MDN: The event loop](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Event_loop)
- [MDN: Using microtasks](https://developer.mozilla.org/en-US/docs/Web/API/HTML_DOM_API/Microtask_guide)

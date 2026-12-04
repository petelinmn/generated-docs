---
title: "Производительность и память: продвинутый уровень"
lang: ru
track: javascript
kind: module
doc: advanced
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Производительность и память: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15; там, где нужен `gc()`, процесс запущен с `--expose-gc`.

## Сборщик мусора V8

Куча делится на поколения. **Молодое поколение** (young generation, new space) — небольшая область из двух полупространств (semi-spaces): объекты создаются в ней, копирующий сборщик Scavenge быстро переносит живые объекты и отбрасывает остальные. Объекты, пережившие сборки, переезжают в **старое поколение** (old space), которое собирает Mark-Compact: маркировка достижимых объектов, очистка и при необходимости уплотнение (compaction). Основная работа идёт инкрементально, параллельно и конкурентно с основным потоком, чтобы паузы были короткими.

Следствия: выделять много короткоживущих объектов дёшево; дорого — удерживать много объектов долго и сильно ветвистые графы. Размер старого поколения ограничивает `--max-old-space-size` (в МБ); при его исчерпании процесс завершается аварийно:

```js
import { getHeapStatistics } from "node:v8";

const s = getHeapStatistics();
console.log(Object.keys(s).slice(0, 6));
console.log("limit in MB:", Math.round(s.heap_size_limit / 1048576) >= 64);
```

```text
[
  'total_heap_size',
  'total_heap_size_executable',
  'total_physical_size',
  'total_available_size',
  'used_heap_size',
  'heap_size_limit'
]
limit in MB: true
```

```js
import { spawnSync } from "node:child_process";

const r = spawnSync(process.execPath, ["--max-old-space-size=32", "-e", "const a = []; while (true) a.push(new Array(1e5).fill(1));"], { encoding: "utf8" });
console.log("exit code is non-zero:", r.status !== 0);
console.log(/heap out of memory/.test(r.stderr));
```

```text
exit code is non-zero: true
true
```

Наблюдать сборки можно флагом `--trace-gc` или через `PerformanceObserver`:

```js
import { spawnSync } from "node:child_process";

const code = "let a = []; for (let i = 0; i < 2e5; i++) a.push({ i }); a = null; gc();";
const r = spawnSync(process.execPath, ["--trace-gc", "--expose-gc", "-e", code], { encoding: "utf8" });
const lines = r.stdout.split(String.fromCharCode(10)).filter(Boolean);
console.log("Scavenge lines:", lines.some((l) => l.includes("Scavenge")));
console.log("Mark-Compact lines:", lines.some((l) => l.includes("Mark-Compact")));
```

```text
Scavenge lines: true
Mark-Compact lines: true
```

```js
import { PerformanceObserver, constants } from "node:perf_hooks";

const obs = new PerformanceObserver((list) => {
  for (const e of list.getEntries()) {
    const major = e.detail.kind === constants.NODE_PERFORMANCE_GC_MAJOR;
    console.log(e.entryType, "major:", major);
  }
});
obs.observe({ entryTypes: ["gc"] });

gc();                                           // forces a full (major) collection
setTimeout(() => obs.disconnect(), 50);
```

```text
gc major: true
```

## Утечки памяти

Объект, достижимый из корня (глобальной переменной, стека, активного таймера, слушателя), собран не будет. Классические причины:

**1. Кэш без вытеснения.**

```js
const cache = new Map();                       // lives forever, never evicted
function handle(i) {
  cache.set(i, new Array(1000).fill(i));       // about 8 KB per entry
}

gc();
const before = process.memoryUsage().heapUsed;
for (let i = 0; i < 10_000; i++) handle(i);
gc();                                           // everything reachable survives
const grown = process.memoryUsage().heapUsed - before;
console.log("entries:", cache.size, "grew by more than 50 MB:", grown > 50e6);
```

```text
entries: 10000 grew by more than 50 MB: true
```

Исправление — ограничить размер (здесь простой LRU на упорядоченном `Map`) или хранить значения слабо:

```js
class Lru {
  #max; #map = new Map();
  constructor(max) { this.#max = max; }
  get(k) {
    if (!this.#map.has(k)) return undefined;
    const v = this.#map.get(k);
    this.#map.delete(k);
    this.#map.set(k, v);                        // move to the "most recent" end
    return v;
  }
  set(k, v) {
    this.#map.delete(k);
    this.#map.set(k, v);
    if (this.#map.size > this.#max) this.#map.delete(this.#map.keys().next().value);
  }
  get size() { return this.#map.size; }
}

const cache = new Lru(100);
gc();
const before = process.memoryUsage().heapUsed;
for (let i = 0; i < 10_000; i++) cache.set(i, new Array(1000).fill(i));
gc();
const grown = process.memoryUsage().heapUsed - before;
console.log("entries:", cache.size, "grew by less than 10 MB:", grown < 10e6);
```

```text
entries: 100 grew by less than 10 MB: true
```

**2. Слушатели событий.** Обработчик на долгоживущем объекте держит всё, что он замыкает. Снимайте обработчики (`removeListener`, `once`) или снимайте их по сигналу `AbortSignal` (через `signal.addEventListener("abort", ...)`):

```js
import { EventEmitter, getEventListeners } from "node:events";

const bus = new EventEmitter();                 // lives as long as the process
const handlers = [];
for (let i = 0; i < 12; i++) {
  const handler = () => i;
  bus.on("tick", handler);                      // added per request, never removed
  handlers.push(handler);
}
// the 11th listener makes Node.js print MaxListenersExceededWarning to stderr
console.log(getEventListeners(bus, "tick").length, bus.getMaxListeners());

for (const h of handlers) bus.off("tick", h);   // remove what you added
console.log(bus.listenerCount("tick"));

const ctl = new AbortController();
const handler = () => {};
bus.on("tick", handler);
ctl.signal.addEventListener("abort", () => bus.off("tick", handler), { once: true });
ctl.abort();                                    // tie the listener to a lifetime
console.log(bus.listenerCount("tick"));
```

```text
12 10
0
0
```

**3. Замыкания.** Все замыкания одной функции делят контекст: если хоть одно из них использует большую переменную, она живёт, пока жив любой из них:

```js
function leaky() {
  const big = new Array(1_000_000).fill(0);     // 8 MB
  const useBig = () => big.length;              // the second closure shares the scope with the first one
  return () => 1;
}
function tidy() {
  const big = new Array(1_000_000).fill(0);
  return () => 1;                               // nobody refers to big: it can be collected
}

function growth(factory) {
  gc();
  const before = process.memoryUsage().heapUsed;
  const kept = Array.from({ length: 20 }, factory);
  gc();
  return [process.memoryUsage().heapUsed - before > 100e6, kept.length];
}
console.log("leaky:", growth(leaky));
console.log("tidy:", growth(tidy));
```

```text
leaky: [ true, 20 ]
tidy: [ false, 20 ]
```

**4. Таймеры.** `setInterval` без `clearInterval` (или `unref()`) держит и колбэк, и процесс.

**5. Слабые ссылки.** `WeakMap`, `WeakSet` и `WeakRef` не мешают сборке ([метапрограммирование](../18-metaprogramming/overview.ru.md)). Но цель `WeakRef` живёт до конца текущей задачи:

```js
let obj = { big: new Array(1000).fill(0) };
const ref = new WeakRef(obj);
console.log(ref.deref() !== undefined);

obj = null;                                     // drop the only strong reference
await new Promise((r) => setTimeout(r, 0));     // WeakRef targets live until the end of the current job
gc();
console.log(ref.deref());
```

```text
true
undefined
```

## Профиль процессора

Флаг `--cpu-prof` сохраняет профиль в файл `.cpuprofile` при завершении процесса (формат читают Chrome DevTools и VS Code). Профиль содержит дерево вызовов и выборки (samples); по числу выборок на функцию видно, где тратится время:

```js
import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";

execFileSync(process.execPath, ["--cpu-prof", "--cpu-prof-dir=prof", "app.mjs"]);
const [file] = readdirSync("prof");
const profile = JSON.parse(readFileSync(`prof/${file}`, "utf8"));
console.log(file.endsWith(".cpuprofile"), Object.keys(profile));

// self time: count samples per node id
const hits = new Map();
for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
const top = profile.nodes
  .map((n) => ({ name: n.callFrame.functionName || "(anonymous)", hits: hits.get(n.id) ?? 0 }))
  .sort((a, b) => b.hits - a.hits)[0];
console.log("hottest function:", top.name);
```

```text
true [ 'nodes', 'startTime', 'endTime', 'samples', 'timeDeltas' ]
hottest function: fib
```

Примерно так же работает вкладка Performance в DevTools. Для выделения памяти есть `--heap-prof` (выборочный профиль выделений).

## Снимки кучи

```js
import { writeHeapSnapshot } from "node:v8";
import { statSync, readFileSync } from "node:fs";

const keep = Array.from({ length: 1000 }, (_, i) => ({ id: i }));
const file = writeHeapSnapshot("my.heapsnapshot");   // returns the file name
console.log(file, statSync(file).size > 1_000_000);
const snap = JSON.parse(readFileSync(file, "utf8"));
console.log(Object.keys(snap));
console.log(keep.length);
```

```text
my.heapsnapshot true
[
  'snapshot',
  'nodes',
  'edges',
  'trace_function_infos',
  'trace_tree',
  'samples',
  'locations',
  'strings'
]
1000
```

Снимок открывают во вкладке Memory в Chrome DevTools: сравнивают два снимка, смотрят «Retainers» — цепочку ссылок от корня до объекта. Снимок можно запросить по сигналу (`--heapsnapshot-signal=SIGUSR2`) или перед аварийным завершением (`--heapsnapshot-near-heap-limit`). Запись снимка останавливает процесс и требует памяти порядка размера кучи.

## Задержка цикла событий

```js
import { monitorEventLoopDelay, performance } from "node:perf_hooks";

const h = monitorEventLoopDelay({ resolution: 10 });
h.enable();
const elu0 = performance.eventLoopUtilization();

setTimeout(() => {
  const end = Date.now() + 200;
  while (Date.now() < end) {}                   // block the loop for ~200 ms
  setTimeout(() => {
    h.disable();
    const elu = performance.eventLoopUtilization(elu0);
    console.log("max delay above 100 ms:", h.max / 1e6 > 100);
    console.log("utilization between 0 and 1:", elu.utilization > 0 && elu.utilization <= 1);
    console.log(Object.keys(elu));
  }, 50);
}, 50);
```

```text
max delay above 100 ms: true
utilization between 0 and 1: true
[ 'idle', 'active', 'utilization' ]
```

`monitorEventLoopDelay` показывает, насколько цикл событий опаздывает; `eventLoopUtilization` — долю времени, когда он занят. Большая задержка означает, что синхронный код блокирует обработку запросов: вынесите вычисления в [worker-потоки](../13-event-loop-and-concurrency/overview.ru.md) или разбейте на части.

## Потоки и буферы

Читайте большие данные потоками с обратным давлением (backpressure), а не целиком в память ([модуль 16](../16-nodejs-files-streams-processes/overview.ru.md)).

## Лучшие практики

- Профилируйте в условиях, близких к боевым (тот же `NODE_ENV`, реалистичные данные).
- Ограничивайте размеры кэшей и очередей.
- Всегда снимайте слушатели и таймеры при завершении работы объекта.
- Устанавливайте лимит памяти контейнера и `--max-old-space-size` согласованно.
- Следите за `heapUsed`, `eventLoopUtilization`, паузами GC в метриках.

## Частые ошибки

- Принудительный `gc()` в боевом коде: он только для тестов и диагностики.
- Сравнение `rss` и `heapUsed`: это разные величины.
- Профилирование с включённым отладчиком: цифры искажаются.
- Снимок кучи под нагрузкой на единственном экземпляре.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [13 · Цикл событий и конкурентность](../13-event-loop-and-concurrency/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [Pino](../../libraries/pino/overview.ru.md)

## Источники

- [Node.js: диагностика — heap snapshot, profiling](https://nodejs.org/en/learn/diagnostics/memory/using-heap-snapshot)
- [Node.js: v8.writeHeapSnapshot](https://nodejs.org/api/v8.html#v8writeheapsnapshotfilenameoptions)
- [Node.js: --cpu-prof](https://nodejs.org/api/cli.html#--cpu-prof)
- [Node.js: perf_hooks.monitorEventLoopDelay](https://nodejs.org/api/perf_hooks.html#perf_hooksmonitoreventloopdelayoptions)
- [V8: Trash talk — the Orinoco garbage collector](https://v8.dev/blog/trash-talk)

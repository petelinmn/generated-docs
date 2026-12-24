---
title: "Производительность и память: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-24
---

# Производительность и память: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первое знакомство. Примеры запускались на Node.js 24.15 (V8 13.6).

## О чём этот модуль

Быстрый код нужен не всегда, но когда сервис отвечает медленно или память растёт без остановки, нужен метод: измерить, найти узкое место, исправить и измерить снова. Модуль учит измерять время и память, сравнивать структуры данных и находить утечки. Структуры данных (`Array`, `Set`, `Map`) разобраны в [модуле 07](../07-arrays-and-collections/basics.ru.md), замыкания — причина многих утечек ([модуль 10](../10-closures-and-functional/basics.ru.md)), а блокирующий цикл — тема [модуля 13](../13-event-loop-and-concurrency/basics.ru.md).

К концу модуля читатель умеет:

- измерять время кода (`performance.now`, разогрев, минимум из нескольких запусков);
- выбирать структуру данных по сложности операции (`Set.has` против `Array.includes`);
- следить за памятью через `process.memoryUsage()` и `--expose-gc`;
- распознавать утечки: растущие кэши, обработчики, замыкания, и применять `WeakMap`.

## Измерения

```js
import { performance } from "node:perf_hooks";

function work() {
  let s = 0;
  for (let i = 0; i < 1e6; i++) s += i;
  return s;
}

const t0 = performance.now();
work();
const ms = performance.now() - t0;
console.log(typeof ms, ms >= 0);

performance.mark("start");
work();
performance.mark("end");
const m = performance.measure("work", "start", "end");
console.log(m.name, m.entryType, m.duration >= 0);
```

```text
number true
work measure true
```

`performance.now()` возвращает монотонное время в миллисекундах (оно не прыгает при смене системных часов, в отличие от `Date.now()`). `performance.mark` ставит метку, `performance.measure` считает интервал между метками. В тексте не приводятся сами значения: они зависят от машины и нагрузки.

Один замер почти ничего не говорит: первые запуски медленнее, пока JIT-компилятор (just-in-time) не оптимизировал код. Делайте прогрев и берите медиану:

```js
function bench(fn, { warmup = 5, runs = 15 } = {}) {
  for (let i = 0; i < warmup; i++) fn();        // let the JIT warm up
  const times = [];
  for (let i = 0; i < runs; i++) {
    const t0 = performance.now();
    fn();
    times.push(performance.now() - t0);
  }
  times.sort((a, b) => a - b);
  return times[Math.floor(times.length / 2)];   // the median ignores outliers
}

const data = Array.from({ length: 100_000 }, (_, i) => i);
let sink = 0;                                    // keep the result alive: dead code can be removed
const median = bench(() => { sink += data.map((x) => x * 2).filter((x) => x % 3 === 0).length; });
console.log(typeof median, median > 0, sink > 0);
```

```text
number true true
```

Результат вычислений нужно использовать (`sink`), иначе оптимизатор вправе удалить «мёртвый» код вместе с замеряемой работой.

## Память процесса

```js
console.log(Object.keys(process.memoryUsage()));
console.log(typeof process.memoryUsage.rss());
```

```text
[ 'rss', 'heapTotal', 'heapUsed', 'external', 'arrayBuffers' ]
number
```

`heapUsed` — занятая куча V8 (объекты JavaScript), `heapTotal` — выделенная, `rss` — вся память процесса в ОЗУ, `external` и `arrayBuffers` — память вне кучи (буферы). `process.memoryUsage.rss()` быстрее полного вызова, когда нужен только `rss`.

## Формы объектов

V8 описывает набор и порядок свойств объекта скрытым классом (внутри V8 он называется Map, не путать с `Map` из JavaScript). Объекты с одинаковой формой работают быстрее. Форму можно наблюдать флагом `--allow-natives-syntax` (внутренняя отладочная возможность, в боевом коде не используется):

```js
const a = { x: 1, y: 2 };
const b = { x: 3, y: 4 };      // same keys, same order
const c = { y: 2, x: 1 };      // same keys, another order
console.log(%HaveSameMap(a, b), %HaveSameMap(a, c));
```

```text
true false
```

Правило: создавайте объекты с одним порядком свойств (например, в конструкторе или фабрике) и инициализируйте все свойства сразу.

## Массивы

Массивы быстрее, когда они плотные и однородные. «Дырки» переводят массив в более медленный вид:

```js
console.log(%HasHoleyElements([1, 2, 3]));
console.log(%HasHoleyElements(new Array(3)));
console.log(%HasHoleyElements([1, , 3]));
```

```text
false
true
true
```

Не создавайте разреженные массивы без нужды; для заполнения используйте `Array.from({ length: n }, fn)` или `push`.

## Структуры данных важнее микрооптимизаций

Правильная структура даёт выигрыш на порядки. Поиск в `Set` — по хешу, в массиве — линейный:

```js
const N = 10_000;
const arr = Array.from({ length: N }, (_, i) => i);
const set = new Set(arr);

function time(fn) {
  const t0 = performance.now();
  fn();
  return performance.now() - t0;
}

const tArr = time(() => { for (let i = 0; i < N; i++) arr.includes(N - 1); });
const tSet = time(() => { for (let i = 0; i < N; i++) set.has(N - 1); });
console.log("Set faster than Array#includes:", tSet < tArr);
```

```text
Set faster than Array#includes: true
```

## Когда оптимизировать

1. Есть измеримая проблема (медленный запрос, рост памяти).
2. Профилировщик показал, где тратится время.
3. Вы поправили именно это место и замерили снова.

Преждевременная оптимизация делает код сложнее без гарантии выигрыша.

## Аналогия: склад и поиск товара

Искать товар в незнакомом складе, открывая каждый ящик подряд, — это `Array.includes`: чем больше ящиков, тем дольше. Картотека по номеру — `Set.has`: время почти не зависит от размера. Если картотека никогда не очищается, склад растёт, пока не кончится место: это утечка памяти. Оптимизировать «покраску стен» (микрооптимизации), пока товар ищут за 40 минут, бессмысленно: сначала замеряют, где уходит время.

```mermaid
flowchart LR
    M["measure"] --> F["find the bottleneck"]
    F --> X["change one thing"]
    X --> R["measure again"]
    R -->|"not enough"| F
    R -->|"enough"| D["stop"]
```

## Сценарий: поиск дубликатов, кэш и утечка

Скрипт `perf.js` измеряет четыре вещи: поиск артикула в массиве и в `Set`, сборку строки, поиск дубликатов за O(n²) и O(n), а затем рост памяти от кэша без ограничения и поведение `WeakMap`. Запуск: `node --expose-gc perf.js` (флаг даёт `global.gc()` для точных замеров). Числа зависят от машины; важны соотношения:

```js
// Performance and memory. Run with: node --expose-gc perf.js
import { performance } from 'node:perf_hooks';

const time = (fn, runs = 5) => {
  fn(); // warm-up: lets the engine optimize
  const t = [];
  for (let i = 0; i < runs; i++) { const s = performance.now(); fn(); t.push(performance.now() - s); }
  return Math.min(...t); // the minimum is the least noisy estimate
};

// 1. the same question, two data structures: "is this sku already in the cart?"
const skus = Array.from({ length: 20_000 }, (_, i) => `sku-${i}`);
const asSet = new Set(skus);
const probes = Array.from({ length: 2_000 }, (_, i) => `sku-${i * 10}`);
const tArray = time(() => probes.filter((p) => skus.includes(p)).length);
const tSet = time(() => probes.filter((p) => asSet.has(p)).length);
console.log(`Array.includes: ${tArray.toFixed(2)} ms | Set.has: ${tSet.toFixed(3)} ms | ratio: ~${Math.round(tArray / tSet)}x`);

// 2. building a string: += in a loop vs join (the engine optimizes both; the point is to measure, not to assume)
const parts = Array.from({ length: 50_000 }, (_, i) => `line ${i}`);
const tConcat = time(() => { let s = ''; for (const p of parts) s += p + '\n'; return s.length; });
const tJoin = time(() => parts.join('\n').length);
console.log(`+= in a loop: ${tConcat.toFixed(2)} ms | join: ${tJoin.toFixed(2)} ms`);

// 3. algorithmic complexity beats micro-optimization: O(n^2) vs O(n)
const nums = Array.from({ length: 5_000 }, (_, i) => i % 1000);
const dupSlow = () => nums.filter((x, i) => nums.indexOf(x) !== i).length;
const dupFast = () => { const seen = new Set(); let d = 0; for (const x of nums) { if (seen.has(x)) d++; else seen.add(x); } return d; };
console.log('same answer:', dupSlow() === dupFast(), `| O(n^2): ${time(dupSlow).toFixed(2)} ms | O(n): ${time(dupFast).toFixed(2)} ms`);

// 4. memory: a cache that grows forever vs a bounded one
const mb = () => Math.round(process.memoryUsage().heapUsed / 1e6);
global.gc();
const before = mb();
const leaky = new Map();
for (let i = 0; i < 200_000; i++) leaky.set(`order-${i}`, { id: i, payload: 'x'.repeat(100) });
global.gc();
const withCache = mb();
console.log(`heap before: ${before} MB | with 200k cached objects: ${withCache} MB`);
leaky.clear();
global.gc();
console.log(`after clear() and gc: ${mb()} MB`);

// 5. WeakMap: the cache entry disappears together with the key object
const wm = new WeakMap();
let key = { big: new Array(1e6).fill(0) };
wm.set(key, 'metadata');
console.log('has before:', wm.has(key));
key = null; // nothing else refers to the object now
await new Promise((r) => setTimeout(r, 0)); global.gc();
console.log('WeakMap cannot be iterated or sized:', typeof wm.size, typeof wm[Symbol.iterator]);

// 6. the event loop must not be blocked: measure how long a sync task runs
const t0 = performance.now();
let x = 0; for (let i = 0; i < 5e7; i++) x += i;
console.log(`a sync loop of 50 million additions blocked the thread for ${Math.round(performance.now() - t0)} ms`);
```

```text
$ node --expose-gc perf.js
Array.includes: 58.49 ms | Set.has: 0.173 ms | ratio: ~338x
+= in a loop: 1.98 ms | join: 2.49 ms
same answer: true | O(n^2): 3.96 ms | O(n): 0.24 ms
heap before: 8 MB | with 200k cached objects: 71 MB
after clear() and gc: 8 MB
has before: true
WeakMap cannot be iterated or sized: undefined undefined
a sync loop of 50 million additions blocked the thread for 54 ms
```

### Разбор

- Функция `time` делает три вещи, без которых замер недостоверен: «разогрев» (первый запуск выполняется медленнее, пока движок оптимизирует код), несколько повторов и минимум, наименее зашумлённый. Одиночный `Date.now()` до и после — плохое измерение.
- `Array.includes` на 20 000 элементов обходит массив для каждого из 2 000 запросов, а `Set.has` отвечает за практически постоянное время: разница в сотни раз (`~338x` на этой машине). Выбор структуры данных даёт больше, чем любые микрооптимизации. Так же и дубликаты: `indexOf` внутри `filter` — O(n²) (`3.96 ms`), один проход с `Set` — O(n) (`0.24 ms`), при вдвое большем массиве первый вариант замедлится примерно в четыре раза.
- Сборка строки через `+=` и через `join` отличается на единицы миллисекунд: современные движки хорошо оптимизируют конкатенацию, и догмы «`+=` в цикле — зло» устарели. Вывод: не верить совету без замера на своих данных.
- Кэш из 200 000 объектов поднял кучу с `8 MB` до `71 MB`: Map держит ссылки, и сборщик мусора не может освободить объекты. Утечка памяти — это не потерянная память, а данные, на которые остались ссылки: неограниченные кэши, глобальные массивы, забытые обработчики событий и таймеры, замыкания, держащие большие объекты. После `leaky.clear()` и `gc()` куча вернулась к `8 MB`.
- `WeakMap` держит ключи слабо: когда на объект-ключ больше нет других ссылок, запись исчезает вместе с ним. Поэтому у `WeakMap` нет `size` и итерации (`undefined undefined`): состав зависит от сборщика мусора и непредсказуем. Он подходит для привязки служебных данных к чужим объектам без утечки.
- Синхронный цикл на 50 миллионов сложений заблокировал поток на десятки миллисекунд (`54 ms` на этой машине): всё это время не обрабатывались события и запросы, а 16 мс — бюджет одного кадра интерфейса. Тяжёлые вычисления выносят в worker-поток или режут на части ([модуль 13](../13-event-loop-and-concurrency/basics.ru.md)).

## Профилирование вместо догадок

Когда неясно, где тратится время, берут профилировщик. В Node.js запуск `node --cpu-prof app.js` записывает профиль процессора в файл `.cpuprofile`, который открывается в DevTools Chrome (вкладка Performance) или VS Code: там видно, какие функции занимают больше всего времени. Для памяти `node --heap-prof` и снимки кучи в DevTools показывают, какие объекты и кто их удерживает. Типичный порядок работы: воспроизвести медленный сценарий, снять профиль, найти одну-две функции с наибольшим вкладом, исправить их и снять профиль заново. Оптимизировать то, что даёт 1% времени, не стоит, даже если оно выглядит неряшливо.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| измерить время | `performance.now`, разогрев, минимум | меньше шума |
| проверка наличия в большой коллекции | `Set`/`Map` | O(1) вместо O(n) |
| неограниченный кэш | лимит размера, TTL или `WeakMap` | нет утечки |
| привязать данные к объекту | `WeakMap` | исчезает с объектом |
| найти, где тратится время | профилировщик (`node --prof`, `--cpu-prof`) | данные вместо догадок |
| память растёт | снимок кучи (`--heap-prof`, DevTools) | кто держит ссылки |
| тяжёлое вычисление | `worker_threads` | не блокирует цикл |
| «а вдруг медленно» | сначала измерить | не оптимизировать наугад |

Сравнение: в Python и C# схожая картина: выбор структуры данных важнее микрооптимизаций ([Python: производительность](../../../python/modules/18-performance/basics.ru.md)), а утечки — это удерживаемые ссылки, хотя есть и неуправляемые ресурсы. У JavaScript особенность — один поток: медленный синхронный код тормозит всё приложение, а не один запрос. Сборка мусора автоматическая, но не мгновенная: `global.gc()` в скриптах нужен только для измерений и в продакшене не вызывается.

## Попробуйте сами

1. Увеличьте `skus` вдвое. Как изменятся времена `Array.includes` и `Set.has`?
2. Замените `Map` на `WeakMap` в «утечке» и ключи на объекты. Что изменится в памяти после `gc()`, если ссылки на ключи не хранятся?
3. Почему результат одного запуска `performance.now()` до и после нельзя считать достоверным?

<details>
<summary>Ответы</summary>

1. Время `includes` вырастет примерно вдвое (линейно), время `Set.has` почти не изменится (постоянное).
2. Записи исчезнут вместе с объектами-ключами, и память после `gc()` вернётся почти к исходной даже без `clear()`.
3. Первый запуск включает компиляцию и разогрев, а фон (другие процессы, сборщик мусора) вносит шум: нужны разогрев, несколько повторов и минимум или медиана.

</details>

## Ошибки новичков

- Замер одного запуска без прогрева.
- Сравнение разных вещей: в одном замере есть вывод в консоль, в другом нет.
- Микрооптимизация вместо смены алгоритма.
- Считать, что память «течёт», если `heapUsed` вырос: сборщик работает не мгновенно.

## Итоги

- Сначала измеряют (разогрев, повторы, минимум), потом оптимизируют, потом измеряют снова.
- Выбор структуры данных и алгоритма даёт больше микрооптимизаций: `Set.has` против `Array.includes`, O(n) против O(n²).
- Утечка — это ссылки, которые забыли снять: кэши без границ, обработчики, таймеры, глобальные коллекции.
- `WeakMap` привязывает данные к объекту без удержания; у него нет итерации и размера.
- Тяжёлый синхронный код блокирует весь поток: его выносят в worker или режут на части.

**Дальше:** быстрое приложение остаётся уязвимым, если принимает данные без проверки. Как защищаться от инъекций, XSS и небезопасных зависимостей, объясняет [модуль 20](../20-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md) · [Экспертная теория](expert.ru.md)
- [13 · Цикл событий и конкурентность](../13-event-loop-and-concurrency/overview.ru.md)
- [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md)

## Источники

- [Node.js: perf_hooks](https://nodejs.org/api/perf_hooks.html)
- [Node.js: process.memoryUsage()](https://nodejs.org/api/process.html#processmemoryusage)
- [V8: elements kinds](https://v8.dev/blog/elements-kinds)

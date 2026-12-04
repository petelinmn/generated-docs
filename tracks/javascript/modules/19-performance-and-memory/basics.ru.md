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
updated: 2026-12-04
---

# Производительность и память: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первое знакомство. Примеры запускались на Node.js 24.15 (V8 13.6).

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

## Ошибки новичков

- Замер одного запуска без прогрева.
- Сравнение разных вещей: в одном замере есть вывод в консоль, в другом нет.
- Микрооптимизация вместо смены алгоритма.
- Считать, что память «течёт», если `heapUsed` вырос: сборщик работает не мгновенно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md) · [Экспертная теория](expert.ru.md)
- [13 · Цикл событий и конкурентность](../13-event-loop-and-concurrency/overview.ru.md)
- [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md)

## Источники

- [Node.js: perf_hooks](https://nodejs.org/api/perf_hooks.html)
- [Node.js: process.memoryUsage()](https://nodejs.org/api/process.html#processmemoryusage)
- [V8: elements kinds](https://v8.dev/blog/elements-kinds)

---
title: "Упражнения: Производительность и память"
lang: ru
track: javascript
kind: module
doc: exercises
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Упражнения: Производительность и память

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Медиана замеров

**Задача:** напишите `median(fn, runs)`, которая прогревает `fn`, запускает её `runs` раз и возвращает медиану времени. Проверьте, что результат — положительное число, а `fn` вызвана `warmup + runs` раз.

**Ожидаемый результат:** `number true 8`

<details><summary>Подсказка</summary>

Отсортируйте массив замеров и возьмите средний элемент.

</details>

<details><summary>Решение</summary>

```js
function median(fn, runs, warmup = 3) {
  for (let i = 0; i < warmup; i++) fn();
  const times = [];
  for (let i = 0; i < runs; i++) {
    const t0 = performance.now();
    fn();
    times.push(performance.now() - t0);
  }
  times.sort((a, b) => a - b);
  return times[Math.floor(times.length / 2)];
}

let calls = 0;
const m = median(() => { calls++; let s = 0; for (let i = 0; i < 1e5; i++) s += i; return s; }, 5);
console.log(typeof m, m >= 0, calls);
```

```text
number true 8
```

</details>

## 2. 🟡 Утечка слушателей

**Задача:** в коде подписчик добавляется на каждый запрос и не снимается. Исправьте с помощью `AbortSignal`, чтобы после «запроса» число слушателей возвращалось к нулю.

**Ожидаемый результат:** `before: 3`, `after: 0`

<details><summary>Подсказка</summary>

В обработчике события `abort` сигнала вызовите `bus.off(...)`.

</details>

<details><summary>Решение</summary>

```js
import { EventEmitter } from "node:events";

const bus = new EventEmitter();
const controllers = [];
for (let i = 0; i < 3; i++) {
  const ctl = new AbortController();
  const handler = () => {};
  bus.on("data", handler);
  ctl.signal.addEventListener("abort", () => bus.off("data", handler), { once: true });
  controllers.push(ctl);
}
console.log("before:", bus.listenerCount("data"));
controllers.forEach((c) => c.abort());
console.log("after:", bus.listenerCount("data"));
```

```text
before: 3
after: 0
```

</details>

## 3. 🔴 Самая горячая функция

**Задача:** запустите программу с `--cpu-prof` из скрипта и выведите имя функции с наибольшим числом выборок (self time) — это должна быть `heavy`.

**Ожидаемый результат:** `heavy`

<details><summary>Подсказка</summary>

Посчитайте `profile.samples` по id и сопоставьте с `profile.nodes[].callFrame.functionName`.

</details>

<details><summary>Решение</summary>

`app.mjs`:

```js
function heavy() { let s = 0; for (let i = 0; i < 3e8; i++) s += i % 7; return s; }
function light() { return 1; }
light();
heavy();
```

```js
import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";

execFileSync(process.execPath, ["--cpu-prof", "--cpu-prof-dir=prof", "app.mjs"]);
const profile = JSON.parse(readFileSync("prof/" + readdirSync("prof")[0], "utf8"));
const hits = new Map();
for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
const byName = new Map();
for (const n of profile.nodes) {
  const name = n.callFrame.functionName || "(anonymous)";
  byName.set(name, (byName.get(name) ?? 0) + (hits.get(n.id) ?? 0));
}
console.log([...byName].sort((a, b) => b[1] - a[1])[0][0]);
```

```text
heavy
```

</details>

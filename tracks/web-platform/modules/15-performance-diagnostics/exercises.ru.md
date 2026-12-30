---
title: "Упражнения: Диагностика производительности"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Упражнения: Диагностика производительности

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Замер участка

**Задача:** вывести время построения списка из 5000 строк.

**Ожидаемый результат:** число миллисекунд.

<details><summary>Подсказка</summary>

`performance.measure`.

</details>

<details><summary>Решение</summary>

```js
performance.mark('list');
for (let i = 0; i < 5000; i++) document.body.append(Object.assign(document.createElement('p'), { textContent: i }));
document.body.offsetHeight; // include layout in the measurement
console.log(performance.measure('list', 'list').duration);
```

</details>

## 2. 🟡 Наблюдатель долгих задач

**Задача:** сообщать о каждой задаче дольше 50 мс.

**Ожидаемый результат:** длительность в консоли.

<details><summary>Подсказка</summary>

`type: 'longtask'`.

</details>

<details><summary>Решение</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries()) console.log('long task', Math.round(e.duration));
}).observe({ type: 'longtask', buffered: true });
```

</details>

## 3. 🔴 Ограниченный кэш

**Задача:** кэш не больше 100 записей, удаляется самая давно использованная.

**Ожидаемый результат:** размер не растёт выше 100.

<details><summary>Подсказка</summary>

`Map` помнит порядок вставки.

</details>

<details><summary>Решение</summary>

```js
const cache = new Map();
function get(key, make) {
  const value = cache.has(key) ? cache.get(key) : make(key);
  cache.delete(key);
  cache.set(key, value);
  if (cache.size > 100) cache.delete(cache.keys().next().value);
  return value;
}
```

</details>

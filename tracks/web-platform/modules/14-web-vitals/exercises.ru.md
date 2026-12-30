---
title: "Упражнения: Core Web Vitals"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Core Web Vitals

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Что является LCP

**Задача:** вывести тег и время кандидатов LCP.

**Ожидаемый результат:** последняя строка — итоговый элемент.

<details><summary>Подсказка</summary>

`buffered: true`.

</details>

<details><summary>Решение</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries()) console.log(e.element?.localName, Math.round(e.startTime));
}).observe({ type: 'largest-contentful-paint', buffered: true });
```

</details>

## 2. 🟡 Кто сдвинулся

**Задача:** вывести элементы, участвовавшие в сдвигах.

**Ожидаемый результат:** оценка и элементы.

<details><summary>Подсказка</summary>

`entry.sources`.

</details>

<details><summary>Решение</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries())
    if (!e.hadRecentInput) console.log(e.value.toFixed(3), e.sources.map(s => s.node?.localName ?? s.node?.nodeName));
}).observe({ type: 'layout-shift', buffered: true });
```

</details>

## 3. 🔴 Своя метрика

**Задача:** измерить, когда пользователю показана цена, загруженная запросом.

**Ожидаемый результат:** запись `measure` с именем `price-visible`.

<details><summary>Подсказка</summary>

Отметьте после кадра.

</details>

<details><summary>Решение</summary>

```js
const price = await (await fetch('/price')).text();
document.querySelector('#price').textContent = price;
requestAnimationFrame(() => setTimeout(() => performance.measure('price-visible', { start: 0 })));
```

Это приближение: момент сразу после отрисовки кадра.

</details>

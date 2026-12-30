---
title: "Упражнения: Рендеринг в браузере"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Упражнения: Рендеринг в браузере

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Один пересчёт

**Задача:** переписать цикл `for (const c of cards) c.style.width = box.offsetWidth + 'px';`.

**Ожидаемый результат:** одна принудительная раскладка.

<details><summary>Подсказка</summary>

Вынесите чтение.

</details>

<details><summary>Решение</summary>

```js
const width = box.offsetWidth + 'px';
for (const c of cards) c.style.width = width;
```

</details>

## 2. 🟡 Счётчик кадров

**Задача:** посчитать кадры за секунду.

**Ожидаемый результат:** около частоты экрана на свободной странице.

<details><summary>Подсказка</summary>

`requestAnimationFrame` и метка времени.

</details>

<details><summary>Решение</summary>

```js
let frames = 0;
const start = performance.now();
function tick(now) {
  frames++;
  if (now - start < 1000) requestAnimationFrame(tick);
  else console.log(frames);
}
requestAnimationFrame(tick);
```

</details>

## 3. 🔴 Порционная обработка

**Задача:** обработать 100 000 элементов, не создавая задач дольше 50 мс.

**Ожидаемый результат:** `PerformanceObserver` не сообщает о длинных задачах, ввод отзывается.

<details><summary>Подсказка</summary>

Уступайте поток по времени, а не по числу элементов.

</details>

<details><summary>Решение</summary>

```js
async function run(n, work) {
  let last = performance.now();
  for (let i = 0; i < n; i++) {
    work(i);
    if (performance.now() - last > 30) {
      await new Promise(r => setTimeout(r));
      last = performance.now();
    }
  }
}
```

</details>

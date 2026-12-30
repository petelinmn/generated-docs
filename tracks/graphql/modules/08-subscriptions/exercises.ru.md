---
title: "Упражнения: Подписки"
lang: ru
track: graphql
kind: module
doc: exercises
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Упражнения: Подписки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Другой финал

**Задача:** завершать поток и при `CANCELLED`.

**Ожидаемый результат:** цикл выходит.

<details><summary>Подсказка</summary>

Условие `return`.

</details>

<details><summary>Решение</summary>

```js
if (['DELIVERED', 'CANCELLED'].includes(order.status)) return;
```

</details>

## 2. 🟡 Два подписчика

**Задача:** подписаться дважды и посчитать обработчики.

**Ожидаемый результат:** 2 во время, 0 после.

<details><summary>Подсказка</summary>

`bus.listenerCount`.

</details>

<details><summary>Решение</summary>

Создайте два потока через `subscribe`, читайте оба через `Promise.all`; счётчик внутри чтения равен 2, после события `DELIVERED` — 0.

</details>

## 3. 🔴 Без учёта чужих

**Задача:** публиковать в тему `order:<id>`.

**Ожидаемый результат:** фильтр не нужен.

<details><summary>Подсказка</summary>

Имя события.

</details>

<details><summary>Решение</summary>

```js
for await (const [order] of on(bus, `order:${id}`)) {
  yield { orderChanged: order };
  if (order.status === 'DELIVERED') return;
}
// publisher: bus.emit(`order:${order.id}`, order)
```

</details>

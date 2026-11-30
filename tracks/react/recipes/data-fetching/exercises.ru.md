---
title: "Упражнения: загрузка данных"
lang: ru
track: react
kind: recipe
doc: exercises
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Упражнения: загрузка данных

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Кнопка «повторить»

**Задача:** добавьте в хук возможность повтора.

<details><summary>Решение</summary>

Добавьте счётчик `attempt` в состояние, включите его в зависимости эффекта и верните `retry: () => setAttempt(a => a + 1)`.

</details>

## 2. 🟡 Таймаут

**Задача:** прерывайте запрос через 5 секунд и при смене `id`.

<details><summary>Решение</summary>

```ts
const controller = new AbortController();
const signal = AbortSignal.any([controller.signal, AbortSignal.timeout(5000)]);
fetch(url, { signal });
// cleanup: controller.abort()
```

При таймауте ошибка называется `TimeoutError`, при отмене — `AbortError`.

</details>

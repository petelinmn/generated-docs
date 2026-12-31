---
title: "Квиз: 05 · Шаблоны согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Шаблоны согласования

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что значит «идемпотентный проход»?

<details>
<summary>Ответ</summary>


Повторный запуск даёт тот же результат. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `Update` устаревшей копии?

<details>
<summary>Ответ</summary>


Ошибку конфликта. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где читать объект при `RetryOnConflict`?

<details>
<summary>Ответ</summary>


Внутри повторяемой функции. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как повторить проход через минуту?

- A) `time.Sleep`
- B) `RequeueAfter`
- C) вернуть `nil`
- D) перезапустить оператор

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как меняется пауза при повторяющихся ошибках?

<details>
<summary>Ответ</summary>


Растёт вдвое. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Какие поля отправляет apply?

<details>
<summary>Ответ</summary>


Только те, за которые отвечает клиент. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что отсекает `GenerationChangedPredicate`?

<details>
<summary>Ответ</summary>


Изменения без роста `generation`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Защищает ли `MergeFrom` от потери чужой правки?

<details>
<summary>Ответ</summary>


Нет, без оптимистичной блокировки. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что будет, если вернуть и `RequeueAfter`, и ошибку?

<details>
<summary>Ответ</summary>


Действует повтор по ошибке. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что вызывает время в аннотации дочернего объекта?

<details>
<summary>Ответ</summary>


Запись на каждом проходе и цикл. → [Экспертная теория](expert.ru.md)


</details>

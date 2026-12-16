---
title: "Упражнения: повторы и устойчивость"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
status: draft
updated: 2026-12-16
---

# Упражнения: повторы и устойчивость

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Добавить код

Повторяйте и `ResourceExhausted`. Что ещё нужно?

<details><summary>Подсказка</summary>

Задержка.

</details>

<details><summary>Решение</summary>

Добавить код в `RetryableStatusCodes` и увеличить backoff; иначе перегрузка усилится.

</details>

## 2. Идемпотентность

Как сделать `CreateOrder` безопасным для повтора?

<details><summary>Подсказка</summary>

Идентификатор запроса.

</details>

<details><summary>Решение</summary>

Поле `request_id`, уникальный индекс в базе; повторный запрос возвращает уже созданный заказ.

</details>

## 3. Health для сервиса

Как проверить конкретный сервис?

<details><summary>Подсказка</summary>

Поле `Service`.

</details>

<details><summary>Решение</summary>

```csharp
await health.CheckAsync(new HealthCheckRequest { Service = "greet.v1.Greeter" });
```
Сервис нужно сопоставить с проверками в настройках health.

</details>

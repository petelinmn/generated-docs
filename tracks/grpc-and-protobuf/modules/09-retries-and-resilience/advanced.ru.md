---
title: "Повторы и устойчивость: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Повторы и устойчивость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Когда повтор безопасен

Повторяйте только временные коды (обычно `Unavailable`) и только идемпотентные операции. Для записи добавьте идентификатор запроса и отбрасывайте дубликаты.

## Ограничения повторов

- задержка растёт экспоненциально с разбросом;
- повторы укладываются в deadline вызова;
- после получения заголовков ответа вызов «зафиксирован» и не повторяется;
- `retryThrottling` останавливает повторы, когда отказов слишком много.

## Hedging

Клиент отправляет копию, не дожидаясь отказа, и берёт первый ответ. Снижает хвостовую задержку, увеличивает нагрузку и годится только для идемпотентных методов. Retry и hedging для одного метода не сочетаются.

## Прочая устойчивость

Deadline, ограничение параллельности, отказ при перегрузке (`ResourceExhausted`), circuit breaker на стороне клиента или прокси.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Retry](https://grpc.io/docs/guides/retry/)
- [gRPC: Request hedging](https://grpc.io/docs/guides/request-hedging/)
- [gRPC: Health checking](https://grpc.io/docs/guides/health-checking/)
- [Transient fault handling with gRPC retries (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/retries)
- [gRPC health checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/health-checks)

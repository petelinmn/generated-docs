---
title: "gRPC и Protocol Buffers"
lang: ru
track: grpc-and-protobuf
kind: track
doc: overview
slug: grpc-and-protobuf
tags: [grpc, protobuf, rpc, http2, api]
versions: "gRPC, Protocol Buffers, .NET 11"
default_level: 4
status: draft
updated: 2026-12-28
---

# gRPC и Protocol Buffers

🌐 **Русский** · [English](overview.en.md)

## Коротко

gRPC — фреймворк удалённых вызовов (remote procedure call, RPC) поверх HTTP/2, а Protocol Buffers (protobuf) — компактный бинарный формат и язык описания схем. Контракт пишется в `.proto`, из него генерируются клиенты и серверы на разных языках. Трек идёт от первого сервиса к стримингу, безопасности, балансировке и формату на проводе.

**Пререквизиты:** [C#](../csharp/overview.ru.md) или [Python](../python/overview.ru.md), основы [сетей](../networks/overview.ru.md) (HTTP, TLS).

## Окружение

| Что | Инструмент |
|---|---|
| Языки примеров | C# (.NET 11, `Grpc.AspNetCore`), Python (`grpcio`) |
| Инструменты | `protoc`, `buf`, `grpcurl` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · RPC и gRPC](modules/01-rpc-and-grpc-intro/overview.ru.md) — зачем нужен, сравнение с REST и GraphQL, HTTP/2
- [02 · Protocol Buffers](modules/02-protobuf-basics/overview.ru.md) — `.proto`, типы, номера полей, кодирование
- [03 · Первый сервис](modules/03-first-service/overview.ru.md) — унарный вызов на C#, клиент на C# и Python
- [04 · Стриминг](modules/04-streaming/overview.ru.md) — серверный, клиентский и двунаправленный
- [05 · Ошибки и дедлайны](modules/05-errors-and-deadlines/overview.ru.md) — коды статусов, расширенная модель ошибок, дедлайны, отмена

### Часть 2. Продвинутые темы

- [06 · Эволюция схемы](modules/06-schema-evolution/overview.ru.md) — совместимость, `reserved`, `oneof`, `optional`, editions
- [07 · Метаданные и перехватчики](modules/07-metadata-and-interceptors/overview.ru.md) — авторизация, журналы, трассировка
- [08 · Безопасность](modules/08-security/overview.ru.md) — TLS и mTLS, токены, авторизация
- [09 · Повторы и устойчивость](modules/09-retries-and-resilience/overview.ru.md) — retry policy, hedging, проверка здоровья
- [10 · Балансировка и прокси](modules/10-load-balancing-and-proxies/overview.ru.md) — L4 и L7, Envoy, gRPC-Web, JSON transcoding

### Часть 3. Темы для опытных

- [11 · Формат на проводе](modules/11-wire-format/overview.ru.md) — varint, zigzag, длины, кадры HTTP/2
- [12 · Производительность](modules/12-performance/overview.ru.md) — каналы, соединения, сжатие, размеры сообщений
- [13 · Тестирование и инструменты](modules/13-testing-and-tooling/overview.ru.md) — `grpcurl`, reflection, `buf`: lint и проверка совместимости
- [14 · Проектирование API](modules/14-api-design/overview.ru.md) — рекомендации Google API, пагинация, долгие операции, версии
- [15 · Альтернативы](modules/15-alternatives/overview.ru.md) — Thrift, Avro, FlatBuffers, Cap'n Proto, Connect

## Связанные треки

- [ASP.NET Core](../aspnet-core/overview.ru.md) — хостинг gRPC-сервисов
- [Сети](../networks/overview.ru.md) — HTTP/2 и TLS
- [Архитектура и system design](../system-design/overview.ru.md) — API и микросервисы
- [Kafka](../kafka/overview.ru.md) — protobuf как формат сообщений
- [Kubernetes](../kubernetes/overview.ru.md) — балансировка gRPC в кластере
- [Распределённые системы](../distributed-systems/overview.ru.md) — RPC, таймауты и повторы
- [Безопасность приложений](../application-security/overview.ru.md) — безопасность API
- [Тестирование](../testing/overview.ru.md)
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [Наблюдаемость](../observability/overview.ru.md)
- [REST API](../rest/overview.ru.md)
- [Go: микросервисы](../go-microservices/overview.ru.md)
- Сравнение стилей: [REST API · Ревью дизайна и альтернативы](../rest/modules/14-design-review/overview.ru.md)

## Источники

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [Protocol Buffers: Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/)

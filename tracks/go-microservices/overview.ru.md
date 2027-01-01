---
title: "Go: микросервисы"
lang: ru
track: go-microservices
kind: track
doc: overview
slug: go-microservices
tags: [golang, microservices, grpc, messaging, observability]
versions: "Go 1.27, gRPC"
default_level: 4
status: draft
updated: 2027-01-01
---

# Go: микросервисы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о реализации микросервисов на [Go](../golang/overview.ru.md): контракты и gRPC, брокеры, согласованность данных, устойчивость и наблюдаемость. Паттерны без кода разобраны в треке [Микросервисная архитектура](../microservices/overview.ru.md).

**Пререквизиты:** Go: модули 01–12; полезны треки веб-сервисов и баз данных на Go.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — интернет-магазин из сервисов заказов, склада и оплаты.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | Go 1.27 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `go mod init learn`, вставить код в `main.go`, `go run .` |
| Серверы | брокер и база — в Docker |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Каркас сервиса](modules/01-service-skeleton/overview.ru.md) — структура проекта, конфигурация, остановка
- [02 · gRPC](modules/02-grpc/overview.ru.md) — protobuf, сервер и клиент, ошибки и дедлайны
- [03 · Контракты и эволюция](modules/03-contracts/overview.ru.md) — совместимость схем, версии, проверки в CI
- [04 · Брокеры сообщений](modules/04-messaging/overview.ru.md) — Kafka и NATS, подтверждения, повторная доставка

### Часть 2. Продвинутые темы

- [05 · Данные и outbox](modules/05-data-and-outbox/overview.ru.md) — база на сервис, transactional outbox, идемпотентность
- [06 · Саги](modules/06-sagas/overview.ru.md) — оркестрация и хореография, компенсации
- [07 · Устойчивость](modules/07-resilience/overview.ru.md) — таймауты, повторы, circuit breaker, ограничение нагрузки
- [08 · Наблюдаемость](modules/08-observability/overview.ru.md) — `slog`, OpenTelemetry, метрики, трассировка

### Часть 3. Темы для опытных

- [09 · Безопасность](modules/09-security/overview.ru.md) — mTLS, токены, передача идентичности
- [10 · Тестирование](modules/10-testing/overview.ru.md) — контрактные и интеграционные тесты, testcontainers
- [11 · Поставка](modules/11-delivery/overview.ru.md) — образы, Kubernetes, проверки здоровья, релизы

## Связанные треки

- [Go](../golang/overview.ru.md)
- [Go: веб-сервисы](../go-web/overview.ru.md)
- [Микросервисная архитектура](../microservices/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Kafka](../kafka/overview.ru.md)

## Источники

- [gRPC: Go](https://grpc.io/docs/languages/go/)
- [OpenTelemetry: Go](https://opentelemetry.io/docs/languages/go/)

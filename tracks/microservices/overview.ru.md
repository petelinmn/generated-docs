---
title: "Микросервисная архитектура"
lang: ru
track: microservices
kind: track
doc: overview
slug: microservices
tags: [microservices, architecture, patterns, distributed-systems, saga, api-gateway]
versions: "Python 3.13"
default_level: 4
status: draft
updated: 2026-12-23
---

# Микросервисная архитектура

🌐 **Русский** · [English](overview.en.md)

## Коротко

Микросервисы — способ строить систему из небольших сервисов, каждый из которых отвечает за свою часть бизнеса, владеет своими данными, разворачивается независимо и общается с другими по сети. Выигрыш — независимость команд и релизов, масштабирование по частям, изоляция сбоев. Цена — всё, что в монолите решал вызов функции и одна транзакция, теперь нужно решать явно: сетевые сбои, согласованность данных, наблюдаемость, развёртывание. Трек разбирает архитектуру как каталог **паттернов**: что за проблема, какое решение, чем оно оплачивается и когда его не применять.

**Пререквизиты:** [Архитектура и system design](../system-design/overview.ru.md) (модули 01–09), [Распределённые системы](../distributed-systems/overview.ru.md) (модули 01–03) — трек опирается на них и не повторяет теорию.

## Как читать трек

Модули читаются по порядку: первая часть объясняет, зачем и как разрезать систему и как сервисы общаются; вторая — паттерны, без которых микросервисы не живут в продакшене; третья — миграция, организация и опасные места. **Сквозной пример** — интернет-магазин: заказы, склад, оплата, доставка. Тот же магазин сначала живёт монолитом, затем разрезается на сервисы, и каждый паттерн решает конкретную проблему этой системы. Примеры в текстах — модели на Python в одном процессе: сеть, сбои и задержки имитируются, поэтому всё запускается без инфраструктуры.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.13: модели сервисов и сети в одном процессе, `sqlite3` из стандартной библиотеки |
| Реальные системы | [Docker](../docker/overview.ru.md) и [Kubernetes](../kubernetes/overview.ru.md) — по ссылкам из модулей про развёртывание |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | сохранить блок в файл и выполнить `py -3 файл.py` (Windows) или `python3 файл.py` |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Что такое микросервисы](modules/01-what-are-microservices/overview.ru.md) — монолит, модульный монолит, микросервисы, цена распределённости, когда выбирать
- [02 · Декомпозиция](modules/02-decomposition/overview.ru.md) — по бизнес-возможностям и поддоменам, ограниченные контексты, размер сервиса, признаки неудачного разреза
- [03 · Взаимодействие сервисов](modules/03-communication/overview.ru.md) — синхронные вызовы (REST, gRPC), асинхронные сообщения и события, выбор стиля
- [04 · Данные в микросервисах](modules/04-data-management/overview.ru.md) — база на сервис, владение данными, API composition, реплицированные представления
- [05 · Шлюз и обнаружение сервисов](modules/05-gateway-and-discovery/overview.ru.md) — API-шлюз, BFF, service discovery, балансировка, конфигурация

### Часть 2. Продвинутые темы

- [06 · Устойчивость](modules/06-resilience/overview.ru.md) — таймаут, повтор, circuit breaker, bulkhead, ограничение нагрузки, fallback
- [07 · Саги и согласованность](modules/07-sagas-and-consistency/overview.ru.md) — сага, хореография и оркестрация, transactional outbox, inbox, идемпотентные потребители
- [08 · Событийная архитектура](modules/08-event-driven/overview.ru.md) — виды событий, event sourcing, CQRS, эволюция схем событий
- [09 · Наблюдаемость](modules/09-observability/overview.ru.md) — логи, метрики, трассировка, correlation id, health checks
- [10 · Безопасность](modules/10-security/overview.ru.md) — аутентификация на границе, передача идентичности, mTLS, zero trust, секреты
- [11 · Тестирование](modules/11-testing/overview.ru.md) — пирамида тестов, контрактные тесты, компонентные тесты, тесты в продакшене
- [12 · Развёртывание и релизы](modules/12-deployment/overview.ru.md) — контейнеры, оркестратор, blue-green, canary, feature flags, GitOps

### Часть 3. Темы для опытных

- [13 · Миграция с монолита](modules/13-migration/overview.ru.md) — strangler fig, anti-corruption layer, branch by abstraction, разделение базы
- [14 · Sidecar и service mesh](modules/14-sidecar-and-service-mesh/overview.ru.md) — sidecar, ambassador, mesh, платформенная команда
- [15 · Версионирование и эволюция контрактов](modules/15-versioning-and-evolution/overview.ru.md) — совместимость API и событий, расширение и сужение, депрекация
- [16 · Организация и владение](modules/16-organization/overview.ru.md) — закон Конвея, Team Topologies, владение сервисом, платформа
- [17 · Антипаттерны](modules/17-antipatterns/overview.ru.md) — распределённый монолит, болтливые сервисы, общая база, нано-сервисы
- [18 · Много регионов и стоимость](modules/18-multi-region-and-cost/overview.ru.md) — многорегиональность, производительность, стоимость эксплуатации
- [19 · Разбор системы целиком](modules/19-case-study/overview.ru.md) — магазин от монолита до сервисов со всеми паттернами

## Связанные треки

- [Архитектура и system design](../system-design/overview.ru.md) — [архитектурные стили](../system-design/modules/11-architecture-styles/overview.ru.md), [надёжность](../system-design/modules/09-reliability-patterns/overview.ru.md), [распределённые транзакции](../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Распределённые системы](../distributed-systems/overview.ru.md) — теория сбоев, времени и согласованности
- [Дизайн ПО](../software-design/overview.ru.md) — DDD и принципы разделения
- [Kubernetes](../kubernetes/overview.ru.md), [Docker](../docker/overview.ru.md) — развёртывание
- [Kafka](../kafka/overview.ru.md), [RabbitMQ](../rabbitmq/overview.ru.md) — брокеры сообщений
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md) — синхронные вызовы между сервисами
- [Observability](../observability/overview.ru.md), [Identity](../identity/overview.ru.md), [Тестирование](../testing/overview.ru.md)
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [Microservices.io — Chris Richardson, Pattern language](https://microservices.io/patterns/index.html)
- [Fowler, Lewis. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microsoft. Architecting cloud-native .NET apps](https://learn.microsoft.com/dotnet/architecture/cloud-native/)

---
title: "Тестирование"
lang: ru
track: testing
kind: track
doc: overview
slug: testing
tags: [testing, unit-testing, tdd, mocking, integration-testing]
versions: "xUnit v3, pytest, .NET 11, Python 3.14"
default_level: 4
status: draft
updated: 2026-12-28
---

# Тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Тесты проверяют, что программа делает то, что от неё ждут, и защищают от поломок при изменениях. Общий трек не привязан к одному языку: он даёт виды тестов, дизайн тестов, TDD, тестовые дублёры, интеграционное, контрактное, property-based и мутационное тестирование, E2E и нагрузку. Примеры — на C# (xUnit v3) и Python (pytest).

**Пререквизиты:** [C#](../csharp/overview.ru.md) или [Python](../python/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Языки примеров | C# (.NET 11, xUnit v3), Python 3.14 (pytest) |
| Интеграционные тесты | Testcontainers, `WebApplicationFactory` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы тестирования](modules/01-testing-basics/overview.ru.md) — зачем, виды тестов, пирамида, AAA, FIRST
- [02 · Юнит-тесты](modules/02-unit-tests/overview.ru.md) — xUnit v3 и pytest, параметризация, фикстуры
- [03 · Тестовые дублёры](modules/03-test-doubles/overview.ru.md) — stub, mock, fake, spy: когда какой
- [04 · TDD](modules/04-tdd/overview.ru.md) — цикл красный-зелёный-рефакторинг, примеры, ограничения
- [05 · Дизайн тестов](modules/05-test-design/overview.ru.md) — граничные значения, классы эквивалентности, читаемость, антипаттерны

### Часть 2. Продвинутые темы

- [06 · Интеграционные тесты](modules/06-integration-tests/overview.ru.md) — `WebApplicationFactory`, Testcontainers, базы данных
- [07 · Контрактные и API-тесты](modules/07-contract-and-api-tests/overview.ru.md) — Pact, OpenAPI, consumer-driven contracts
- [08 · Property-based тесты](modules/08-property-based-testing/overview.ru.md) — FsCheck, Hypothesis, сжатие контрпримеров
- [09 · Мутационное тестирование](modules/09-mutation-testing/overview.ru.md) — Stryker, mutmut, покрытие и качество тестов
- [10 · Нестабильные и детерминированные тесты](modules/10-flaky-and-deterministic-tests/overview.ru.md) — время, случайность, параллелизм
- [11 · Организация тестов](modules/11-test-organisation/overview.ru.md) — структура, билдеры, тестовые данные, скорость

### Часть 3. Темы для опытных

- [12 · E2E и UI-тесты](modules/12-e2e-and-ui-tests/overview.ru.md) — Playwright, устойчивые селекторы, изоляция
- [13 · Нагрузочное тестирование](modules/13-load-testing/overview.ru.md) — k6, метрики, профили нагрузки
- [14 · Тестирование в production](modules/14-testing-in-production/overview.ru.md) — canary, feature flags, chaos engineering, синтетические проверки
- [15 · Стратегия тестирования](modules/15-testing-strategy/overview.ru.md) — что и как тестировать, метрики, место в CI
- [16 · Тесты для унаследованного кода](modules/16-testing-legacy-code/overview.ru.md) — characterization tests, швы, golden master

## Связанные треки

- [C#](../csharp/overview.ru.md) — xUnit и модульные тесты в C#-модулях
- [WPF: тестирование](../wpf/modules/18-testing/overview.ru.md) — view model, элементы в STA, UI Automation
- [Python](../python/overview.ru.md) — pytest в Python-модулях
- [Проектирование ПО](../software-design/overview.ru.md) — тестируемый дизайн, внедрение зависимостей
- [CI/CD](../cicd/overview.ru.md) — тесты в конвейере
- [ASP.NET Core](../aspnet-core/overview.ru.md) — `WebApplicationFactory`
- [Entity Framework Core](../entity-framework-core/overview.ru.md) — тесты с базой данных
- [Распределённые системы](../distributed-systems/overview.ru.md) — тестирование сбоев
- [Тестирование распределённых систем](../distributed-systems/modules/16-testing-distributed-systems/overview.ru.md)
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)

## Источники

- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [pytest documentation: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- Martin Fowler. [The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)

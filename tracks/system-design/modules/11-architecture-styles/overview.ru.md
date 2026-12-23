---
title: "Архитектурные стили"
lang: ru
track: system-design
kind: module
doc: overview
slug: 11-architecture-styles
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [system-design, architecture, modular-monolith, microservices, fitness-function, adr]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-07
---

# Архитектурные стили

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стиль определяет, как система разделена на части и как части общаются. Выбор зависит от команды, нагрузки и скорости изменений, а не от моды.

## Ключевые идеи

- Монолит — одна единица развёртывания, а не обязательно беспорядок.
- Модульный монолит держит границы внутри одного процесса.
- Микросервисы дают независимость ценой распределённости.
- Сетевой вызов медленнее и менее надёжен, чем вызов метода.
- Границы проводят по бизнес-возможностям.
- Правила архитектуры стоит проверять тестами.
- Решения записывают в ADR.

## Минимальный пример

```csharp
bus.Subscribe<OrderPlaced>(e => Invoices[e.OrderId] = e.Total);
```

## Когда применять, а когда нет

- ✅ Новый продукт: начните с модульного монолита.
- ✅ Несколько команд мешают друг другу выпускать изменения.
- ❌ Микросервисы для команды из трёх человек без причины.
- ❌ Разделение по техническим слоям на отдельные сервисы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стили и их цена, модульный монолит |
| [2. Продвинутая теория](advanced.ru.md) | границы, связанность, fitness functions, миграция, ADR |
| [3. Экспертная теория](expert.ru.md) | цена сети, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/Examples/) | модульный монолит, проверка границ |
| [6. Тесты](code/Tests/) | `dotnet test` в папке `code/` |

## Связанные материалы

- [Микросервисная архитектура](../../../microservices/overview.ru.md) — отдельный трек со всеми паттернами
- Пререквизиты: [сообщения и события](../08-messaging-and-events/overview.ru.md), [распределённые транзакции](../10-distributed-transactions/overview.ru.md)
- Внутри приложения: [C#: архитектура](../../../csharp/modules/21-architecture/overview.ru.md)
- Развёртывание: [Kubernetes: deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Представления, функции и триггеры в PostgreSQL](../../../postgresql/modules/07-views-functions/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md) — принципы и паттерны внутри приложения
- Проектирование ПО: [10 · Архитектурные шаблоны](../../../software-design/modules/10-architectural-patterns/overview.ru.md)
- [Облака: мультиоблако и миграция](../../../cloud/modules/17-multicloud-and-migration/overview.ru.md)

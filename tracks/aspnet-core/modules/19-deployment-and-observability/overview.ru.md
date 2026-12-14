---
title: "Развёртывание и наблюдаемость"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 19-deployment-and-observability
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Развёртывание и наблюдаемость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение нужно собрать, запустить там, где его используют, и понимать, что с ним происходит. Для этого есть `dotnet publish`, контейнерные образы, health checks и три вида телеметрии: логи, метрики и трассировки.

## Ключевые идеи

- Публикация даёт набор файлов, который не требует SDK.
- Образы .NET слушают порт 8080 и работают не от root.
- Liveness отвечает «жив ли процесс», readiness — «можно ли слать трафик».
- Метрики и трассировки уже встроены в ASP.NET Core.
- OpenTelemetry отправляет их в любую совместимую систему.

## Минимальный пример

```csharp
builder.Services.AddHealthChecks();
app.MapHealthChecks("/healthz");
```

## Когда применять, а когда нет

- ✅ Health checks и структурные логи — с первого дня.
- ❌ Не проверяй внешние зависимости в liveness: их сбой вызовет бесполезные перезапуски.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | публикация, контейнер, health checks |
| [2. Продвинутая теория](advanced.ru.md) | логи, метрики, трассировки и OpenTelemetry |
| [3. Экспертная теория](expert.ru.md) | liveness и readiness, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 19-deployment-and-observability level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 19-deployment-and-observability level 6` |

## Связанные материалы

- Пререквизиты: [01 · Хостинг](../01-hosting/overview.ru.md)
- Инфраструктура: [Docker](../../../docker/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md)
- Библиотека: [Serilog](../../../csharp/libraries/serilog/overview.ru.md)
- Следующий шаг: [20 · Razor Pages](../20-razor-pages/overview.ru.md)

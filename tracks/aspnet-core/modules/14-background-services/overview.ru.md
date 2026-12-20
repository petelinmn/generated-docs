---
title: "Фоновые сервисы"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 14-background-services
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Фоновые сервисы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Фоновый сервис работает внутри веб-приложения, пока оно живёт: разбирает очередь, выполняет задачи по расписанию, поддерживает соединения. Его основа — интерфейс `IHostedService` и базовый класс `BackgroundService`.

## Ключевые идеи

- Хост запускает сервисы при старте и останавливает при завершении.
- `BackgroundService` — это цикл в `ExecuteAsync` с токеном остановки.
- Scoped-сервисы берут из своего scope.
- Очередь в памяти теряется при перезапуске.
- Необработанное исключение останавливает хост.

## Минимальный пример

```csharp
builder.Services.AddHostedService<CleanupService>();
```

## Когда применять, а когда нет

- ✅ Лёгкие задачи, потеря которых при перезапуске допустима или восстановима.
- ❌ Важные задачи без надёжной очереди: используй брокер или библиотеку с хранением.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | IHostedService, BackgroundService, scope в фоне |
| [2. Продвинутая теория](advanced.ru.md) | очередь на Channel, периодические задачи, остановка |
| [3. Экспертная теория](expert.ru.md) | исключения и порядок запуска, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 14-background-services level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 14-background-services level 6` |

## Связанные материалы

- Пререквизиты: [01 · Хостинг](../01-hosting/overview.ru.md), [07 · DI](../07-configuration-and-di/overview.ru.md)
- Рецепт: [фоновые задачи](../../../csharp/recipes/background-jobs/overview.ru.md)
- Надёжные очереди: [RabbitMQ](../../../rabbitmq/overview.ru.md), [Kafka](../../../kafka/overview.ru.md)
- Следующий шаг: [15 · Интеграционные тесты](../15-integration-testing/overview.ru.md)
- C#: [Справочник DI, Options и Configuration](../../../csharp/modules/13a-di-options-configuration-catalog/overview.ru.md)

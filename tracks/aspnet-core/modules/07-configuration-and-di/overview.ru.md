---
title: "Конфигурация, DI и options в вебе"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 07-configuration-and-di
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Конфигурация, DI и options в вебе

🌐 **Русский** · [English](overview.en.md)

## Коротко

ASP.NET Core строится вокруг контейнера зависимостей и конфигурации. Веб добавляет к ним главное понятие — scope на запрос: scoped-сервис один на запрос и уничтожается после него. Основы DI и конфигурации описаны в [треке C#](../../../csharp/modules/13-di-config-logging/overview.ru.md), здесь — то, что важно в веб-приложении.

## Ключевые идеи

- Каждый запрос получает свой scope: `HttpContext.RequestServices`.
- Singleton не должен держать scoped-сервис.
- Настройки читают через типизированные options.
- `ValidateOnStart` роняет приложение при старте, а не на первом запросе.
- Scope вне запроса создают явно.

## Минимальный пример

```csharp
builder.Services.AddScoped<OrderService>();
builder.Services.AddOptions<ShopOptions>().BindConfiguration("Shop").ValidateDataAnnotations().ValidateOnStart();
```

## Когда применять, а когда нет

- ✅ Scoped — для всего, что живёт в рамках запроса (например, `DbContext`).
- ❌ Не бери сервисы через `RequestServices.GetService` там, где их можно получить параметром.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | scope запроса, время жизни, чтение настроек |
| [2. Продвинутая теория](advanced.ru.md) | options с проверкой, keyed services, фабрики |
| [3. Экспертная теория](expert.ru.md) | captive dependency, перезагрузка настроек, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 07-configuration-and-di level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 07-configuration-and-di level 6` |

## Связанные материалы

- Пререквизиты: [DI, конфигурация и логирование в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md), [01 · Хостинг](../01-hosting/overview.ru.md)
- Паттерны: [проектирование ПО](../../../software-design/overview.ru.md)
- Следующий шаг: [08 · Обработка ошибок](../08-error-handling/overview.ru.md)
- C#: [Справочник DI, Options и Configuration](../../../csharp/modules/13a-di-options-configuration-catalog/overview.ru.md)

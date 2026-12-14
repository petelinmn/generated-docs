---
title: "Хостинг и запуск приложения"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 01-hosting
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Хостинг и запуск приложения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение ASP.NET Core — это обычная консольная программа. `WebApplication.CreateBuilder` собирает хост: конфигурацию, логирование, контейнер зависимостей и сервер Kestrel. `Build` создаёт приложение, к которому добавляют middleware и конечные точки, а `Run` запускает сервер и ждёт остановки.

## Ключевые идеи

- До `Build` регистрируют сервисы, после — настраивают конвейер.
- Окружение (`Development`, `Production`) меняет поведение и набор настроек.
- Конфигурация складывается из слоёв, поздний слой побеждает.
- Адреса задаются настройками, а не кодом.
- При остановке приложение доделывает текущие запросы.

## Минимальный пример

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Hello");
app.Run();
```

## Когда применять, а когда нет

- ✅ `CreateBuilder` — для обычных приложений и API.
- ✅ `CreateSlimBuilder` — когда важен размер и Native AOT.
- ❌ Старые `IWebHostBuilder` и класс `Startup` в новых проектах не нужны.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | WebApplication, окружения, адреса |
| [2. Продвинутая теория](advanced.ru.md) | порядок конфигурации, жизненный цикл, корректная остановка |
| [3. Экспертная теория](expert.ru.md) | варианты builder, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 01-hosting level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 01-hosting level 6` |

## Связанные материалы

- Пререквизиты: [DI, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- Кратко о веб-API: [Minimal API в треке C#](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- Следующий шаг: [02 · Конвейер middleware](../02-middleware/overview.ru.md)

---
title: "Производительность и Native AOT"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 17-performance-and-aot
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Производительность и Native AOT

🌐 **Русский** · [English](overview.en.md)

## Коротко

Производительность веб-приложения — это задержка, пропускная способность и память под нагрузкой. ASP.NET Core быстр из коробки; потери чаще всего возникают в своём коде: блокировках, лишних аллокациях, запросах к базе.

## Ключевые идеи

- Сначала измерь, потом меняй.
- Не блокируй потоки пула.
- Большие данные передавай потоком, а не целиком в памяти.
- Защищайся от перегрузки таймаутами и ограничением частоты.
- Native AOT ускоряет старт и уменьшает память ценой ограничений.

## Минимальный пример

```csharp
builder.Services.AddResponseCompression();
app.UseResponseCompression();
```

## Когда применять, а когда нет

- ✅ Оптимизации там, где измерения показали проблему.
- ❌ Не усложняй код ради микросекунд на конечной точке, которая ждёт базу сотни миллисекунд.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | асинхронность, сжатие, что измерять |
| [2. Продвинутая теория](advanced.ru.md) | таймауты, ограничение частоты, генерация JSON |
| [3. Экспертная теория](expert.ru.md) | Native AOT, подвохи значений по умолчанию, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 17-performance-and-aot level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 17-performance-and-aot level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md), [12 · Кэширование](../12-caching/overview.ru.md)
- Рецепт: [rate limiting](../../../csharp/recipes/rate-limiting/overview.ru.md)
- В C#: [память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md), [производительность](../../../csharp/modules/19-performance/overview.ru.md)
- Следующий шаг: [18 · SignalR и gRPC](../18-realtime-and-grpc/overview.ru.md)

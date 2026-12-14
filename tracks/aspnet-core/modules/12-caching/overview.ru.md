---
title: "Кэширование"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 12-caching
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Кэширование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кэш хранит готовый результат, чтобы не вычислять его снова. В ASP.NET Core есть кэш данных (`IMemoryCache`, `IDistributedCache`, `HybridCache`), кэш ответов на сервере (output caching) и управление кэшем клиента и прокси через заголовки HTTP.

## Ключевые идеи

- Главная трудность — не положить, а вовремя убрать.
- У каждой записи должны быть срок жизни и ограничение объёма.
- `HybridCache` объединяет память и распределённый кэш и защищает от stampede.
- Output caching кэширует целый ответ.
- Персональные данные не кэшируют под общим ключом.

## Минимальный пример

```csharp
builder.Services.AddOutputCache();
app.UseOutputCache();
app.MapGet("/report", BuildReport).CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));
```

## Когда применять, а когда нет

- ✅ Дорогие и часто читаемые данные, которые могут быть слегка устаревшими.
- ❌ Если данные должны быть точными в каждый момент или запрашиваются редко.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | IMemoryCache, output caching |
| [2. Продвинутая теория](advanced.ru.md) | HybridCache, теги и инвалидация, HTTP-кэш |
| [3. Экспертная теория](expert.ru.md) | stampede, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 12-caching level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 12-caching level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md)
- Рецепт: [кэширование](../../../csharp/recipes/caching/overview.ru.md)
- Распределённый кэш: [Redis](../../../redis/overview.ru.md)
- Следующий шаг: [13 · HTTP-клиенты](../13-http-clients/overview.ru.md)

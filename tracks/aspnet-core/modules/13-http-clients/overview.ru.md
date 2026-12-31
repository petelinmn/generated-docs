---
title: "Исходящие HTTP-вызовы"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 13-http-clients
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Исходящие HTTP-вызовы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Веб-приложения часто вызывают другие сервисы. `HttpClient` в .NET нужно правильно создавать и переиспользовать: `IHttpClientFactory` управляет обработчиками и соединениями, а стандартный обработчик устойчивости добавляет таймауты, повторы и предохранитель.

## Ключевые идеи

- Не создавай `new HttpClient()` на каждый запрос.
- Типизированный клиент прячет адреса и форматы за интерфейсом методов.
- `DelegatingHandler` — это middleware для исходящих вызовов.
- Повторять можно только то, что безопасно повторить.
- У каждого вызова есть таймаут и токен отмены.

## Минимальный пример

```csharp
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https://catalog.example.com/"));
```

## Когда применять, а когда нет

- ✅ Фабрика — в любом серверном приложении с DI.
- ❌ В короткой консольной утилите достаточно одного `HttpClient` на всё время работы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | IHttpClientFactory, типизированные клиенты |
| [2. Продвинутая теория](advanced.ru.md) | обработчики, устойчивость, отмена |
| [3. Экспертная теория](expert.ru.md) | пул соединений, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 13-http-clients level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 13-http-clients level 6` |

## Связанные материалы

- Пререквизиты: [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md), [07 · DI](../07-configuration-and-di/overview.ru.md)
- Рецепт: [устойчивый HTTP-клиент](../../../csharp/recipes/http-client-resilience/overview.ru.md)
- Библиотеки: [Polly](../../../csharp/libraries/polly/overview.ru.md), [Refit](../../../csharp/libraries/refit/overview.ru.md)
- Безопасность: [SSRF](../../../application-security/modules/06-ssrf/overview.ru.md)
- Следующий шаг: [14 · Фоновые сервисы](../14-background-services/overview.ru.md)
- [08 · HTTP-клиент (Rust web)](../../../rust-web/modules/08-http-client/overview.ru.md)

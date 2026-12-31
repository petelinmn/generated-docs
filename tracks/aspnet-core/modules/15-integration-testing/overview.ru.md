---
title: "Интеграционные тесты"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 15-integration-testing
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Интеграционные тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Интеграционный тест поднимает всё приложение в памяти и обращается к нему обычным `HttpClient`. Так проверяются маршруты, привязка, middleware, авторизация и сериализация вместе, без сети и отдельного сервера.

## Ключевые идеи

- `WebApplicationFactory<Program>` строит настоящее приложение с тестовым сервером.
- Зависимости заменяют в `ConfigureTestServices`.
- Внешние системы подменяют или запускают в контейнерах.
- Тесты не должны зависеть друг от друга.
- Юнит-тесты не заменяются: они быстрее и точнее указывают на ошибку.

## Минимальный пример

```csharp
public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_returns_ok() =>
        Assert.Equal(HttpStatusCode.OK, (await factory.CreateClient().GetAsync("/health")).StatusCode);
}
```

## Когда применять, а когда нет

- ✅ Основные сценарии API, авторизация, формат ошибок.
- ❌ Все ветки бизнес-логики через HTTP: это долго, для них есть юнит-тесты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | WebApplicationFactory, первые проверки |
| [2. Продвинутая теория](advanced.ru.md) | подмена сервисов и аутентификации, изоляция |
| [3. Экспертная теория](expert.ru.md) | устройство тестового сервера, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 15-integration-testing level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 15-integration-testing level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md), [интеграционные тесты в C#](../../../csharp/modules/17-testing-integration/overview.ru.md)
- Следующий шаг: [16 · Kestrel и протоколы](../16-kestrel-and-protocols/overview.ru.md)
- [09 · Тестирование сервиса (Rust web)](../../../rust-web/modules/09-testing/overview.ru.md)

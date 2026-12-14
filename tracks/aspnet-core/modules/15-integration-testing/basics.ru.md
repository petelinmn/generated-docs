---
title: "Интеграционные тесты: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Интеграционные тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [тестирование в C#](../../../csharp/modules/17-testing-integration/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Юнит-тест обработчика не увидит, что маршрут опечатан, фильтр не подключён или JSON называется иначе.

## Тестовый сервер

`WebApplicationFactory` из пакета `Microsoft.AspNetCore.Mvc.Testing` берётся в тестовом проекте со ссылкой на приложение. Ниже тот же механизм в одном файле: `TestServer` из пакета `Microsoft.AspNetCore.TestHost`.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseTestServer();
var app = builder.Build();
app.MapGet("/todos/{id:int}", (int id) => id == 1 ? Results.Ok(new { id, title = "learn" }) : Results.NotFound());
await app.StartAsync();

var client = app.GetTestClient();
Console.WriteLine(client.BaseAddress);
Console.WriteLine(await client.GetStringAsync("/todos/1"));
Console.WriteLine((int)(await client.GetAsync("/todos/2")).StatusCode);
await app.StopAsync();
```

```text
http://localhost/
{"id":1,"title":"learn"}
404
```

Порт не открывается: запросы передаются внутри процесса.

## Проект тестов

```bash
dotnet new install xunit.v3.templates
dotnet new xunit3 -o Tests
dotnet add Tests package Microsoft.AspNetCore.Mvc.Testing
dotnet add Tests reference App
dotnet test
```

Для запуска через `dotnet test` в .NET 10+ в `global.json` указывают `"test": { "runner": "Microsoft.Testing.Platform" }`. `Program` приложения должен быть виден тестам. С top-level statements в .NET 10+ класс `Program` уже публичный; в более ранних версиях добавляли `public partial class Program;`.

## Ошибки новичка

- ❌ Тесты ходят во внешние сервисы.
- ❌ Проверять только код ответа, но не тело.
- ❌ Общее изменяемое состояние между тестами.

## Связанные материалы

- [Интеграционные тесты в C#](../../../csharp/modules/17-testing-integration/advanced.ru.md)

## Источники

- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-11.0)

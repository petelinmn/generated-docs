---
title: "Упражнения: интеграционным тестам"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: интеграционным тестам

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверка тела

**Задача:** проверь, что `POST` возвращает `201`, `Location` и тело.

**Ожидаемый результат:**

```text
201 /items/1 tea
```

<details><summary>Подсказка</summary>

`ReadFromJsonAsync`.

</details>

<details><summary>Решение</summary>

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
app.MapPost("/items", (Item item) => TypedResults.Created("/items/1", item));
await app.StartAsync();

var response = await app.GetTestClient().PostAsJsonAsync("/items", new Item("tea"));
var body = await response.Content.ReadFromJsonAsync<Item>();
Console.WriteLine($"{(int)response.StatusCode} {response.Headers.Location} {body!.Name}");
await app.StopAsync();

record Item(string Name);
```

</details>

## 2. 🟡 Фиксированное время

**Задача:** конечная точка возвращает дату из `TimeProvider`; подмени его.

**Ожидаемый результат:**

```text
2030-01-02
```

<details><summary>Подсказка</summary>

Унаследуйся от `TimeProvider` и переопредели `GetUtcNow`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseTestServer();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TimeProvider>(new Fixed());

var app = builder.Build();
app.MapGet("/date", (TimeProvider time) => time.GetUtcNow().ToString("yyyy-MM-dd"));
await app.StartAsync();
Console.WriteLine(await app.GetTestClient().GetStringAsync("/date"));
await app.StopAsync();

class Fixed : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2030, 1, 2, 0, 0, 0, TimeSpan.Zero);
}
```

</details>

## 3. 🟡 Изоляция

**Задача:** покажи, что общий сервер переносит состояние между проверками, а новый — нет.

**Ожидаемый результат:**

```text
1
2
1
```

<details><summary>Подсказка</summary>

Вынеси создание приложения в метод.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;

var shared = await Create();
Console.WriteLine(await shared.GetStringAsync("/next"));
Console.WriteLine(await shared.GetStringAsync("/next"));
Console.WriteLine(await (await Create()).GetStringAsync("/next"));

static async Task<HttpClient> Create()
{
    var builder = WebApplication.CreateBuilder();
    builder.WebHost.UseTestServer();
    builder.Logging.ClearProviders();
    builder.Services.AddSingleton<Counter>();
    var app = builder.Build();
    app.MapGet("/next", (Counter c) => c.Next());
    await app.StartAsync();
    return app.GetTestClient();
}

class Counter { private int value; public int Next() => Interlocked.Increment(ref value); }
```

</details>

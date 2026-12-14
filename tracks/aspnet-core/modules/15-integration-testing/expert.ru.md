---
title: "Интеграционные тесты: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Интеграционные тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Фабрика находит точку входа приложения, перехватывает построение хоста, заменяет Kestrel на `TestServer` и применяет настройки теста. `HttpClient` получает обработчик, который вызывает конвейер напрямую.

```mermaid
flowchart LR
    T[Test] --> C[HttpClient] --> H[TestServer handler] --> P[Real middleware pipeline] --> E[Endpoints]
```

## Справочник

| Что | Как |
|---|---|
| окружение | `UseEnvironment` |
| настройки | `UseSetting`, `ConfigureAppConfiguration` |
| сервисы | `ConfigureTestServices` |
| клиент | `CreateClient(new WebApplicationFactoryClientOptions { … })` |
| сервисы приложения | `factory.Services.CreateScope()` |
| настоящий порт (для браузера) | `UseKestrel` у фабрики, .NET 10+ |

## Подвохи

### Значения по умолчанию у тестового клиента отличаются от настоящих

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
app.MapGet("/who", (HttpContext c) => $"scheme={c.Request.Scheme} ip={c.Connection.RemoteIpAddress?.ToString() ?? "null"} protocol={c.Request.Protocol}");
await app.StartAsync();
Console.WriteLine(await app.GetTestClient().GetStringAsync("/who"));
await app.StopAsync();
```

```text
scheme=http ip=null protocol=HTTP/1.1
```

Нет ни TCP, ни адреса клиента. Логика, зависящая от IP, TLS или протокола, этим тестом не проверяется.

### Настройки, прочитанные слишком рано

Если приложение читает `builder.Configuration["X"]` до построения хоста, значения, добавленные тестом через `ConfigureAppConfiguration`, туда уже не попадут. Используй `UseSetting` или читай настройки через options.

## Компромиссы и альтернативы

- В памяти — быстро; настоящий порт нужен для браузерных тестов (Playwright).
- Подмены делают тест стабильным, но отдаляют от реальности.
- Aspire поднимает всё распределённое приложение для сквозных тестов.

## Вопросы с собеседований

**1. Чем интеграционный тест отличается от юнит-теста?**

<details><summary>Ответ</summary>

Проверяет совместную работу компонентов.

</details>

**2. Что делает `WebApplicationFactory`?**

<details><summary>Ответ</summary>

Поднимает приложение с тестовым сервером и даёт клиента.

</details>

**3. Открывается ли порт?**

<details><summary>Ответ</summary>

По умолчанию нет.

</details>

**4. Как заменить сервис?**

<details><summary>Ответ</summary>

`ConfigureTestServices`.

</details>

**5. Почему плох InMemory-провайдер?**

<details><summary>Ответ</summary>

Не соблюдает реляционные ограничения и транзакции.

</details>

**6. Как тестировать защищённые конечные точки?**

<details><summary>Ответ</summary>

Тестовой схемой аутентификации.

</details>

**7. Как сделать время детерминированным?**

<details><summary>Ответ</summary>

`TimeProvider`.

</details>

**8. Зачем изолировать данные?**

<details><summary>Ответ</summary>

Чтобы порядок тестов не влиял на результат.

</details>

**9. Почему тест получил `200` вместо `401`?**

<details><summary>Ответ</summary>

Клиент прошёл по перенаправлению на страницу входа.

</details>

**10. Что не проверит `TestServer`?**

<details><summary>Ответ</summary>

Сеть, TLS, поведение Kestrel и прокси.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| поднять приложение | `WebApplicationFactory<Program>` |
| подмена | `ConfigureTestServices` |
| пользователь | тестовая схема |
| база | контейнер |

## Связанные материалы

- [10 · Авторизация](../10-authorization/overview.ru.md)

## Источники

- [.NET: WebApplicationFactory API](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.testing.webapplicationfactory-1?view=aspnetcore-11.0)

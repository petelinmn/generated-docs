---
title: "Kestrel и протоколы: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Kestrel и протоколы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** основы HTTP и TLS · **Время:** ~1 ч

## Зачем это нужно

Между сетью и твоим кодом стоит сервер. От его настроек зависит, какие запросы вообще дойдут до приложения.

## Адреса

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(System.Net.IPAddress.Loopback, 0));
var app = builder.Build();
app.MapGet("/", (HttpContext c) => c.Request.Protocol);

await app.StartAsync();
var address = app.Urls.First();
Console.WriteLine(address.StartsWith("http://127.0.0.1:"));
using var http = new HttpClient { BaseAddress = new Uri(address) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
True
HTTP/1.1
```

Без кода адреса задают так: `--urls`, `ASPNETCORE_URLS`, `ASPNETCORE_HTTP_PORTS` или секция `Kestrel:Endpoints` в конфигурации. `localhost` слушает только свою машину, `0.0.0.0` или `*` — все интерфейсы.

## HTTPS

Для разработки есть сертификат `dotnet dev-certs https --trust`. В проде сертификат задают в конфигурации Kestrel или завершают TLS на прокси.

## Ошибки новичка

- ❌ Слушать `localhost` внутри контейнера → снаружи не достучаться.
- ❌ Использовать сертификат разработки в проде.

## Связанные материалы

- [Адреса и запуск](../01-hosting/basics.ru.md)

## Источники

- [ASP.NET Core: Kestrel web server](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel?view=aspnetcore-11.0)
- [ASP.NET Core: Configure endpoints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-11.0)

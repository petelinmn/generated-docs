---
title: "Kestrel и протоколы: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Kestrel и протоколы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## HTTP/2 без TLS

По умолчанию конечная точка объявлена как `Http1AndHttp2`, но без TLS браузеры и клиенты не могут договориться о HTTP/2, и используется HTTP/1.1. Внутри сети (например, для gRPC) можно включить только HTTP/2:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(System.Net.IPAddress.Loopback, 0, listen => listen.Protocols = HttpProtocols.Http2));
var app = builder.Build();
app.MapGet("/", (HttpContext c) => c.Request.Protocol);

await app.StartAsync();
using var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var request = new HttpRequestMessage(HttpMethod.Get, "/") { Version = new Version(2, 0), VersionPolicy = HttpVersionPolicy.RequestVersionExact };
Console.WriteLine(await (await http.SendAsync(request)).Content.ReadAsStringAsync());
await app.StopAsync();
```

```text
HTTP/2
```

HTTP/3 работает поверх QUIC (UDP), требует TLS и поддержки в системе (`libmsquic` в Linux); включается `Http1AndHttp2AndHttp3`.

## Лимиты

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 10);
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/", async (HttpRequest r) =>
{
    using var reader = new StreamReader(r.Body);
    return await reader.ReadToEndAsync();
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var body in new[] { "short", "a much longer body" })
    Console.WriteLine((int)(await http.PostAsync("/", new StringContent(body))).StatusCode);
await app.StopAsync();
```

```text
200
413
```

## За reverse proxy

Прокси (nginx, YARP, балансировщик) принимает TLS и обращается к Kestrel по HTTP. Исходные схема и адрес клиента приходят в заголовках `X-Forwarded-*`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto });

app.MapGet("/", (HttpContext c) => $"{c.Request.Scheme} {c.Connection.RemoteIpAddress}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
http.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
http.DefaultRequestHeaders.Add("X-Forwarded-For", "203.0.113.7");
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
https 203.0.113.7
```

Заголовки приняты, потому что запрос пришёл с loopback, а он доверен по умолчанию.

## Лучшие практики

- `UseForwardedHeaders` — в самом начале конвейера.
- Перечисли адреса своих прокси явно.
- Лимиты для загрузки файлов повышай только на нужной конечной точке.

## Частые ошибки

- ❌ Бесконечный редирект на HTTPS за прокси без forwarded headers.
- ❌ Очистить списки доверенных прокси «чтобы заработало».

## Связанные материалы

- [18 · SignalR и gRPC](../18-realtime-and-grpc/overview.ru.md)

## Источники

- [ASP.NET Core: Proxy servers and load balancers](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-11.0)
- [ASP.NET Core: HTTP/3 with Kestrel](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/http3?view=aspnetcore-11.0)

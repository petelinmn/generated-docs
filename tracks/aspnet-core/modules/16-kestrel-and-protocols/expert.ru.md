---
title: "Kestrel и протоколы: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Kestrel и протоколы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Соединение проходит через цепочку connection middleware (логирование, TLS), затем разбирается по протоколу. На каждый запрос или поток HTTP/2 создаётся `HttpContext` из набора features.

```mermaid
flowchart LR
    N[Socket or QUIC] --> T[TLS] --> P[HTTP/1.1, 2 or 3 parser] --> F[Features and HttpContext] --> M[Middleware]
```

## Справочник

| Лимит | По умолчанию |
|---|---|
| `MaxRequestBodySize` | 30 000 000 байт |
| `MaxRequestHeadersTotalSize` | 32 КБ |
| `MaxRequestLineSize` | 8 КБ |
| `RequestHeadersTimeout` | 30 с |
| `KeepAliveTimeout` | 130 с |
| `MaxConcurrentConnections` | не ограничено |
| `MinRequestBodyDataRate` | 240 байт/с после 5 с |
| `Http2.MaxStreamsPerConnection` | 100 |

### Что нового в .NET 11

- `ListenOptions.UseTlsClientHelloListener` вместо устаревшего `TlsClientHelloBytesCallback`; `ITlsHandshakeFeature.Exception` для неудачных рукопожатий.
- `RequestHeadersTimeout` действует и на разорванные на части трейлеры HTTP/2 и HTTP/3.
- Строже соблюдается протокол HTTP: некоторые некорректные запросы теперь отклоняются.

## Подвохи

### Кому доверяют заголовки

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var trustAll = args.Length > 0;
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var options = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor };
options.KnownProxies.Clear();
options.KnownIPNetworks.Clear();
options.KnownProxies.Add(System.Net.IPAddress.Parse("10.0.0.1"));
app.Map("/strict", branch => branch.UseForwardedHeaders(options).Run(c => c.Response.WriteAsync($"{c.Connection.RemoteIpAddress}")));

var open = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor };
open.KnownProxies.Clear();
open.KnownIPNetworks.Clear();
app.Map("/open", branch => branch.UseForwardedHeaders(open).Run(c => c.Response.WriteAsync($"{c.Connection.RemoteIpAddress}")));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
http.DefaultRequestHeaders.Add("X-Forwarded-For", "203.0.113.7");
Console.WriteLine("strict " + await http.GetStringAsync("/strict"));
Console.WriteLine("open " + await http.GetStringAsync("/open"));
await app.StopAsync();
```

```text
strict 127.0.0.1
open 203.0.113.7
```

Пустые оба списка означают не «никому», а «всем»: любой клиент сможет подделать свой адрес.

## Компромиссы и альтернативы

- Kestrel напрямую проще; прокси даёт TLS, кэш, балансировку и несколько приложений на одном адресе.
- HTTP.sys — альтернатива в Windows с аутентификацией Windows и общими портами.
- IIS может размещать приложение внутри своего процесса.

## Вопросы с собеседований

**1. Что такое Kestrel?**

<details><summary>Ответ</summary>

Кроссплатформенный веб-сервер ASP.NET Core.

</details>

**2. Нужен ли перед ним прокси?**

<details><summary>Ответ</summary>

Не обязательно; нужен, когда требуются его функции.

</details>

**3. Зачем forwarded headers?**

<details><summary>Ответ</summary>

Восстановить схему и адрес клиента за прокси.

</details>

**4. Чем опасно доверять им всем?**

<details><summary>Ответ</summary>

Клиент подделает адрес и схему.

</details>

**5. Что меняет HTTP/2?**

<details><summary>Ответ</summary>

Мультиплексирование потоков в одном соединении и сжатие заголовков.

</details>

**6. А HTTP/3?**

<details><summary>Ответ</summary>

QUIC поверх UDP, нет блокировки начала очереди на уровне TCP.

</details>

**7. Лимит тела по умолчанию?**

<details><summary>Ответ</summary>

30 000 000 байт.

</details>

**8. Зачем минимальная скорость передачи тела?**

<details><summary>Ответ</summary>

Защита от медленных запросов (slowloris).

</details>

**9. Почему в контейнере не слушать `localhost`?**

<details><summary>Ответ</summary>

Трафик снаружи не придёт на loopback.

</details>

**10. Что такое h2c?**

<details><summary>Ответ</summary>

HTTP/2 без TLS.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| порт в контейнере | `ASPNETCORE_HTTP_PORTS` |
| лимит тела | `Limits.MaxRequestBodySize` |
| за прокси | `UseForwardedHeaders` |
| gRPC без TLS | `HttpProtocols.Http2` |

## Связанные материалы

- [19 · Развёртывание](../19-deployment-and-observability/overview.ru.md)

## Источники

- [ASP.NET Core: Kestrel options](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/options?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)

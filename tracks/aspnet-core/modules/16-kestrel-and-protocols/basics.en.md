---
title: "Kestrel and protocols: basics"
lang: en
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

# Kestrel and protocols: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP and TLS basics · **Time:** ~1 h

## Why you need this

A server stands between the network and your code. Its settings determine which requests reach the application at all.

## Addresses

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

Without code, addresses are set with `--urls`, `ASPNETCORE_URLS`, `ASPNETCORE_HTTP_PORTS` or the `Kestrel:Endpoints` section of the configuration. `localhost` listens only to your own machine, `0.0.0.0` or `*` to all interfaces.

## HTTPS

For development there is the `dotnet dev-certs https --trust` certificate. In production the certificate is set in the Kestrel configuration or TLS is terminated on a proxy.

## Beginner mistakes

- ❌ Listening on `localhost` inside a container → unreachable from outside.
- ❌ Using the development certificate in production.

## Related materials

- [Addresses and running](../01-hosting/basics.en.md)

## Sources

- [ASP.NET Core: Kestrel web server](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel?view=aspnetcore-11.0)
- [ASP.NET Core: Configure endpoints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-11.0)

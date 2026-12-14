---
title: "Kestrel and protocols: advanced"
lang: en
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

# Kestrel and protocols: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## HTTP/2 without TLS

By default an endpoint is declared as `Http1AndHttp2`, but without TLS browsers and clients cannot negotiate HTTP/2, and HTTP/1.1 is used. Inside a network (for example for gRPC) you can enable only HTTP/2:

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

HTTP/3 works over QUIC (UDP), requires TLS and system support (`libmsquic` on Linux); it is enabled with `Http1AndHttp2AndHttp3`.

## Limits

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

## Behind a reverse proxy

A proxy (nginx, YARP, a load balancer) terminates TLS and calls Kestrel over HTTP. The original scheme and client address arrive in the `X-Forwarded-*` headers:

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

The headers were accepted because the request came from loopback, which is trusted by default.

## Best practices

- `UseForwardedHeaders` at the very start of the pipeline.
- List the addresses of your proxies explicitly.
- Raise limits for file uploads only on the endpoint that needs it.

## Common mistakes

- ❌ An endless redirect to HTTPS behind a proxy without forwarded headers.
- ❌ Clearing the lists of trusted proxies "to make it work".

## Related materials

- [18 · SignalR and gRPC](../18-realtime-and-grpc/overview.en.md)

## Sources

- [ASP.NET Core: Proxy servers and load balancers](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-11.0)
- [ASP.NET Core: HTTP/3 with Kestrel](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/http3?view=aspnetcore-11.0)

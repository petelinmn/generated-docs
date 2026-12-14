---
title: "Kestrel and protocols: expert"
lang: en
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

# Kestrel and protocols: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A connection goes through a chain of connection middleware (logging, TLS) and is then parsed according to the protocol. For every request or HTTP/2 stream an `HttpContext` is created from a set of features.

```mermaid
flowchart LR
    N[Socket or QUIC] --> T[TLS] --> P[HTTP/1.1, 2 or 3 parser] --> F[Features and HttpContext] --> M[Middleware]
```

## Reference

| Limit | Default |
|---|---|
| `MaxRequestBodySize` | 30,000,000 bytes |
| `MaxRequestHeadersTotalSize` | 32 KB |
| `MaxRequestLineSize` | 8 KB |
| `RequestHeadersTimeout` | 30 s |
| `KeepAliveTimeout` | 130 s |
| `MaxConcurrentConnections` | unlimited |
| `MinRequestBodyDataRate` | 240 bytes/s after 5 s |
| `Http2.MaxStreamsPerConnection` | 100 |

### What is new in .NET 11

- `ListenOptions.UseTlsClientHelloListener` instead of the obsolete `TlsClientHelloBytesCallback`; `ITlsHandshakeFeature.Exception` for failed handshakes.
- `RequestHeadersTimeout` also applies to fragmented HTTP/2 and HTTP/3 trailers.
- The HTTP protocol is enforced more strictly: some malformed requests are now rejected.

## Gotchas

### Whose headers are trusted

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

Both lists empty means not "nobody" but "everybody": any client can forge its address.

## Trade-offs and alternatives

- Kestrel directly is simpler; a proxy gives TLS, cache, balancing and several applications on one address.
- HTTP.sys is a Windows alternative with Windows authentication and port sharing.
- IIS can host an application inside its own process.

## Interview questions

**1. What is Kestrel?**

<details><summary>Answer</summary>

The cross-platform web server of ASP.NET Core.

</details>

**2. Is a proxy needed in front of it?**

<details><summary>Answer</summary>

Not necessarily; it is needed when its features are required.

</details>

**3. Why forwarded headers?**

<details><summary>Answer</summary>

To restore the scheme and client address behind a proxy.

</details>

**4. Why is it dangerous to trust them all?**

<details><summary>Answer</summary>

A client forges the address and scheme.

</details>

**5. What does HTTP/2 change?**

<details><summary>Answer</summary>

Multiplexing of streams in one connection and header compression.

</details>

**6. And HTTP/3?**

<details><summary>Answer</summary>

QUIC over UDP, no head-of-line blocking at the TCP level.

</details>

**7. The default body limit?**

<details><summary>Answer</summary>

30,000,000 bytes.

</details>

**8. Why a minimum body data rate?**

<details><summary>Answer</summary>

Protection from slow requests (slowloris).

</details>

**9. Why not listen on `localhost` in a container?**

<details><summary>Answer</summary>

Outside traffic will not arrive on loopback.

</details>

**10. What is h2c?**

<details><summary>Answer</summary>

HTTP/2 without TLS.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a port in a container | `ASPNETCORE_HTTP_PORTS` |
| body limit | `Limits.MaxRequestBodySize` |
| behind a proxy | `UseForwardedHeaders` |
| gRPC without TLS | `HttpProtocols.Http2` |

## Related materials

- [19 · Deployment](../19-deployment-and-observability/overview.en.md)

## Sources

- [ASP.NET Core: Kestrel options](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/options?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)

---
title: "Blazor: deployment — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: deployment — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

On publishing, the SDK builds a manifest of static files, and `MapStaticAssets` serves precompressed files by it, with fingerprints in names and caching headers. The `blazor.web.js` script gets into the application the same way, as a static asset from a platform package.

## Health checks

`AddHealthChecks` and `MapHealthChecks("/healthz")` give an address for a load balancer or Kubernetes. Distinguish:

- liveness: the process is alive, otherwise restart it;
- readiness: whether to send new clients; before stopping, an instance answers with a refusal (see [exercise 1](exercises.en.md)).

Stopping an instance breaks its circuits: plan a gradual replacement and keep important state outside memory.

## Static hosting of WebAssembly

The server must return `index.html` for any internal address, the right file types and the compressed copies: see [exercise 3](exercises.en.md).

## Reference table

| What | Why |
|---|---|
| `dotnet publish -c Release` | the ready folder |
| `RequiresAspNetWebAssets` | guarantee the Blazor script in the output |
| `ASPNETCORE_ENVIRONMENT` | environment, `Production` by default |
| `ASPNETCORE_HTTP_PORTS` | ports; 8080 in the image |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | trust the proxy headers |
| `UsePathBase`, `<BasePath />` | working under a sub-path |
| `PersistKeysToFileSystem`, `SetApplicationName` | shared keys |
| `MapHealthChecks` | health check |
| Azure SignalR Service | move connections out of the application |

## Gotchas

### Gotcha: the page opens but is "dead"

Several mistakes look like this: `blazor.web.js` did not load, the proxy does not pass WebSocket, the `base href` is wrong. The browser console shows which one.

### Gotcha: keys without encryption

When saving to a folder, Data Protection warns that the keys are stored unencrypted. Restrict access to the volume or add `ProtectKeysWith…`.

### Gotcha: a proxy timeout shorter than keep-alive

The proxy closes a "silent" connection and the client keeps reconnecting. `proxy_read_timeout` must be longer than the keep-alive interval.

### Gotcha: Git Bash changes arguments

`--PathBase=/shop` in Git Bash on Windows turns into a Windows path. Set `MSYS_NO_PATHCONV=1`.

## Trade-offs and alternatives

- **One big instance or several.** Several survive a failure but need affinity and shared keys.
- **Your own SignalR or Azure SignalR Service.** The service takes connections off the application but is an external dependency.
- **An image from the SDK without a Dockerfile** (`dotnet publish /t:PublishContainer`) is simpler but gives less control.

## Interview questions

**1. What does a proxy need for Interactive Server?**

<details><summary>Answer</summary>

Pass WebSocket, forward headers and keep session affinity.

</details>

**2. Why shared Data Protection keys?**

<details><summary>Answer</summary>

So that any instance can decrypt what another encrypted.

</details>

**3. How do you host standalone WebAssembly?**

<details><summary>Answer</summary>

As static files with internal addresses redirected to `index.html`.

</details>

**4. What does `UsePathBase` do?**

<details><summary>Answer</summary>

It splits off the path prefix so that routing works without it.

</details>

**5. Why is it dangerous to trust forwarded headers from everyone?**

<details><summary>Answer</summary>

A client can forge its address and scheme.

</details>

**6. How does liveness differ from readiness?**

<details><summary>Answer</summary>

The first decides whether to restart, the second whether to send traffic.

</details>

**7. What happens to circuits when the application is updated?**

<details><summary>Answer</summary>

They break together with the old instance.

</details>

**8. Why does the application in a container not listen on 80?**

<details><summary>Answer</summary>

ASP.NET Core images use 8080 and an unprivileged user by default.

</details>

**9. Why a multi-stage `Dockerfile`?**

<details><summary>Answer</summary>

The final image has no SDK and no sources.

</details>

**10. The page opened but the buttons do not work. Where do you start?**

<details><summary>Answer</summary>

With the browser console and network tab: the script and the WebSocket.

</details>

## Related materials

- Next: [20 · Application architecture](../20-architecture/expert.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Host and deploy Blazor WebAssembly](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly/?view=aspnetcore-11.0)
- [Health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-11.0)
- [Map static assets](https://learn.microsoft.com/aspnet/core/fundamentals/static-files?view=aspnetcore-11.0)

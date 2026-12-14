---
title: "Blazor: deployment"
lang: en
track: blazor
kind: module
doc: overview
slug: 19-deployment
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: deployment

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How you deploy an application depends on the mode. Standalone WebAssembly is static files. An application with Interactive Server needs an ASP.NET Core process, WebSocket, session affinity and shared data protection keys.

## Key ideas

- `dotnet publish` builds a ready folder; a Docker image is made multi-stage.
- The proxy must pass WebSocket and forward the original headers.
- Data Protection keys are stored outside the container.
- Several instances require sticky sessions.
- Under a sub-path the application needs `UsePathBase` and `<BasePath />`.

## Minimal example

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY publish/ .
USER $APP_UID
ENTRYPOINT ["dotnet", "Shop.dll"]
```

`publish/` is the result of `dotnet publish`, `Shop.dll` is your application.

## When to use it, and when not

- ✅ A container behind a proxy is the usual option for server modes.
- ✅ Static hosting or a CDN for standalone WebAssembly.
- ❌ Static hosting for an application with a server mode.
- ❌ Several instances without session affinity.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | publishing and the image |
| [2. Advanced](advanced.en.md) | proxy, keys, sub-path |
| [3. Expert](expert.en.md) | health checks, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | an application, `Dockerfile`, `compose.yaml`, [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 19 level 6` |

## Related materials

- Prerequisites: [17 · Interactive Server in depth](../17-interactive-server-in-depth/overview.en.md), [16 · WebAssembly in depth](../16-webassembly-in-depth/overview.en.md)
- Next: [20 · Application architecture](../20-architecture/overview.en.md)
- [Docker](../../../docker/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)

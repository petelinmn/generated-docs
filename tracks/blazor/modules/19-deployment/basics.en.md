---
title: "Blazor: deployment — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: deployment — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [render modes](../08-render-modes/basics.en.md), [Docker](../../../docker/overview.en.md).

## Why it matters

An application that works with `dotnet run` behaves differently on a server: another environment, a proxy in front, several copies.

## What you deploy

| Application | What you get | Where to put it |
|---|---|---|
| Blazor Web App (static SSR, Server, Auto) | an ASP.NET Core process | a container, a virtual machine, PaaS |
| Standalone WebAssembly | static files in `wwwroot` | any web server or CDN |

## Publishing

```bash
dotnet publish -c Release -o out
```

In the default environment the application runs as `Production`: detailed errors are off, static files are compressed in advance.

## The image

**Code:** [`Dockerfile`](code/Examples/Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# Restore is a separate layer: it is rebuilt only when project files change.
COPY Examples/Examples.csproj Examples/
COPY Solutions/Solutions.csproj Solutions/
RUN dotnet restore Examples/Examples.csproj
COPY Examples/ Examples/
COPY Solutions/ Solutions/
RUN dotnet publish Examples/Examples.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
# A new named volume takes the owner of this folder, so the non-root user can write keys.
RUN mkdir /keys && chown $APP_UID /keys
# The base image already listens on port 8080 and has a non-root user.
USER $APP_UID
ENTRYPOINT ["dotnet", "Examples.dll"]
```

Two features of this file were verified by running it:

- project files are copied as a separate layer so that `dotnet restore` is not repeated after every code change. But then at restore time the SDK sees no `.razor` files and does not add the `blazor.web.js` script: without the `RequiresAspNetWebAssets` property the published application in a container does not become interactive;
- the application does not run as root, while a new volume belongs to root, so the folder for keys is created in the image and given to the `$APP_UID` user.

The `aspnet:11.0` base image listens on port 8080.

## Beginner mistakes

- Running `dotnet run` in a container.
- Expecting port 80.
- Thinking all works because the page opened: press the buttons.

## Related materials

- [Advanced](advanced.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Host and deploy Blazor](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/?view=aspnetcore-11.0)
- [Run ASP.NET Core in Docker containers](https://learn.microsoft.com/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-11.0)

---
title: "Containerizing ASP.NET Core: basics"
lang: en
track: docker
kind: recipe
doc: basics
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Containerizing ASP.NET Core: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on Docker 29.6 with the images `mcr.microsoft.com/dotnet/sdk:10.0` (SDK 10.0.302) and `aspnet:10.0` (runtime 10.0.10).

## The application

A minimal ASP.NET Core application: a project and one endpoint.

`Web.csproj`:

```text
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

`Program.cs`:

```text
var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => new { message = "hello", user = Environment.UserName });

app.Run();
```

## A single-stage Dockerfile

The simplest variant builds and runs in the SDK image:

`Dockerfile.single`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "/app/Web.dll"]
```

It works, but the image contains the whole SDK, the sources and intermediate files.

## A multi-stage Dockerfile

`Dockerfile`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# copy the project file first: the restore layer is cached until it changes
COPY Web.csproj .
RUN dotnet restore
COPY Program.cs .
RUN dotnet publish -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# the official runtime images define a non-root user "app" (APP_UID)
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Web.dll"]
```

Building both variants and the image sizes:

```console
$ docker build -q -f Dockerfile.single -t learn/dn:single . > /dev/null && echo single
single
$ docker build -q -t learn/dn:multi . > /dev/null && echo multi
multi
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/dn:' | sort
learn/dn:multi  340MB
learn/dn:single  1.25GB
```

## Running

The container publishes port 8080 on a free host port; the endpoint answers and the process does not run as root:

```console
$ docker run -d --name learn-dn -p 18141:8080 learn/dn:multi > /dev/null
$ for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18141/
{"message":"hello","user":"app"}
$ docker exec learn-dn id 2>&1 | head -1 || true
uid=1654(app) gid=1654(app) groups=1654(app)
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)

## Sources

- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Microsoft: Tutorial — Containerize a .NET app](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)

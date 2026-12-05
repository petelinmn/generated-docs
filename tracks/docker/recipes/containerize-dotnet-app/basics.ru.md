---
title: "Контейнеризация ASP.NET Core: базовая теория"
lang: ru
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

# Контейнеризация ASP.NET Core: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на Docker 29.6 с образами `mcr.microsoft.com/dotnet/sdk:10.0` (SDK 10.0.302) и `aspnet:10.0` (runtime 10.0.10).

## Приложение

Минимальное приложение ASP.NET Core: проект и один эндпоинт.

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

## Одноэтапный Dockerfile

Самый простой вариант собирает и запускает в SDK-образе:

`Dockerfile.single`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "/app/Web.dll"]
```

Он работает, но образ содержит весь SDK, исходники и промежуточные файлы.

## Многоэтапный Dockerfile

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

Сборка обоих вариантов и размеры образов:

```console
$ docker build -q -f Dockerfile.single -t learn/dn:single . > /dev/null && echo single
single
$ docker build -q -t learn/dn:multi . > /dev/null && echo multi
multi
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/dn:' | sort
learn/dn:multi  340MB
learn/dn:single  1.25GB
```

## Запуск

Контейнер публикует порт 8080 на свободный порт хоста; эндпоинт отвечает, а процесс работает не от root:

```console
$ docker run -d --name learn-dn -p 18141:8080 learn/dn:multi > /dev/null
$ for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18141/
{"message":"hello","user":"app"}
$ docker exec learn-dn id 2>&1 | head -1 || true
uid=1654(app) gid=1654(app) groups=1654(app)
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)

## Источники

- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Microsoft: Tutorial — Containerize a .NET app](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)

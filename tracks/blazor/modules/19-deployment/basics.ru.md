---
title: "Blazor: развёртывание — базовая теория"
lang: ru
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

# Blazor: развёртывание — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [режимы рендеринга](../08-render-modes/basics.ru.md), [Docker](../../../docker/overview.ru.md).

## Зачем это нужно

Приложение, работающее командой `dotnet run`, на сервере ведёт себя иначе: другое окружение, прокси перед ним, несколько копий.

## Что разворачивать

| Приложение | Что получается | Где размещать |
|---|---|---|
| Blazor Web App (static SSR, Server, Auto) | процесс ASP.NET Core | контейнер, виртуальная машина, PaaS |
| Standalone WebAssembly | статические файлы в `wwwroot` | любой веб-сервер или CDN |

## Публикация

```bash
dotnet publish -c Release -o out
```

В окружении по умолчанию приложение работает как `Production`: подробные ошибки выключены, статические файлы сжаты заранее.

## Образ

**Код:** [`Dockerfile`](code/Examples/Dockerfile)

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

Две особенности этого файла проверены запуском:

- файлы проектов копируются отдельным слоем, чтобы `dotnet restore` не повторялся после каждой правки кода. Но тогда SDK на шаге restore не видит `.razor` и не добавляет скрипт `blazor.web.js`: без свойства `RequiresAspNetWebAssets` опубликованное приложение в контейнере не становится интерактивным;
- приложение работает не от root, а новый том принадлежит root, поэтому папку для ключей создают в образе и отдают пользователю `$APP_UID`.

Базовый образ `aspnet:11.0` слушает порт 8080.

## Ошибки новичка

- Запускать в контейнере `dotnet run`.
- Ожидать порт 80.
- Считать, что всё работает, потому что страница открылась: кнопки нужно нажать.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Host and deploy Blazor](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/?view=aspnetcore-11.0)
- [Run ASP.NET Core in Docker containers](https://learn.microsoft.com/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-11.0)

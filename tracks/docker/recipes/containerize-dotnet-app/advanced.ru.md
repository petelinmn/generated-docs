---
title: "Контейнеризация ASP.NET Core: продвинутая теория"
lang: ru
track: docker
kind: recipe
doc: advanced
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Контейнеризация ASP.NET Core: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: Docker 29.6, .NET 10.

## Кэш зависимостей

Файл проекта копируется отдельно, поэтому слой `dotnet restore` переиспользуется, пока меняются только исходники. Пересборка после правки `Program.cs`:

```console
$ docker build -f Dockerfile --progress=plain -t learn/dn:multi . 2>&1 | grep -E '^#[0-9]+ (\[build [3-6]/6\]|CACHED)' | sort -V -s
#8 CACHED
#9 CACHED
#9 [build 3/6] COPY Web.csproj .
#10 CACHED
#10 [build 4/6] RUN dotnet restore
#11 [build 5/6] COPY Program.cs .
#12 [build 6/6] RUN dotnet publish -c Release --no-restore -o /app
#13 CACHED
```

Шаги `#9` (копирование проекта) и `#10` (`dotnet restore`) взяты из кэша (`CACHED`), а `#11` (копирование `Program.cs`) и `#12` (`dotnet publish`) выполнены заново.

## Как это устроено

- Этап `build` содержит SDK; в итоговый образ попадает только каталог публикации `/app`.
- `--no-restore` не даёт публикации повторно обращаться к NuGet.
- `USER $APP_UID` берёт идентификатор пользователя `app`, заданный базовым образом.
- Порт задаёт `ASPNETCORE_HTTP_PORTS`: значение 8080 установлено в базовых образах .NET 8 и новее, поэтому в Dockerfile оно только документируется через `EXPOSE`.

## Частые ошибки

- **`COPY . .` до `dotnet restore`:** любое изменение исходников сбрасывает кэш пакетов.
- **Нет `.dockerignore`:** `bin/` и `obj/` хоста попадают в контекст и ломают сборку.
- **Запуск от root:** пользователь `app` предусмотрен образом, им нужно пользоваться.
- **Имя сборки:** `ENTRYPOINT` ссылается на `Web.dll`; при переименовании проекта образ не запустится.
- **Порт 80:** без прав root привилегированный порт недоступен, используйте 8080.

> ⚠️ Проверить: Native AOT, образы chiseled (`-noble-chiseled`), `dotnet publish /t:PublishContainer` (сборка образа без Dockerfile) и healthcheck — по документации Microsoft; здесь не запускались.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)

## Источники

- [Microsoft: .NET container images](https://learn.microsoft.com/en-us/dotnet/core/docker/container-images)
- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Docker: Best practices for writing Dockerfiles](https://docs.docker.com/build/building/best-practices/)

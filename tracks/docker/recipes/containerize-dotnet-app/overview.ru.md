---
title: "Контейнеризация ASP.NET Core"
lang: ru
track: docker
kind: recipe
doc: overview
slug: containerize-dotnet-app
part: 2
levels: [1, 2, 3, 4]
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2027-01-02
---

# Контейнеризация ASP.NET Core

🌐 **Русский** · [English](overview.en.md)

> Рецепт: контейнеризация приложения ASP.NET Core — многоэтапная сборка: SDK-образ собирает, лёгкий runtime-образ запускает от непривилегированного пользователя.

## Коротко

Образ SDK содержит компилятор и инструменты: он большой и нужен только для сборки. Для запуска достаточно образа `aspnet`. Поэтому Dockerfile делают многоэтапным (см. модуль о Dockerfile): первый этап восстанавливает пакеты и публикует приложение (`dotnet publish`), второй копирует результат в `aspnet`. Файл проекта копируют отдельно до исходников — слой `dotnet restore` кэшируется, пока не изменились зависимости. Официальные образы определяют пользователя `app` (`APP_UID`), и контейнер запускают не от root. С .NET 8 приложение слушает порт 8080 (`ASPNETCORE_HTTP_PORTS`).

## Ключевые идеи

- Два этапа: `sdk` для сборки, `aspnet` для запуска.
- `COPY Web.csproj` и `dotnet restore` до копирования исходников: кэш зависимостей.
- `dotnet publish -c Release -o /app` создаёт то, что нужно для запуска.
- `USER $APP_UID`: контейнер без root.
- Порт 8080 по умолчанию, меняется через `ASPNETCORE_HTTP_PORTS`.
- `.dockerignore` исключает `bin/` и `obj/` хоста.
- Образ запускается как `dotnet Web.dll`, имя библиотеки совпадает с именем проекта.

## Минимальный пример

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

```console
$ docker run -d --name learn-dn -p 18141:8080 learn/dn:multi > /dev/null
$ for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18141/
{"message":"hello","user":"app"}
$ docker exec learn-dn id 2>&1 | head -1 || true
uid=1654(app) gid=1654(app) groups=1654(app)
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Обычный сервис | многоэтапный Dockerfile, как здесь |
| Нужно очень маленький образ | Native AOT и минимальный базовый образ (не проверено здесь) |
| Только разработка | bind mount или `dotnet watch` |

- ❌ Не запускайте приложение из SDK-образа в продакшене.
- ❌ Не копируйте `bin/` и `obj/` с хоста.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | приложение, одно- и многоэтапный Dockerfile, запуск |
| [2. Продвинутая теория](advanced.ru.md) | кэш зависимостей, устройство, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker containerize-dotnet-app level 5` |
| 6. Тесты | пока не создан — `/learn docker containerize-dotnet-app level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)
- [Контейнеризация Python-приложения](../containerize-python-app/overview.ru.md)
- [Минимальный образ](../minimal-image/overview.ru.md)

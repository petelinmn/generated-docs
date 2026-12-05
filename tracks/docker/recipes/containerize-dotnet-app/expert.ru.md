---
title: "Контейнеризация ASP.NET Core: экспертная теория"
lang: ru
track: docker
kind: recipe
doc: expert
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Контейнеризация ASP.NET Core: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: Docker 29.6, .NET 10.

## Справочник

| Элемент | Назначение | Проверено |
|---|---|---|
| `sdk:10.0` | сборка и публикация | да |
| `aspnet:10.0` | запуск приложения ASP.NET Core | да |
| `dotnet restore`, `--no-restore` | кэш пакетов отдельным слоем | да |
| `dotnet publish -c Release -o /app` | каталог для запуска | да |
| `USER $APP_UID` | запуск не от root | да |
| `ASPNETCORE_HTTP_PORTS` | порт приложения (8080) | не менялся |
| `runtime:10.0` | образ для консольных приложений без ASP.NET | образ есть, не использовался |
| варианты `-alpine`, `-noble-chiseled` | меньшие образы | не запускались |
| Native AOT (`PublishAot`) | самодостаточный бинарный файл | не запускалось |
| `dotnet publish /t:PublishContainer` | образ без Dockerfile | не запускалось |

> ⚠️ Проверить: все строки со статусом «не запускались» и «не менялся» — по документации Microsoft; запускались только образы `sdk:10.0` и `aspnet:10.0`.

## Внутреннее устройство

Образ `aspnet` содержит только общие среды выполнения (`Microsoft.NETCore.App` и `Microsoft.AspNetCore.App`), без компилятора. Приложение после `publish` — это `Web.dll` и сопутствующие файлы; `dotnet Web.dll` запускает его на среде выполнения образа. Слои Docker кэшируются по содержимому файлов, поэтому порядок `COPY` определяет, что пересобирается.

## Подвохи

- **Версия SDK и runtime должны совпадать по мажорной версии** (`net10.0` требует 10.x).
- **`USER $APP_UID` в образе без пользователя `app`** не сработает — образ нужен официальный.
- **`ASPNETCORE_URLS` и `ASPNETCORE_HTTP_PORTS` взаимно переопределяются:** задайте один способ.
- **Утечка секретов в слои:** передавайте их при запуске, а не в `ENV` образа.
- **Размер образа:** итог зависит от базового образа, а не от размера кода.

## Компромиссы и альтернативы

- **Dockerfile или `PublishContainer`:** контроль над слоями против простоты без Dockerfile.
- **Обычный runtime-образ или chiseled/Native AOT:** совместимость и отладка против размера и поверхности атаки.
- **Alpine:** меньше, но musl вместо glibc.

> ⚠️ Проверить: сравнение размеров и совместимость chiseled, AOT и Alpine — по документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Зачем многоэтапная сборка для .NET?</summary>

SDK нужен только для сборки; в итоговый образ попадает лишь публикация на лёгком `aspnet`.

→ [основы](basics.ru.md#многоэтапный-dockerfile)

</details>

<details><summary>2. Какой образ нужен для запуска ASP.NET Core?</summary>

`mcr.microsoft.com/dotnet/aspnet`.

→ [основы](basics.ru.md#многоэтапный-dockerfile)

</details>

<details><summary>3. Почему сначала копируют только `.csproj`?</summary>

Слой `dotnet restore` кэшируется, пока не меняются зависимости.

→ [продвинутый уровень](advanced.ru.md#кэш-зависимостей)

</details>

<details><summary>4. Как запустить контейнер не от root?</summary>

`USER $APP_UID`: официальные образы определяют пользователя `app`.

→ [основы](basics.ru.md#запуск)

</details>

<details><summary>5. Какой порт слушает приложение в контейнере по умолчанию?</summary>

8080 (`ASPNETCORE_HTTP_PORTS`), начиная с .NET 8.

→ [продвинутый уровень](advanced.ru.md#как-это-устроено)

</details>

<details><summary>6. Зачем `.dockerignore` с `bin/` и `obj/`?</summary>

Файлы сборки хоста не должны попадать в контекст и мешать сборке.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>7. Зачем `--no-restore` в `publish`?</summary>

Не обращаться к NuGet повторно: пакеты уже восстановлены кэшируемым слоем.

→ [продвинутый уровень](advanced.ru.md#как-это-устроено)

</details>

<details><summary>8. Что внутри образа `aspnet`?</summary>

Общие среды выполнения без компилятора.

→ [экспертный уровень](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Что будет при несовпадении версий SDK и runtime?</summary>

Приложение для `net10.0` не запустится на другом мажорном runtime.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем `PublishContainer` отличается от Dockerfile?</summary>

Образ создаётся командой `dotnet publish` без Dockerfile; меньше контроля над слоями (не запускалось).

→ [экспертный уровень](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)
- [Минимальный образ](../minimal-image/overview.ru.md)

## Источники

- [Microsoft: .NET container images](https://learn.microsoft.com/en-us/dotnet/core/docker/container-images)
- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)

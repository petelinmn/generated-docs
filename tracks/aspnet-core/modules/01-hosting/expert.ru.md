---
title: "Хостинг и запуск приложения: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Хостинг и запуск приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`WebApplication` одновременно хост (`IHost`), построитель конвейера (`IApplicationBuilder`) и построитель маршрутов (`IEndpointRouteBuilder`). При запуске он сам обрамляет твои middleware своими: в начало ставит страницу исключений в `Development` и маршрутизацию, в конец — выполнение конечных точек.

```mermaid
flowchart LR
    B[CreateBuilder] --> S[Services and configuration] --> Bd[Build] --> P[Pipeline and endpoints] --> R[Start hosted services] --> K[Kestrel listens]
```

## Справочник

### Три построителя

| Метод | Что внутри | Когда |
|---|---|---|
| `CreateBuilder` | всё по умолчанию | обычные приложения |
| `CreateSlimBuilder` | минимум, без части провайдеров и HTTPS по умолчанию | Native AOT, малые сервисы |
| `CreateEmptyBuilder` | почти ничего, даже без сервера | полный контроль |

### Переменные окружения хоста

| Переменная | Значение |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | имя окружения |
| `ASPNETCORE_URLS` | адреса целиком |
| `ASPNETCORE_HTTP_PORTS`, `ASPNETCORE_HTTPS_PORTS` | только порты |
| `DOTNET_ENVIRONMENT` | то же для любого хоста .NET |

`ASPNETCORE_URLS` и `--urls` имеют приоритет над `*_PORTS`.

## Подвохи

### Окружение нельзя поменять после создания

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
try { builder.WebHost.UseEnvironment("Staging"); }
catch (NotSupportedException e) { Console.WriteLine(e.GetType().Name); }

var staged = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Staging" });
Console.WriteLine(staged.Environment.EnvironmentName);
```

```text
NotSupportedException
Staging
```

Имя окружения влияет на то, какие файлы конфигурации уже прочитаны, поэтому задаётся только в `WebApplicationOptions` или снаружи.

### Ключи конфигурации не различают регистр

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(["--Feature:Enabled", "true"]);
Console.WriteLine(builder.Configuration["feature:enabled"]);
Console.WriteLine(builder.Configuration["missing"] is null);
```

```text
true
True
```

Отсутствующий ключ даёт `null`, а не ошибку: опечатка в имени проходит молча.

### Падение фонового сервиса

По умолчанию необработанное исключение в `BackgroundService` останавливает всё приложение, а начиная с .NET 11 `RunAsync` и `StopAsync` хоста ещё и выбрасывают это исключение.

## Компромиссы и альтернативы

- Однофайловое приложение удобно для опытов и мелких утилит; для службы нужен проект с тестами.
- `CreateSlimBuilder` уменьшает размер, но некоторые возможности придётся подключать руками.
- Настройка через переменные окружения хороша для контейнеров, файлы — для длинных структур.

## Вопросы с собеседований

**1. Что делает `CreateBuilder`?**

<details><summary>Ответ</summary>

Настраивает конфигурацию, логирование, контейнер зависимостей и Kestrel значениями по умолчанию.

</details>

**2. Какое окружение по умолчанию?**

<details><summary>Ответ</summary>

`Production`.

</details>

**3. Что имеет приоритет: `appsettings.json` или переменная окружения?**

<details><summary>Ответ</summary>

Переменная окружения: она добавлена позже.

</details>

**4. Как задать вложенный ключ переменной окружения?**

<details><summary>Ответ</summary>

Двойным подчёркиванием: `Db__Host`.

</details>

**5. Чем `CreateSlimBuilder` отличается?**

<details><summary>Ответ</summary>

Подключает минимум возможностей ради размера и совместимости с AOT.

</details>

**6. Что происходит по `SIGTERM`?**

<details><summary>Ответ</summary>

Приложение перестаёт принимать соединения, дожидается текущих запросов и останавливает сервисы в пределах тайм-аута.

</details>

**7. Где регистрировать сервисы?**

<details><summary>Ответ</summary>

В `builder.Services` до вызова `Build`.

</details>

**8. Зачем нужен `launchSettings.json`?**

<details><summary>Ответ</summary>

Профили запуска при разработке; в развёрнутом приложении он не участвует.

</details>

**9. Что такое `IHostApplicationLifetime`?**

<details><summary>Ответ</summary>

Сигналы о запуске и остановке и способ запросить остановку.

</details>

**10. Как узнать фактический порт при `:0`?**

<details><summary>Ответ</summary>

После запуска прочитать `app.Urls`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| окружение | `ASPNETCORE_ENVIRONMENT` |
| адреса | `ASPNETCORE_HTTP_PORTS` или `--urls` |
| вложенный ключ | `Section__Key` |
| реакция на остановку | `ApplicationStopping` |

## Связанные материалы

- [16 · Kestrel и протоколы](../16-kestrel-and-protocols/overview.ru.md)
- [19 · Развёртывание и наблюдаемость](../19-deployment-and-observability/overview.ru.md)

## Источники

- [ASP.NET Core: WebApplication and WebApplicationBuilder](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/webapplication?view=aspnetcore-11.0)
- [ASP.NET Core: Web host and hosting settings](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/web-host?view=aspnetcore-11.0)

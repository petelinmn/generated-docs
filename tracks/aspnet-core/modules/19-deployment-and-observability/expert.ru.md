---
title: "Развёртывание и наблюдаемость: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Развёртывание и наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Хостинг на каждый запрос создаёт `Activity` (если кто-то слушает), пишет метрики через `Meter` и открывает scope логов с идентификаторами. Экспортёры OpenTelemetry — это слушатели тех же примитивов .NET.

```mermaid
flowchart LR
    R[Request] --> A[Activity] & M[Meter] & L[ILogger]
    A --> O[OpenTelemetry SDK]
    M --> O
    L --> O
    O --> C[Collector or backend]
```

## Справочник

| Что | Значение |
|---|---|
| порт контейнера по умолчанию | 8080 |
| окружение опубликованного приложения | `Production` |
| статус health check | `Healthy` 200, `Degraded` 200, `Unhealthy` 503 |
| переменная адреса OTLP | `OTEL_EXPORTER_OTLP_ENDPOINT` |

Способы размещения: контейнер в оркестраторе, служба systemd за nginx, IIS, управляемые платформы (Azure App Service, Container Apps).

## Подвохи

### Degraded всё ещё отвечает 200

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHealthChecks().AddCheck("cache", () => HealthCheckResult.Degraded("slow"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHealthChecks("/healthz");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/healthz");
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();
```

```text
200 Degraded
```

Оркестратор смотрит на код и считает приложение здоровым. Если деградация должна снимать трафик, задай `ResultStatusCodes`.

## Компромиссы и альтернативы

- Framework-dependent образ меньше и получает исправления runtime с базовым образом; self-contained не зависит от установленного runtime.
- Dockerfile гибче, `PublishContainer` проще.
- Полная трассировка дорога: используют выборку (sampling).

## Вопросы с собеседований

**1. Framework-dependent и self-contained?**

<details><summary>Ответ</summary>

Runtime установлен отдельно или входит в публикацию.

</details>

**2. Liveness и readiness?**

<details><summary>Ответ</summary>

Нужен ли перезапуск и можно ли направлять трафик.

</details>

**3. Три столпа наблюдаемости?**

<details><summary>Ответ</summary>

Логи, метрики, трассировки.

</details>

**4. Что такое высокая кардинальность?**

<details><summary>Ответ</summary>

Слишком много разных значений меток.

</details>

**5. Что такое span?**

<details><summary>Ответ</summary>

Отрезок работы внутри трассировки с началом, концом и атрибутами.

</details>

**6. Как трассировка проходит между сервисами?**

<details><summary>Ответ</summary>

Заголовком `traceparent` (W3C Trace Context).

</details>

**7. Почему не интерполировать строки в логах?**

<details><summary>Ответ</summary>

Теряются структурные поля и тратится работа при выключенном уровне.

</details>

**8. Какой порт в образе .NET по умолчанию?**

<details><summary>Ответ</summary>

8080\.

</details>

**9. Что делать при остановке контейнера?**

<details><summary>Ответ</summary>

Приложение получает SIGTERM и завершает запросы в пределах таймаута остановки.

</details>

**10. Как проверить образ без Docker?**

<details><summary>Ответ</summary>

Опубликовать в архив свойством `ContainerArchiveOutputPath`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| сборка для сервера | `dotnet publish -c Release` |
| образ | `-t:PublishContainer` |
| проверки | `AddHealthChecks` |
| телеметрия | OpenTelemetry + OTLP |

## Связанные материалы

- [Пробы в Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [ASP.NET Core: Host and deploy](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)

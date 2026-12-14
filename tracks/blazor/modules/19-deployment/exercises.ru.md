---
title: "Упражнения: развёртывание Blazor"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Упражнения: развёртывание Blazor

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Readiness с режимом остановки

**Задача:** проверка состояния, которую можно переключить в «не принимать новых клиентов».

**Ожидаемый результат:** после `StartDraining` проверка возвращает `Unhealthy`.

<details><summary>Подсказка</summary>

Реализуйте `IHealthCheck` и зарегистрируйте один экземпляр как singleton.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Solutions;

public sealed class S01_ReadinessCheck : IHealthCheck
{
    private volatile bool draining;

    public void StartDraining() => draining = true;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(draining
            ? HealthCheckResult.Unhealthy("draining")
            : HealthCheckResult.Healthy());
}
```

Файл: [`S01_ReadinessCheck.cs`](code/Solutions/S01_ReadinessCheck.cs).

</details>

## 2. 🟢 Нормализация подпути

**Задача:** из настройки `shop`, `/shop/` или пустой строки получите значение для `UsePathBase`.

**Ожидаемый результат:** `/shop`, `/shop` и пустая строка.

<details><summary>Подсказка</summary>

`Trim('/')`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public static class S02_PathBase
{
    public static string Normalize(string? value)
    {
        var trimmed = value?.Trim().Trim('/');
        return string.IsNullOrEmpty(trimmed) ? "" : "/" + trimmed;
    }
}
```

Файл: [`S02_PathBase.cs`](code/Solutions/S02_PathBase.cs).

</details>

## 3. 🟡 nginx для WebAssembly

**Задача:** конфигурация статического хостинга standalone-приложения.

**Ожидаемый результат:** прямой переход на `/orders/5` открывает приложение.

<details><summary>Подсказка</summary>

`try_files` с запасным `/index.html`.

</details>

<details><summary>Решение</summary>

```nginx
server {
    listen 80;
    root /usr/share/nginx/html;

    # Serve the .gz files made by publishing.
    gzip_static on;

    location / {
        # Deep links must return the application, not 404.
        try_files $uri $uri/ /index.html =404;
    }
}
```

Файл: [`S03_spa.nginx.conf`](code/Solutions/S03_spa.nginx.conf).

</details>

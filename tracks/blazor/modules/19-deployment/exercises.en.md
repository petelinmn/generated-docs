---
title: "Exercises: deploying Blazor"
lang: en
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

# Exercises: deploying Blazor

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 Readiness with a draining mode

**Task:** a health check that can be switched to "accept no new clients".

**Expected result:** after `StartDraining` the check returns `Unhealthy`.

<details><summary>Hint</summary>

Implement `IHealthCheck` and register one instance as a singleton.

</details>

<details><summary>Solution</summary>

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

File: [`S01_ReadinessCheck.cs`](code/Solutions/S01_ReadinessCheck.cs).

</details>

## 2. 🟢 Normalizing a sub-path

**Task:** from the setting `shop`, `/shop/` or an empty string get the value for `UsePathBase`.

**Expected result:** `/shop`, `/shop` and an empty string.

<details><summary>Hint</summary>

`Trim('/')`.

</details>

<details><summary>Solution</summary>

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

File: [`S02_PathBase.cs`](code/Solutions/S02_PathBase.cs).

</details>

## 3. 🟡 nginx for WebAssembly

**Task:** a static hosting configuration for a standalone application.

**Expected result:** going directly to `/orders/5` opens the application.

<details><summary>Hint</summary>

`try_files` with `/index.html` as the fallback.

</details>

<details><summary>Solution</summary>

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

File: [`S03_spa.nginx.conf`](code/Solutions/S03_spa.nginx.conf).

</details>

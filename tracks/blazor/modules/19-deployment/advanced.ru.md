---
title: "Blazor: развёртывание — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: развёртывание — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Приложение за прокси

```csharp
using Examples.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHealthChecks();

// Keys that protect cookies and antiforgery tokens must survive a restart and be shared by replicas.
if (builder.Configuration["KeysDirectory"] is { Length: > 0 } keys)
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keys))
        .SetApplicationName("learn-blazor");
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor
        | ForwardedHeaders.XForwardedProto
        | ForwardedHeaders.XForwardedHost;
});

var app = builder.Build();

app.UseForwardedHeaders();

// The application can live under a sub-path, for example https://host/shop/.
if (app.Configuration["PathBase"] is { Length: > 0 } pathBase)
{
    app.UsePathBase(pathBase);
}
// UsePathBase has to run before routing sees the request.
app.UseRouting();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapHealthChecks("/healthz");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
```

- `UseForwardedHeaders` восстанавливает схему, адрес и хост клиента. По умолчанию доверяется только локальный прокси; в примере для контейнеров доверие включается переменной `ASPNETCORE_FORWARDEDHEADERS_ENABLED`, и это допустимо, только когда до приложения нельзя достучаться в обход прокси.
- Ключи Data Protection шифруют antiforgery-токены, cookie и состояние prerendering. Если у копий разные ключи или они теряются при перезапуске, запросы и circuit-ы начинают отвергаться.

## nginx и WebSocket

**Код:** [`nginx.conf`](code/Examples/nginx.conf)

```nginx
map $http_upgrade $connection_upgrade {
    default Upgrade;
    ''      close;
}

upstream blazor {
    # The same client always reaches the same instance.
    ip_hash;
    server app1:8080;
    server app2:8080;
}

server {
    listen 80;

    location / {
        proxy_pass         http://blazor;
        proxy_http_version 1.1;
        # Without these two headers WebSocket does not work.
        proxy_set_header   Upgrade $http_upgrade;
        proxy_set_header   Connection $connection_upgrade;
        # $http_host keeps the port; $host would drop it and break absolute URLs.
        proxy_set_header   Host $http_host;
        proxy_set_header   X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
        proxy_read_timeout 100s;
    }
}
```

Если передать `Host $host`, порт потеряется: приложение в примере получало `Base URI: http://127.0.0.1/` вместо `http://127.0.0.1:8085/`, и скрипт не загружался.

## Два экземпляра

**Код:** [`compose.yaml`](code/Examples/compose.yaml)

```yaml
services:
  app1: &app
    build:
      context: ..
      dockerfile: Examples/Dockerfile
    image: learn/blazor-19
    environment:
      KeysDirectory: /keys
      # Requests come from the proxy container, so its forwarded headers must be trusted.
      ASPNETCORE_FORWARDEDHEADERS_ENABLED: "true"
    volumes:
      - keys:/keys
  app2: *app
  proxy:
    image: nginx:1.29-alpine
    ports:
      - "8085:80"
    volumes:
      - ./nginx.conf:/etc/nginx/conf.d/default.conf:ro
    depends_on:
      - app1
      - app2
volumes:
  keys:
```

Из папки `code/Examples`: `docker compose up --build`, затем `http://localhost:8085`. Страница показывает имя экземпляра, и `ip_hash` держит клиента на нём.

## Подпуть

Чтобы приложение жило по адресу `/shop/`, ему передают `PathBase=/shop`. `UsePathBase` отрезает префикс, а компонент `<BasePath />` ставит `<base href="/shop/">`, от которого считаются относительные ссылки и адрес circuit-а:

**Код:** [`Components/App.razor`](code/Examples/Components/App.razor)

```razor
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <BasePath />
    <style>#blazor-error-ui { display: none; }</style>
    <ImportMap />
    <HeadOutlet />
</head>
<body>
    <Routes />
    <div id="blazor-error-ui">An unhandled error has occurred. <a href=".">Reload</a></div>
    <script src="@Assets["_framework/blazor.web.js"]"></script>
</body>
</html>
```

Ссылки внутри приложения пишите без начального `/`.

## Лучшие практики

- Проверяйте образ в настоящем браузере: открыть, нажать, перезагрузить.
- Секреты передавайте окружением или хранилищем, а не образом.
- Закрепляйте версии базовых образов.

## Частые ошибки

- Прокси без заголовков `Upgrade` и `Connection`.
- Ключи внутри контейнера.
- Ссылки с начальным `/` под подпутём.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Безопасность](../18-security/overview.ru.md)

## Источники

- [Host and deploy server-side](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server?view=aspnetcore-11.0)
- [Configure ASP.NET Core to work with proxy servers](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-11.0)
- [Data Protection configuration](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-11.0)

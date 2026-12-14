---
title: "Blazor: deployment — advanced"
lang: en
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

# Blazor: deployment — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## An application behind a proxy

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

- `UseForwardedHeaders` restores the client's scheme, address and host. By default only a local proxy is trusted; the example for containers turns trust on with the `ASPNETCORE_FORWARDEDHEADERS_ENABLED` variable, which is acceptable only when the application cannot be reached bypassing the proxy.
- Data Protection keys encrypt antiforgery tokens, cookies and prerendering state. If copies have different keys or lose them on restart, requests and circuits start being rejected.

## nginx and WebSocket

**Code:** [`nginx.conf`](code/Examples/nginx.conf)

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

If you pass `Host $host`, the port is lost: the application in the example got `Base URI: http://127.0.0.1/` instead of `http://127.0.0.1:8085/`, and the script did not load.

## Two instances

**Code:** [`compose.yaml`](code/Examples/compose.yaml)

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

From the `code/Examples` folder: `docker compose up --build`, then `http://localhost:8085`. The page shows the instance name, and `ip_hash` keeps the client on it.

## A sub-path

For the application to live at `/shop/`, pass it `PathBase=/shop`. `UsePathBase` cuts off the prefix, and the `<BasePath />` component sets `<base href="/shop/">`, from which relative links and the circuit address are counted:

**Code:** [`Components/App.razor`](code/Examples/Components/App.razor)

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

Write links inside the application without a leading `/`.

## Best practices

- Check the image in a real browser: open, click, reload.
- Pass secrets through the environment or a store, not in the image.
- Pin base image versions.

## Common mistakes

- A proxy without the `Upgrade` and `Connection` headers.
- Keys inside the container.
- Links with a leading `/` under a sub-path.

## Related materials

- [Expert](expert.en.md)
- [Security](../18-security/overview.en.md)

## Sources

- [Host and deploy server-side](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server?view=aspnetcore-11.0)
- [Configure ASP.NET Core to work with proxy servers](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-11.0)
- [Data Protection configuration](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-11.0)

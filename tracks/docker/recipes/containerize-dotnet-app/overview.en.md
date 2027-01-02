---
title: "Containerizing ASP.NET Core"
lang: en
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

# Containerizing ASP.NET Core

🌐 [Русский](overview.ru.md) · **English**

> Recipe: containerizing an ASP.NET Core application — a multi-stage build: the SDK image builds, a light runtime image runs as an unprivileged user.

## In short

The SDK image contains the compiler and tools: it is large and needed only for building. To run, the `aspnet` image is enough. So the Dockerfile is made multi-stage (see the Dockerfile module): the first stage restores packages and publishes the application (`dotnet publish`), the second copies the result into `aspnet`. The project file is copied separately before the sources — the `dotnet restore` layer is cached until dependencies change. The official images define a user `app` (`APP_UID`), and the container is run not as root. Since .NET 8 the application listens on port 8080 (`ASPNETCORE_HTTP_PORTS`).

## Key ideas

- Two stages: `sdk` to build, `aspnet` to run.
- `COPY Web.csproj` and `dotnet restore` before copying sources: a dependency cache.
- `dotnet publish -c Release -o /app` produces what is needed to run.
- `USER $APP_UID`: a container without root.
- Port 8080 by default, changed via `ASPNETCORE_HTTP_PORTS`.
- `.dockerignore` excludes the host's `bin/` and `obj/`.
- The image runs as `dotnet Web.dll`, the library name matches the project name.

## Minimal example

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

## When to use and when not

| Situation | Approach |
|---|---|
| An ordinary service | a multi-stage Dockerfile, as here |
| A very small image is needed | Native AOT and a minimal base image (not checked here) |
| Development only | a bind mount or `dotnet watch` |

- ❌ Do not run the application from the SDK image in production.
- ❌ Do not copy the host's `bin/` and `obj/`.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the application, single- and multi-stage Dockerfile, running |
| [2. Advanced theory](advanced.en.md) | the dependency cache, how it works, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker containerize-dotnet-app level 5` |
| 6. Tests | not created yet — `/learn docker containerize-dotnet-app level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [Containerizing a Python application](../containerize-python-app/overview.en.md)
- [A minimal image](../minimal-image/overview.en.md)

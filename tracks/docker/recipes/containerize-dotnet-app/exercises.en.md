---
title: "Exercises: containerizing ASP.NET Core"
lang: en
track: docker
kind: recipe
doc: exercises
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Exercises: containerizing ASP.NET Core

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers. The solutions were run.

## 1. 🟢 A multi-stage build

**Task:** build the image and run the container.

**Expected result:** the endpoint answers on `localhost:18142`.

<details><summary>Hint</summary>

`sdk` to build, `aspnet` to run.

</details>

<details><summary>Solution</summary>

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

`.dockerignore`:

```text
bin/
obj/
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

`Dockerfile.single`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "/app/Web.dll"]
```

```console
$ docker build -q -t learn/dn:multi . > /dev/null && echo built
built
$ docker run -d --name learn-dn2 -p 18142:8080 learn/dn:multi > /dev/null
$ for i in $(seq 1 40); do curl -sf localhost:18142/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18142/
{"message":"hello","user":"app"}
$ docker rm -f learn-dn2 > /dev/null; echo cleaned
cleaned
```

</details>

## 2. 🟡 Sizes

**Task:** compare the sizes of the single-stage and multi-stage images.

**Expected result:** the multi-stage image is smaller.

<details><summary>Hint</summary>

`docker image ls`.

</details>

<details><summary>Solution</summary>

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

`.dockerignore`:

```text
bin/
obj/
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

`Dockerfile.single`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "/app/Web.dll"]
```

```console
$ docker build -q -f Dockerfile.single -t learn/dn:single . > /dev/null && echo single
single
$ docker build -q -t learn/dn:multi . > /dev/null && echo multi
multi
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/dn:' | sort
learn/dn:multi  340MB
learn/dn:single  1.25GB
```

</details>

## 3. 🔴 The user

**Task:** check that the process does not run as root.

**Expected result:** `id` shows the user `app`.

<details><summary>Hint</summary>

`USER $APP_UID` and `docker exec`.

</details>

<details><summary>Solution</summary>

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

`.dockerignore`:

```text
bin/
obj/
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

`Dockerfile.single`:

```text
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "/app/Web.dll"]
```

```console
$ docker build -q -t learn/dn:multi . > /dev/null && echo built
built
$ docker run -d --name learn-dn2 -p 18142:8080 learn/dn:multi > /dev/null; sleep 3
$ docker exec learn-dn2 id 2>&1 | head -1 || true
uid=1654(app) gid=1654(app) groups=1654(app)
$ docker rm -f learn-dn2 > /dev/null; echo cleaned
cleaned
```

</details>

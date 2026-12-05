---
title: "Containerizing ASP.NET Core: advanced"
lang: en
track: docker
kind: recipe
doc: advanced
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2026-12-05
---

# Containerizing ASP.NET Core: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: Docker 29.6, .NET 10.

## The dependency cache

The project file is copied separately, so the `dotnet restore` layer is reused while only the sources change. A rebuild after editing `Program.cs`:

```console
$ docker build -f Dockerfile --progress=plain -t learn/dn:multi . 2>&1 | grep -E '^#[0-9]+ (\[build [3-6]/6\]|CACHED)' | sort -V -s
#8 CACHED
#9 CACHED
#9 [build 3/6] COPY Web.csproj .
#10 CACHED
#10 [build 4/6] RUN dotnet restore
#11 [build 5/6] COPY Program.cs .
#12 [build 6/6] RUN dotnet publish -c Release --no-restore -o /app
#13 CACHED
```

Steps `#9` (copying the project) and `#10` (`dotnet restore`) come from the cache (`CACHED`), while `#11` (copying `Program.cs`) and `#12` (`dotnet publish`) were executed again.

## How it works

- The `build` stage contains the SDK; only the `/app` publish directory gets into the final image.
- `--no-restore` stops the publish from going to NuGet again.
- `USER $APP_UID` takes the identifier of the user `app` defined by the base image.
- The port is set by `ASPNETCORE_HTTP_PORTS`: the value 8080 is set in the base images of .NET 8 and newer, so in the Dockerfile it is only documented via `EXPOSE`.

## Common mistakes

- **`COPY . .` before `dotnet restore`:** any change to the sources resets the package cache.
- **No `.dockerignore`:** the host's `bin/` and `obj/` land in the context and break the build.
- **Running as root:** the image provides the user `app`, use it.
- **The assembly name:** `ENTRYPOINT` refers to `Web.dll`; if the project is renamed the image will not start.
- **Port 80:** without root rights a privileged port is unavailable, use 8080.

> ⚠️ Check: Native AOT, chiseled images (`-noble-chiseled`), `dotnet publish /t:PublishContainer` (building an image without a Dockerfile) and a healthcheck — see the Microsoft documentation; not run here.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)

## Sources

- [Microsoft: .NET container images](https://learn.microsoft.com/en-us/dotnet/core/docker/container-images)
- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Docker: Best practices for writing Dockerfiles](https://docs.docker.com/build/building/best-practices/)

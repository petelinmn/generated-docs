---
title: "Containerizing ASP.NET Core: expert"
lang: en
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

# Containerizing ASP.NET Core: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: Docker 29.6, .NET 10.

## Reference

| Element | Purpose | Verified |
|---|---|---|
| `sdk:10.0` | build and publish | yes |
| `aspnet:10.0` | running an ASP.NET Core application | yes |
| `dotnet restore`, `--no-restore` | a package cache in a separate layer | yes |
| `dotnet publish -c Release -o /app` | a directory to run | yes |
| `USER $APP_UID` | running not as root | yes |
| `ASPNETCORE_HTTP_PORTS` | the application port (8080) | not changed |
| `runtime:10.0` | an image for console applications without ASP.NET | the image exists, not used |
| `-alpine`, `-noble-chiseled` variants | smaller images | not run |
| Native AOT (`PublishAot`) | a self-contained binary | not run |
| `dotnet publish /t:PublishContainer` | an image without a Dockerfile | not run |

> ⚠️ Check: all rows with the status "not run" and "not changed" — see the Microsoft documentation; only the `sdk:10.0` and `aspnet:10.0` images were run.

## Internals

The `aspnet` image contains only the shared runtimes (`Microsoft.NETCore.App` and `Microsoft.AspNetCore.App`), without a compiler. After `publish` the application is `Web.dll` and accompanying files; `dotnet Web.dll` runs it on the runtime of the image. Docker layers are cached by file content, so the order of `COPY` determines what is rebuilt.

## Gotchas

- **The SDK and runtime versions must match in the major version** (`net10.0` requires 10.x).
- **`USER $APP_UID` in an image without the user `app`** will not work — an official image is needed.
- **`ASPNETCORE_URLS` and `ASPNETCORE_HTTP_PORTS` override each other:** set one way.
- **Secrets leaking into layers:** pass them at run time, not in the image's `ENV`.
- **Image size:** the result depends on the base image, not on the size of the code.

## Trade-offs and alternatives

- **A Dockerfile or `PublishContainer`:** control over layers against simplicity without a Dockerfile.
- **An ordinary runtime image or chiseled/Native AOT:** compatibility and debugging against size and attack surface.
- **Alpine:** smaller, but musl instead of glibc.

> ⚠️ Check: the size comparison and compatibility of chiseled, AOT and Alpine — see the documentation; not run.

## Interview questions

<details><summary>1. Why a multi-stage build for .NET?</summary>

The SDK is needed only to build; only the publish output lands in the final image on the light `aspnet`.

→ [basics](basics.en.md#a-multi-stage-dockerfile)

</details>

<details><summary>2. Which image is needed to run ASP.NET Core?</summary>

`mcr.microsoft.com/dotnet/aspnet`.

→ [basics](basics.en.md#a-multi-stage-dockerfile)

</details>

<details><summary>3. Why copy only the `.csproj` first?</summary>

The `dotnet restore` layer is cached until dependencies change.

→ [advanced level](advanced.en.md#the-dependency-cache)

</details>

<details><summary>4. How to run the container not as root?</summary>

`USER $APP_UID`: the official images define the user `app`.

→ [basics](basics.en.md#running)

</details>

<details><summary>5. Which port does the application listen on in the container by default?</summary>

8080 (`ASPNETCORE_HTTP_PORTS`), since .NET 8.

→ [advanced level](advanced.en.md#how-it-works)

</details>

<details><summary>6. Why a `.dockerignore` with `bin/` and `obj/`?</summary>

The host's build files must not land in the context and interfere with the build.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>7. Why `--no-restore` in `publish`?</summary>

Not to go to NuGet again: the packages are already restored by a cached layer.

→ [advanced level](advanced.en.md#how-it-works)

</details>

<details><summary>8. What is inside the `aspnet` image?</summary>

The shared runtimes without a compiler.

→ [expert level](expert.en.md#internals)

</details>

<details><summary>9. What happens if the SDK and runtime versions do not match?</summary>

An application for `net10.0` will not start on another major runtime.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. How does `PublishContainer` differ from a Dockerfile?</summary>

The image is created by `dotnet publish` without a Dockerfile; less control over layers (not run).

→ [expert level](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [A minimal image](../minimal-image/overview.en.md)

## Sources

- [Microsoft: .NET container images](https://learn.microsoft.com/en-us/dotnet/core/docker/container-images)
- [Microsoft: Containerize a .NET app with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/docker/publish-as-container)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)

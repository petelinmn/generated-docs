---
title: "Docker"
lang: en
track: docker
kind: track
doc: overview
slug: docker
tags: [docker, containers, images, dockerfile, compose]
versions: "Docker Engine 29.6, Docker Compose 5.3, Docker Desktop (Windows, WSL2)"
default_level: 4
status: draft
updated: 2026-12-03
---

# Docker

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Docker is a platform for building and running applications in containers. A container is an ordinary Linux process isolated by kernel features (namespaces and cgroups) and started from an **image**: an immutable set of layers with a file system and metadata. An image is built from a `Dockerfile`, stored in a registry and runs the same on a laptop, in CI and on a server. For several related containers Docker Compose is used.

**Prerequisites:** modules 01–03 of the [Linux track](../linux/overview.en.md) (shell, files, permissions). There is also a short introduction to containers in the [Kubernetes module "Containers and Docker"](../kubernetes/modules/01-containers/overview.en.md); this track goes deeper.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Where to work | Docker Desktop (Windows, WSL2 backend) or Docker Engine on Linux |
| CLI | `docker`, `docker compose`, `docker buildx` |
| Dockerfile check | hadolint |
| Module code | `code/` — `examples/NN-name/` (Dockerfile, `compose.yaml`, sources), `solutions/`, `tests/*.bats` |
| Run all module tests | `bats tests` inside `code/`: building images and checking they run; test containers and images are named `learn-*` |
| Clean up after a module | `docker rm -f $(docker ps -aq --filter name=learn-)`, `docker rmi` for `learn/*` images |

> ⚠️ The examples run containers and publish ports. Use names with the `learn-` prefix, free ports and do not touch other people's containers.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check, no code), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Containers and Docker](modules/01-containers-and-docker/overview.en.md) — what a container is, `run`, `ps`, `exec`, `logs`, lifecycle, ports
- [02 · Images and registries](modules/02-images-and-registries/overview.en.md) — layers, tags and digests, pull and push, a local registry
- [03 · Dockerfile](modules/03-dockerfile/overview.en.md) — instructions, layer cache, ENTRYPOINT and CMD, `.dockerignore`, PID 1
- [04 · Volumes and data](modules/04-volumes-and-data/overview.en.md) — volumes, bind mounts, tmpfs, data persistence
- [05 · Networking](modules/05-networking/overview.en.md) — bridge, DNS between containers, publishing ports, host and none
- [06 · Docker Compose](modules/06-compose/overview.en.md) — multi-container applications, services, networks and volumes

### Part 2. Advanced topics

- [07 · Multi-stage builds and BuildKit](modules/07-multi-stage-and-buildkit/overview.en.md) — stages, cache mounts, build secrets
- [08 · Image optimization and security](modules/08-image-optimization-and-security/overview.en.md) — size, base images, non-root, scanning
- [09 · Compose in practice](modules/09-compose-in-practice/overview.en.md) — profiles, healthchecks, dependencies, overrides
- [10 · Runtime configuration](modules/10-runtime-configuration/overview.en.md) — resource limits, restart policies, logs, environment variables
- [11 · Registries and CI](modules/11-registries-and-ci/overview.en.md) — tagging strategy, build cache in CI, publishing images

### Part 3. Expert topics

- [12 · Internals](modules/12-internals/overview.en.md) — namespaces, cgroups, overlayfs, containerd and runc, OCI
- [13 · Security in depth](modules/13-security-deep-dive/overview.en.md) — capabilities, seccomp, rootless, read-only, secrets
- [14 · Troubleshooting](modules/14-troubleshooting/overview.en.md) — crashed containers, networking, disk space, `docker events` and `inspect`
- [15 · Multi-platform and supply chain](modules/15-multi-platform-and-supply-chain/overview.en.md) — buildx, SBOM, image signing

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Tools

- [dive](tools/dive/overview.en.md) — analyzing image layers
- [hadolint](tools/hadolint/overview.en.md) — a Dockerfile linter
- [lazydocker](tools/lazydocker/overview.en.md) — a terminal UI for Docker

## Recipes

- [Containerizing a Python application](recipes/containerize-python-app/overview.en.md) — Dockerfile, dependencies, non-root
- [Containerizing a .NET application](recipes/containerize-dotnet-app/overview.en.md) — a multi-stage build and a minimal image
- [An application with a database in Compose](recipes/compose-app-with-db/overview.en.md) — application, database, volumes and a healthcheck
- [A minimal image](recipes/minimal-image/overview.en.md) — from hundreds of megabytes to tens
- [Development with hot reload](recipes/hot-reload-dev/overview.en.md) — bind mounts and Compose Watch

## Projects

- [Containerizing a multi-service application](projects/containerize-multi-service-app/overview.en.md) — three services, Compose, healthchecks, volumes
- [Shrink an image](projects/shrink-an-image/overview.en.md) — step-by-step reduction and hardening of an image

## Related tracks

- [Linux](../linux/overview.en.md) — the foundation: processes, permissions, networking, namespaces and cgroups
- [Kubernetes](../kubernetes/overview.en.md) — container orchestration; images from this track run there
- [Python](../python/overview.en.md), [C# / .NET](../csharp/overview.en.md) — applications to containerize
- [CI/CD](../cicd/overview.en.md) — pipelines that build and publish images
- the kernel mechanisms containers stand on: [Virtualization and containers](../operating-systems/modules/10-virtualization/overview.en.md)
- [Infrastructure security: container security](../infrastructure-security/modules/05-container-security/overview.en.md)
- [Testing](../testing/overview.en.md)
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Observability](../observability/overview.en.md)

## Sources

- [Docker documentation](https://docs.docker.com/)
- [Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Open Container Initiative](https://opencontainers.org/)

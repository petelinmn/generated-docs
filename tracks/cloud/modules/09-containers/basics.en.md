---
title: "09 · Containers in Azure: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Containers in Azure: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Where to keep images and where to run them.

## Container Registry

| SKU | Included storage | Features |
|---|---|---|
| Basic | 10 GiB | learning and small projects |
| Standard | 100 GiB | same capabilities, more storage and throughput |
| Premium | 500 GiB | geo-replication, private link, customer-managed keys |

An image can be built in Azure itself, without local Docker:

```console
$ az acr build --help
    az acr build : Queues a quick build, providing streaming logs for an Azure Container Registry.
```

ACR Tasks can also trigger automatically: on a commit, on a base image update or on a schedule.

## Tags and digests

A local registry shows a property common to all registries, ACR included:

```console
$ docker tag alpine:3.20 127.0.0.1:5055/learn/app:v1
$ docker push 127.0.0.1:5055/learn/app:v1
v1 -> digest sha256:c64c687cbea9…

$ docker tag alpine:3.22 127.0.0.1:5055/learn/app:v1
$ docker push 127.0.0.1:5055/learn/app:v1
v1 -> digest sha256:9db293488671…
```

Only the digest is kept from the `docker push` output. The same `v1` tag now points to different content. So use unique tags (version, commit hash) or a digest reference (`image@sha256:…`) — otherwise "the same version" may be different code.

## Where to run

| | Container Instances | Container Apps | App Service | AKS |
|---|---|---|---|---|
| What it is | one on-demand "pod" | a serverless platform for microservices and jobs | web hosting | managed Kubernetes |
| Scaling | none | by traffic and events, to zero | by plan | Kubernetes means |
| Kubernetes API | no | no | no | yes |

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [Docker images and registries](../../../docker/modules/02-images-and-registries/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Publishing an image from CI](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [Registry SKUs](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus)
- [ACR Tasks](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-tasks-overview)
- [Container Apps revisions](https://learn.microsoft.com/en-us/azure/container-apps/revisions)
- [Container options comparison](https://learn.microsoft.com/en-us/azure/container-apps/compare-options)
- [AKS core concepts](https://learn.microsoft.com/en-us/azure/aks/core-aks-concepts)
- [AKS workload identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)

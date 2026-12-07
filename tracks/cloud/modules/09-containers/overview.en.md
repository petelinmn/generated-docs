---
title: "09 · Containers in Azure"
lang: en
track: cloud
kind: module
doc: overview
slug: 09-containers
part: 2
levels: [1, 2, 3, 4]
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-07
---

# 09 · Containers in Azure

🌐 [Русский](overview.ru.md) · **English**

> Containers in Azure: an image registry (Container Registry) and several places to run them — from a single container to full Kubernetes.

## In short

It assumes you know [Docker](../../../docker/modules/01-containers-and-docker/overview.en.md). Here is what the cloud adds. Tag behaviour was checked on a local registry; the Azure services follow the documentation.

## Key ideas

- A tag can be moved, a digest cannot: deploy by an immutable reference.
- Container Apps run containers without managing Kubernetes.
- AKS is for when you need Kubernetes itself and will operate it.
- Liveness and readiness answer different questions.
- A pod reaches Azure through workload identity, not secrets.

## Minimal example

```console
$ az acr build --registry learnacr --image shop/api:1.4.2 .
$ az containerapp update --name api --resource-group learn --image learnacr.azurecr.io/shop/api:1.4.2
```

## When to use and when not

| Need | Service |
|---|---|
| An HTTP service or worker without Kubernetes | Container Apps |
| A web app from a single container | App Service |
| A one-off container run | Container Instances |
| The Kubernetes API, operators, complex topologies | AKS |
| An event handler in a container | Functions or Container Apps jobs |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | registry, where to run containers, cloud builds |
| [2. Advanced theory](advanced.en.md) | revisions and traffic, health checks, AKS and workload identity |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 09-containers level 5` |
| 6. Tests | not created yet — `/learn cloud 09-containers level 6` |

## Related materials

- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [Docker images and registries](../../../docker/modules/02-images-and-registries/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Publishing an image from CI](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)
- [Cloud: multicloud and migration](../17-multicloud-and-migration/overview.en.md)

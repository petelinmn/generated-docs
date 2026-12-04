---
title: "Project: deploying your own application"
lang: en
track: kubernetes
kind: project
doc: overview
slug: deploy-own-app
part: 2
tags: [kubernetes, helm, deployment, kind, probes]
status: draft
updated: 2026-12-04
---

# Project: deploying your own application

🌐 [Русский](overview.ru.md) · **English**

> We take an application from other tracks — for example the [FastAPI REST service](../../../python/projects/fastapi-service/overview.en.md) — and bring it to a Helm chart in a local kind cluster. It reinforces Deployment, Service, configuration, probes and Helm.

**Uses modules:** [05 · Deployments](../../modules/05-deployments/overview.en.md), [06 · Services](../../modules/06-services/overview.en.md), [07 · Config and secrets](../../modules/07-config-and-secrets/overview.en.md), [11 · Probes and resources](../../modules/11-probes-and-resources/overview.en.md), [13 · Helm](../../modules/13-helm/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- The application is built into an image and loaded into the kind cluster (an image with the `learn/` prefix, namespace `learn-proj`).
- Manifests: a Deployment (2 replicas), a Service, a ConfigMap for settings and a Secret for the key (the value is not in the repository).
- Startup, readiness and liveness probes; resource requests and limits.
- The same manifests are packaged as a Helm chart with a `values.yaml` for the image, the replica count and the resources.
- Checks: `helm lint`, `helm template | kubeconform`, access to the application via `kubectl port-forward` on a free port.

### Extra

- A zero-downtime update (`maxUnavailable: 0`) verified while rolling out a new version.
- Ingress or Gateway API on a local domain.
- A PodDisruptionBudget.

## Architecture

```mermaid
flowchart LR
    I[Image in kind] --> D[Deployment x2]
    C[ConfigMap] --> D
    S[Secret] --> D
    D --> SV[Service]
    H[Helm chart] -.renders.-> D
    SV --> PF[port-forward]
```

The chart contains no secrets: the key value is passed at install time and is not kept in the repository's `values.yaml`.

## Stages

1. Build the image and load it into kind.
2. Write the Deployment and Service manifests.
3. Move settings to a ConfigMap and a Secret.
4. Add probes and resources.
5. Package the chart and check it with the linter.
6. Install the chart and reach the application.
7. Extra: zero-downtime update, Ingress.
8. Remove the `learn-*` resources.

## Definition of done

- A pod is ready only after the readiness probe passes.
- Changing the replica count takes a single `values.yaml` value.
- `helm lint` and `kubeconform` report no errors.
- The `learn-*` namespace and images are removed after the work; other clusters are untouched.

## Hints

<details><summary>Stuck on the image in kind</summary>

An image from local Docker is not visible to the cluster by itself: load it with `kind load docker-image` and set `imagePullPolicy: IfNotPresent` ([03 · Local cluster](../../modules/03-local-cluster-and-kubectl/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).

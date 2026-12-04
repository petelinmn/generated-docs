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

1. Н
2. а
3. п
4. и
5. ш
6. и
7. т
8. е
9.  
10. м
11. а
12. н
13. и
14. ф
15. е
16. с
17. т
18. ы
19.  
20. D
21. e
22. p
23. l
24. o
25. y
26. m
27. e
28. n
29. t
30.  
31. и
32.  
33. S
34. e
35. r
36. v
37. i
38. c
39. e
40. .

## Definition of done

- С
- м
- е
- н
- а
-  
- ч
- и
- с
- л
- а
-  
- р
- е
- п
- л
- и
- к
-  
- д
- е
- л
- а
- е
- т
- с
- я
-  
- о
- д
- н
- и
- м
-  
- з
- н
- а
- ч
- е
- н
- и
- е
- м
-  
- `
- v
- a
- l
- u
- e
- s
- .
- y
- a
- m
- l
- `
- .

## Hints

<details><summary>Stuck on the image in kind</summary>

An image from local Docker is not visible to the cluster by itself: load it with `kind load docker-image` and set `imagePullPolicy: IfNotPresent` ([03 · Local cluster](../../modules/03-local-cluster-and-kubectl/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).

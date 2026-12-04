---
title: "Project: a full-stack cluster"
lang: en
track: kubernetes
kind: project
doc: overview
slug: full-stack-cluster
part: 3
tags: [kubernetes, gateway-api, observability, gitops, security]
status: draft
updated: 2026-12-04
---

# Project: a full-stack cluster

🌐 [Русский](overview.ru.md) · **English**

> We assemble a "production-like" cluster in kind: ingress through Gateway API, monitoring, GitOps and security policies. It reinforces network ingress, observability, GitOps and protection.

**Uses modules:** [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md), [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md), [16 · Observability](../../modules/16-observability/overview.en.md), [17 · Security](../../modules/17-security/overview.en.md), [20 · GitOps](../../modules/20-gitops/overview.en.md)  
**Time:** ~10–14 h

## Requirements

### Mandatory

- A kind cluster (a name with the `learn-` prefix) with a demo application of two services.
- Ingress through Gateway API: path-based routing to two services.
- Monitoring: cluster and application metrics, one dashboard and one alert rule.
- GitOps: the cluster state is described in a Git repository; a change in the repository is applied by a controller without `kubectl apply`.
- Security: RBAC with minimal permissions, a "deny all, allow what is needed" NetworkPolicy, Pod Security Standards on the namespace.

### Extra

- TLS at the ingress.
- Autoscaling the application by load.
- Checking manifests with policies (admission) before applying.

## Architecture

```mermaid
flowchart LR
    U[Client] --> GW[Gateway API]
    GW --> A[service-a]
    GW --> B[service-b]
    G[(Git repo)] --> CD[GitOps controller]
    CD --> K[(Cluster state)]
    M[Metrics] --> D[Dashboard + alert]
    NP[NetworkPolicy + RBAC] -.protect.-> A
```

Everything except the cluster itself is installed from Git, so recreating the cluster comes down to one command and waiting for synchronization.

## Stages

1. Н
2. а
3. с
4. т
5. р
6. о
7. й
8. т
9. е
10.  
11. G
12. a
13. t
14. e
15. w
16. a
17. y
18.  
19. A
20. P
21. I
22.  
23. и
24.  
25. м
26. а
27. р
28. ш
29. р
30. у
31. т
32. ы
33. .

## Definition of done

- З
- а
- п
- р
- е
- щ
- ё
- н
- н
- ы
- й
-  
- т
- р
- а
- ф
- и
- к
-  
- м
- е
- ж
- д
- у
-  
- с
- е
- р
- в
- и
- с
- а
- м
- и
-  
- д
- е
- й
- с
- т
- в
- и
- т
- е
- л
- ь
- н
- о
-  
- б
- л
- о
- к
- и
- р
- у
- е
- т
- с
- я
-  
- (
- п
- р
- о
- в
- е
- р
- е
- н
- о
-  
- з
- а
- п
- р
- о
- с
- о
- м
- )
- .

## Hints

<details><summary>Stuck on NetworkPolicy</summary>

Policies work only with a network plugin that supports them: make sure the kind cluster's CNI does, and verify with a denial: a request between services must time out ([17 · Security](../../modules/17-security/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).

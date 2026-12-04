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

1. Create the cluster and the application.
2. Set up Gateway API and routes.
3. Connect monitoring, a dashboard and an alert.
4. Describe the state in Git and connect a GitOps controller.
5. Add RBAC, NetworkPolicy and Pod Security.
6. Check each protection with a negative test.
7. Extra: TLS, autoscaling.
8. Delete the `learn-*` cluster.

## Definition of done

- A manifest change in Git appears in the cluster without manual apply.
- Forbidden traffic between services is really blocked (verified by a request).
- The alert fires in the test scenario.
- Only the `learn-*` cluster is affected.

## Hints

<details><summary>Stuck on NetworkPolicy</summary>

Policies work only with a network plugin that supports them: make sure the kind cluster's CNI does, and verify with a denial: a request between services must time out ([17 · Security](../../modules/17-security/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).

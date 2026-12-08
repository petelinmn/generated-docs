---
title: "09 · Containers in Azure: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Containers in Azure: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). AKS and access from pods.

## What Azure manages in AKS

The control plane (API server, etcd, scheduler, controllers) is managed by Azure. Nodes are virtual machines you pay for.

| Tier | Feature |
|---|---|
| Free | all features, no financially backed SLA |
| Standard | uptime SLA, up to 5000 nodes |
| Premium | plus long-term version support |

A **system node pool** hosts system pods (such as CoreDNS), a **user node pool** your applications. Upgrading Kubernetes versions and node images remains your responsibility even when Azure automates it.

## Workload identity

A pod obtains an Entra ID token through federation: the cluster acts as an OIDC provider, and a managed identity trusts a specific service account.

```yaml
apiVersion: v1
kind: ServiceAccount
metadata:
  name: api
  annotations:
    azure.workload.identity/client-id: "<client-id of the managed identity>"
---
# in the pod template of the Deployment
metadata:
  labels:
    azure.workload.identity/use: "true"
spec:
  serviceAccountName: api
```

The pod label is required: the webhook uses it to inject the token and environment variables, which `DefaultAzureCredential` picks up as workload identity. It replaces secrets in the cluster and the former pod-managed identity.

> ⚠️ Check: The manifest was not applied: it needs an AKS cluster with workload identity enabled and a federated credential.

## Delivery and equivalents

- Give applications and clusters pull permission through a role, not a registry password.
- Scan images and keep base images updated.
- Build once and promote the same digest through environments.

| Azure | AWS | Google Cloud |
|---|---|---|
| Container Registry | ECR | Artifact Registry |
| Container Apps | Fargate, App Runner | Cloud Run |
| AKS | EKS | GKE |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. Tag versus digest?</summary>

A tag can move; a digest is determined by content.

→ [basics](basics.en.md#tags-and-digests)

</details>

<details><summary>2. Can an image be built without local Docker?</summary>

Yes, `az acr build`.

→ [basics](basics.en.md#container-registry)

</details>

<details><summary>3. AKS rather than Container Apps when?</summary>

When you need the Kubernetes API.

→ [basics](basics.en.md#where-to-run)

</details>

<details><summary>4. What creates a new revision?</summary>

A change to the app template.

→ [advanced](advanced.en.md#container-apps-revisions)

</details>

<details><summary>5. A failed update in Single mode?</summary>

Traffic stays on the old revision.

→ [advanced](advanced.en.md#container-apps-revisions)

</details>

<details><summary>6. Why not check the database in liveness?</summary>

A database outage would restart everything.

→ [advanced](advanced.en.md#health-checks)

</details>

<details><summary>7. What does failed readiness do?</summary>

Removes it from balancing.

→ [advanced](advanced.en.md#health-checks)

</details>

<details><summary>8. Who manages the AKS control plane?</summary>

Azure.

→ [expert](expert.en.md#what-azure-manages-in-aks)

</details>

<details><summary>9. How does a pod access Azure without a secret?</summary>

Workload identity federation.

→ [expert](expert.en.md#workload-identity)

</details>

<details><summary>10. What does "build once" mean?</summary>

Promote the same digest across environments.

→ [expert](expert.en.md#delivery-and-equivalents)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

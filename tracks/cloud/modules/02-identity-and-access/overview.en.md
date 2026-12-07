---
title: "02 · Identity and access"
lang: en
track: cloud
kind: module
doc: overview
slug: 02-identity-and-access
part: 1
levels: [1, 2, 3, 4]
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 02 · Identity and access

🌐 [Русский](overview.ru.md) · **English**

> Access in Azure answers three questions: who (a principal in Microsoft Entra ID), what is allowed (a role definition) and where (a scope). An application is best given a managed identity instead of passwords.

## In short

Permissions add up from assigned roles and are inherited down the resource hierarchy. Management roles and data roles differ. Everything that can be shown without a subscription was run: `DefaultAzureCredential` behaviour, the SDK's token requests and a model of permission evaluation.

## Key ideas

- A role assignment = principal + role + scope.
- The model is additive; `NotActions` is not a deny.
- `Contributor` manages resources but cannot grant access.
- A management role gives no access to data.
- In production pick a specific credential rather than the whole chain.

## Minimal example

```csharp
// No password in code or configuration: the platform issues the token.
var credential = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
var blobs = new BlobServiceClient(new Uri("https://account.blob.core.windows.net"), credential);
```

## When to use and when not

| Situation | Use |
|---|---|
| Code runs in Azure | managed identity |
| CI outside Azure (such as GitHub Actions) | workload identity federation |
| Development on your machine | developer sign-in (CLI, IDE) |
| A secret or key in configuration | only when a service supports nothing else, and keep it in Key Vault |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | principals, roles, scopes, managed identity |
| [2. Advanced theory](advanced.en.md) | DefaultAzureCredential, tokens and scopes, permission evaluation |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 02-identity-and-access level 5` |
| 6. Tests | not created yet — `/learn cloud 02-identity-and-access level 6` |

## Related materials

- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Secrets and environments in CI](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Cloud: compute](../03-compute/overview.en.md)
- [Cloud: storage](../04-storage/overview.en.md)
- [Cloud: databases](../06-databases/overview.en.md)
- [Cloud: containers in Azure](../09-containers/overview.en.md)
- [Cloud: infrastructure as code](../10-infrastructure-as-code/overview.en.md)
- [Cloud: secrets and configuration](../11-secrets-and-configuration/overview.en.md)
- [Cloud: security](../14-security/overview.en.md)
- [Cloud: governance](../16-governance/overview.en.md)

---
title: "02 · Identity and access: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 02 · Identity and access: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Federation, limits and common mistakes.

## Workload identity federation

An external workload (CI, a cluster outside Azure, another cloud) used to receive an application secret or certificate: it leaks and expires. Federation instead trusts the external provider's token: a federated identity credential is added to a user-assigned identity or app registration, and the external token is exchanged for an Entra ID token. There is no secret to store.

The trust condition (issuer, subject, audience) must be precise: a broad one lets someone else's pipeline or branch in.

> ⚠️ Check: Federation setup was not performed.

## Limits and access management

- Up to 5000 role assignments per subscription; the limit cannot be raised. So assign roles to groups, not to people one by one.
- Custom roles: `Actions`, `NotActions`, `DataActions`, `NotDataActions` and `AssignableScopes`.
- A deny assignment blocks an action even if a role grants it.
- Privileged Identity Management gives temporary instead of standing privileges; Conditional Access adds sign-in conditions (such as MFA).
- Entra ID directory roles and Azure RBAC roles are different systems.

> ⚠️ Check: Privileged Identity Management, Conditional Access and the distinction from directory roles come from general knowledge and were not checked against the documentation separately.

## Common mistakes and equivalents

- `Owner` on a subscription "to make it work".
- A storage account key in configuration instead of roles: the key allows everything and does not show who acted.
- Expecting an assignment to act instantly: permission changes take time to propagate, and an already issued token lives until it expires.
- One shared identity for all services.

| Azure | AWS | Google Cloud |
|---|---|---|
| Microsoft Entra ID | IAM Identity Center, IAM | Cloud Identity |
| Azure RBAC | IAM policies | IAM |
| Managed identity | an IAM role for the application | a service account |
| Workload identity federation | roles with external trust | Workload Identity Federation |

> ⚠️ Check: The pages used do not state the assignment propagation delay or token lifetimes; the mappings are approximate.

## Interview questions

<details><summary>1. Authentication versus authorization?</summary>

Who it is and what it may do.

→ [basics](basics.en.md#principals)

</details>

<details><summary>2. What makes a role assignment?</summary>

Principal, role definition, scope.

→ [basics](basics.en.md#roles-and-scopes)

</details>

<details><summary>3. `Contributor` versus `Owner`?</summary>

It cannot assign roles.

→ [basics](basics.en.md#roles-and-scopes)

</details>

<details><summary>4. When is a user-assigned identity needed?</summary>

When it is shared or must outlive the resource.

→ [basics](basics.en.md#managed-identity)

</details>

<details><summary>5. Why not `DefaultAzureCredential` in production?</summary>

Unpredictability and extra attempts.

→ [advanced](advanced.en.md#defaultazurecredential)

</details>

<details><summary>6. Why a `401` when Key Vault is first used?</summary>

It is a challenge telling the client which token to get.

→ [advanced](advanced.en.md#tokens-and-their-scope)

</details>

<details><summary>7. Is `NotActions` a deny?</summary>

No, another role may grant it.

→ [advanced](advanced.en.md#effective-permissions)

</details>

<details><summary>8. Can `Contributor` read blobs through Entra ID?</summary>

No, a role with `DataActions` is needed.

→ [advanced](advanced.en.md#effective-permissions)

</details>

<details><summary>9. What does workload identity federation replace?</summary>

Secrets and certificates of external workloads.

→ [expert](expert.en.md#workload-identity-federation)

</details>

<details><summary>10. Why assign roles to groups?</summary>

Convenience and the assignment limit.

→ [expert](expert.en.md#limits-and-access-management)

</details>

<details><summary>11. Why is a storage account key bad?</summary>

Full access not tied to an identity.

→ [expert](expert.en.md#common-mistakes-and-equivalents)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Secrets and environments in CI](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Azure RBAC overview](https://learn.microsoft.com/en-us/azure/role-based-access-control/overview)
- [Role definitions](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-definitions)
- [Privileged built-in roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles/privileged)
- [RBAC limits](https://learn.microsoft.com/en-us/azure/role-based-access-control/troubleshoot-limits)
- [Managed identities](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/overview)
- [Credential chains in .NET](https://learn.microsoft.com/en-us/dotnet/azure/sdk/authentication/credential-chains)
- [Workload identity federation](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation)

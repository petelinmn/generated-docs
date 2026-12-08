---
title: "11 · Secrets and configuration: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Secrets and configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Limits, resilience and mistakes.

## Throttling

Per vault per region per 10 seconds: 4000 ordinary operations and 300 create and import operations; the subscription-wide limit is five times a single vault's. So:

- do not read a secret on every request — cache it;
- do not make hundreds of instances re-read everything at once;
- do not put every application into one vault.

## Startup resilience

If configuration is read from Key Vault at startup, an unreachable vault or a permissions mistake stops the app from starting. Check in advance: the role is assigned at the right scope, the network allows it (private endpoint and DNS), the identity is attached to the resource. App Service and Container Apps can substitute Key Vault values into settings themselves — then your code needs no SDK.

> ⚠️ Check: Key Vault references in App Service and Container Apps were not exercised or separately checked against the documentation.

## Common mistakes and equivalents

- A secret in the repository or image "for now".
- One value for all environments.
- No expiry and no rotation.
- A secret ends up in logs along with the configuration.
- Rotation happened, but applications still hold the old value.

| Azure | AWS | Google Cloud |
|---|---|---|
| Key Vault (secrets) | Secrets Manager, Parameter Store | Secret Manager |
| Key Vault (keys) | KMS, CloudHSM | Cloud KMS |
| App Configuration | AppConfig | Firebase Remote Config |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. What does Key Vault hold?</summary>

Secrets, keys, certificates.

→ [basics](basics.en.md#key-vault)

</details>

<details><summary>2. How is `Db:Host` named as a secret?</summary>

`Db--Host`.

→ [basics](basics.en.md#secrets-as-net-configuration)

</details>

<details><summary>3. What does purge protection give?</summary>

No permanent deletion before the interval ends.

→ [basics](basics.en.md#deletion-and-protection)

</details>

<details><summary>4. Will the app see a rotation by itself?</summary>

Not without a reload.

→ [advanced](advanced.en.md#cache-and-reload)

</details>

<details><summary>5. Why two keys?</summary>

So rotation does not break current clients.

→ [advanced](advanced.en.md#rotation-without-downtime)

</details>

<details><summary>6. App Configuration versus Key Vault?</summary>

Settings and flags versus secrets.

→ [advanced](advanced.en.md#app-configuration)

</details>

<details><summary>7. When does App Configuration refresh?</summary>

On incoming requests after the interval.

→ [advanced](advanced.en.md#app-configuration)

</details>

<details><summary>8. Why not read a secret per request?</summary>

Throttling and latency.

→ [expert](expert.en.md#throttling)

</details>

<details><summary>9. What can stop an app using Key Vault from starting?</summary>

Permissions, networking, a missing identity.

→ [expert](expert.en.md#startup-resilience)

</details>

<details><summary>10. How best to protect a secret for Azure access?</summary>

Have none: use a managed identity.

→ [expert](expert.en.md#common-mistakes-and-equivalents)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [C# configuration and DI](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Secrets and environments in CI](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes config and secrets](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)

## Sources

- [Key Vault basic concepts](https://learn.microsoft.com/en-us/azure/key-vault/general/basic-concepts)
- [Soft delete](https://learn.microsoft.com/en-us/azure/key-vault/general/soft-delete-overview)
- [Key Vault RBAC](https://learn.microsoft.com/en-us/azure/key-vault/general/rbac-guide)
- [Service limits](https://learn.microsoft.com/en-us/azure/key-vault/general/service-limits)
- [Dual-credential rotation](https://learn.microsoft.com/en-us/azure/key-vault/secrets/tutorial-rotation-dual)
- [Key Vault configuration provider](https://learn.microsoft.com/en-us/aspnet/core/security/key-vault-configuration)
- [App Configuration](https://learn.microsoft.com/en-us/azure/azure-app-configuration/overview)
- [Dynamic configuration](https://learn.microsoft.com/en-us/azure/azure-app-configuration/enable-dynamic-configuration-aspnet-core)

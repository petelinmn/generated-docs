---
title: "11 · Secrets and configuration"
lang: en
track: cloud
kind: module
doc: overview
slug: 11-secrets-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-07
---

# 11 · Secrets and configuration

🌐 [Русский](overview.ru.md) · **English**

> Secrets live in Key Vault, ordinary settings and flags in App Configuration or environment variables. And the best secret is the one that does not exist because there is a managed identity.

## In short

Verified with the real Key Vault configuration provider answered by an in-process stub: this shows name mapping and reload conditions. No real vault was used.

## Key ideas

- A secret is not a setting: different stores and permissions.
- `--` in a secret name becomes `:` in configuration.
- Values are cached: rotation needs a reload.
- Rotation without downtime means two valid keys.
- Soft delete is always on; purge protection is optional.

## Minimal example

```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri("https://learn.vault.azure.net"),
    new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));
```

## When to use and when not

| What | Where |
|---|---|
| A password, API key, certificate | Key Vault |
| A setting shared by many services | App Configuration |
| A feature flag | App Configuration (feature flags) |
| A simple setting of one app | an environment variable |
| Access to an Azure service | managed identity, no secret |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what goes where, Key Vault, the configuration provider |
| [2. Advanced theory](advanced.en.md) | reload, rotation, App Configuration, limits |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 11-secrets-and-configuration level 5` |
| 6. Tests | not created yet — `/learn cloud 11-secrets-and-configuration level 6` |

## Related materials

- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [C# configuration and DI](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Secrets and environments in CI](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes config and secrets](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)
- [Cloud: security](../14-security/overview.en.md)
- Application security: [Secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)

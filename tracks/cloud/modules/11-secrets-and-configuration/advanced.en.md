---
title: "11 · Secrets and configuration: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Secrets and configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Caching, rotation and shared configuration.

## Cache and reload

From the example above: after the value changed in the vault, the application kept seeing the old one. By default the provider reads secrets once for the application's lifetime. Re-read with `Reload()` or the `ReloadInterval` option (unset by default). On reload the provider re-fetches only secrets whose update time changed.

For the new value to reach your code use `IOptionsSnapshot<T>` or `IOptionsMonitor<T>`, not a value stored once in a field. Clients that received a connection string at construction have to be recreated.

## Rotation without downtime

If a service has two keys (as a storage account does), regenerate the one not in use and publish it as a new secret version. A model:

```csharp
var service = new HashSet<string> { "key1-v1", "key2-v1" }; // the service accepts both keys
var secret = "key1-v1";                                   // what the vault currently hands out
var appCache = secret;                                    // what the application still holds

Rotate();
Console.WriteLine($"vault: {secret}; app still uses {appCache}: {(service.Contains(appCache) ? "accepted" : "rejected")}");
appCache = secret; // the application refreshes in its own time
Console.WriteLine($"app now uses {appCache}: {(service.Contains(appCache) ? "accepted" : "rejected")}");

void Rotate()
{
    // Regenerate the key that is NOT in use, then publish it.
    var idle = secret.StartsWith("key1") ? "key2" : "key1";
    var old = service.Single(k => k.StartsWith(idle));
    var fresh = $"{idle}-v{int.Parse(old.Split('v')[1]) + 1}";
    service.Remove(old);
    service.Add(fresh);
    secret = fresh;
}
```

```text
vault: key2-v2; app still uses key1-v1: accepted
app now uses key2-v2: accepted
```

The application has a whole rotation cycle to pick up the new value. Key Vault can announce an approaching expiry with a `SecretNearExpiry` event (30 days ahead), on which a function performs the rotation. Note that regenerating a storage key revokes account SAS signed with it.

> ⚠️ Check: Rotation with Event Grid and a function was not performed.

## App Configuration

A central store of settings and feature flags for many services. **Labels** let you keep variants of one key, such as per environment. Secrets do not belong there — that is what Key Vault is for.

```csharp
builder.Configuration.AddAzureAppConfiguration(options => options
    .Connect(new Uri("https://learn.azconfig.io"), new DefaultAzureCredential())
    .Select("Shop:*", LabelFilter.Null)
    .ConfigureRefresh(refresh => refresh.RegisterAll()));
```

Refresh is triggered by incoming requests (the `UseAzureAppConfiguration` middleware is needed), no more often than the interval (30 seconds by default): an idle application re-reads nothing. If the service is unavailable during refresh, the app keeps using its cache.

> ⚠️ Check: The App Configuration fragment was not run.

## Related materials

- [Expert theory](expert.en.md)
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

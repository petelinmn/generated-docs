---
title: "11 · Secrets and configuration: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Secrets and configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What Key Vault is and how to read from it.

## Key Vault

It stores three kinds of objects: **secrets** (arbitrary strings), **keys** (cryptographic operations happen inside) and **certificates**. Access is controlled by Azure RBAC roles, the default model for new vaults; the older access policies are legacy. Microsoft advises a vault per application per environment.

## Secrets as .NET configuration

A colon is not allowed in secret names, so nesting is written with two dashes.

`Fake.cs`:

```csharp
using System.Net;
using System.Text;
using Azure.Core;

// A stand-in for Azure: nothing leaves the process, every request goes to `respond`.
public sealed class FakeAzure(Func<HttpRequestMessage, int, HttpResponseMessage> respond) : HttpMessageHandler
{
    private int _count;

    protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken token) =>
        respond(request, ++_count);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
        Task.FromResult(respond(request, ++_count));

    public static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}

public sealed class FakeCredential : TokenCredential
{
    public override AccessToken GetToken(TokenRequestContext context, CancellationToken token)
    {
        Console.WriteLine($"token requested for scope {string.Join(",", context.Scopes)}");
        return new AccessToken("fake-token", DateTimeOffset.UtcNow.AddHours(1));
    }

    public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken token) =>
        ValueTask.FromResult(GetToken(context, token));
}
```

The `using` directives:

```csharp
using System.Text.Json;
using Azure.Core.Pipeline;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
```

```csharp
var secrets = new Dictionary<string, string> { ["Db--Host"] = "db.internal", ["Db--Password"] = "first" };
const string vault = "https://learn.vault.azure.net";
var stamp = 1_700_000_000; // the secret's last update time
var fake = new FakeAzure((request, n) =>
{
    var path = request.RequestUri!.AbsolutePath;
    if (request.Headers.Authorization is null)
    {
        var challenge = new HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized);
        challenge.Headers.Add("WWW-Authenticate",
            "Bearer authorization=\"https://login.microsoftonline.com/tenant\", resource=\"https://vault.azure.net\"");
        return challenge;
    }
    object Item(string name, string? value = null) =>
        new { id = $"{vault}/secrets/{name}", value, attributes = new { enabled = true, updated = stamp } };

    if (path == "/secrets")
        return FakeAzure.Json(JsonSerializer.Serialize(new { value = secrets.Keys.Select(k => Item(k)) }));
    var name = path.Split('/')[2];
    return FakeAzure.Json(JsonSerializer.Serialize(Item(name, secrets[name])));
});

var client = new SecretClient(new Uri(vault), new FakeCredential(),
    new SecretClientOptions { Transport = new HttpClientTransport(fake) });
var configuration = new ConfigurationBuilder()
    .AddAzureKeyVault(client, new AzureKeyVaultConfigurationOptions())
    .Build();

Console.WriteLine($"Db:Host = {configuration["Db:Host"]}");
Console.WriteLine($"Db:Password = {configuration["Db:Password"]}");

secrets["Db--Password"] = "second"; // rotated in the vault
stamp++;
Console.WriteLine($"after rotation: {configuration["Db:Password"]}");
configuration.Reload();
Console.WriteLine($"after Reload:   {configuration["Db:Password"]}");
```

```text
token requested for scope https://vault.azure.net/.default
Db:Host = db.internal
Db:Password = first
after rotation: first
after Reload:   second
```

The application reads `Db:Password` without knowing the value came from Key Vault.

## Deletion and protection

- **Soft delete** is on by default and cannot be disabled: deleted items are kept 7 to 90 days (90 by default; the interval is set only at creation).
- **Purge protection** (optional) prevents even an administrator from permanently deleting before the interval ends.
- Because of soft delete, the name of a deleted vault or secret stays taken for a while.

> ⚠️ Check: The note about names staying taken follows from soft delete and was not checked separately.

## Related materials

- [Advanced theory](advanced.en.md)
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

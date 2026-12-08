---
title: "02 · Identity and access: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 02 · Identity and access: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). How code obtains access.

## DefaultAzureCredential

`DefaultAzureCredential` tries methods in order: environment variables, workload identity, managed identity, then developer sign-ins (Visual Studio, VS Code, Azure CLI, Azure PowerShell, Azure Developer CLI). `AZURE_TOKEN_CREDENTIALS=prod` keeps only the first three. The `using` directives:

```csharp
using System.Text.RegularExpressions;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
```

Here it is set, and the machine has none of those identities:

```csharp
var credential = new DefaultAzureCredential();
try
{
    await credential.GetTokenAsync(new TokenRequestContext(["https://management.azure.com/.default"]));
}
catch (Exception e)
{
    Console.WriteLine(e.GetType().Name);
    Console.WriteLine(e.Message);
}
```

```text
CredentialUnavailableException
DefaultAzureCredential failed to retrieve a token from the included credentials. See the troubleshooting guide for more information. https://aka.ms/azsdk/net/identity/defaultazurecredential/troubleshoot
- EnvironmentCredential authentication unavailable. Environment variables are not fully configured. See the troubleshooting guide for more information. https://aka.ms/azsdk/net/identity/environmentcredential/troubleshoot
- WorkloadIdentityCredential authentication unavailable. The workload options are not fully configured. See the troubleshooting guide for more information. https://aka.ms/azsdk/net/identity/workloadidentitycredential/troubleshoot
- ManagedIdentityCredential authentication unavailable. No response received from the managed identity endpoint.
```

The message lists what was tried and why it did not work. For production Microsoft advises replacing the chain with a specific class such as `ManagedIdentityCredential`: behaviour becomes predictable and startup faster.

## Tokens and their scope

A token is issued for a specific service. A stub in place of Azure shows what the SDK asks for.

`Fake.cs`:

```csharp
using System.Net;
using System.Text;
using Azure.Core;

// A stand-in for Azure: nothing leaves the process, every request goes to `respond`.
public sealed class FakeAzure(Func<HttpRequestMessage, int, HttpResponseMessage> respond) : HttpMessageHandler
{
    private int _count;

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

```csharp
HttpResponseMessage Respond(HttpRequestMessage request, int n)
{
    var auth = request.Headers.Authorization is null ? "no token" : "with token";
    Console.WriteLine($"{request.Method} {request.RequestUri!.Host}{request.RequestUri.AbsolutePath} ({auth})");
    if (!request.RequestUri.Host.EndsWith("vault.azure.net"))
        return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
    if (request.Headers.Authorization is null)
    {
        var challenge = new HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized);
        challenge.Headers.Add("WWW-Authenticate",
            "Bearer authorization=\"https://login.microsoftonline.com/tenant\", resource=\"https://vault.azure.net\"");
        return challenge;
    }
    return FakeAzure.Json("""{"value":"s3cr3t","id":"https://learn.vault.azure.net/secrets/db/1"}""");
}

var transport = new HttpClientTransport(new FakeAzure(Respond));
var blobs = new BlobServiceClient(new Uri("https://learn.blob.core.windows.net"), new FakeCredential(),
    new BlobClientOptions { Transport = transport });
try { await blobs.GetBlobContainerClient("files").GetPropertiesAsync(); }
catch (RequestFailedException e) { Console.WriteLine($"status {e.Status}"); }

var secrets = new SecretClient(new Uri("https://learn.vault.azure.net"), new FakeCredential(),
    new SecretClientOptions { Transport = transport });
var secret = await secrets.GetSecretAsync("db");
Console.WriteLine($"secret length: {secret.Value.Value.Length}");
```

```text
token requested for scope https://storage.azure.com/.default
GET learn.blob.core.windows.net/files (with token)
status 404
GET learn.vault.azure.net/secrets/db (no token)
token requested for scope https://vault.azure.net/.default
GET learn.vault.azure.net/secrets/db (with token)
secret length: 6
```

Storage and Key Vault have different scopes, so one credential obtains different tokens. The Key Vault client first sends the request without a token, receives `401` describing where to get one and for what, and repeats — one "extra" `401` in the logs is normal.

## Effective permissions

A model (not an Azure call) with built-in role definitions; only part of `Contributor`'s exclusions is listed:

```csharp
var contributor = new Role("Contributor", ["*"],
    ["Microsoft.Authorization/*/Delete", "Microsoft.Authorization/*/Write", "Microsoft.Authorization/elevateAccess/Action"], []);
var accessAdmin = new Role("User Access Administrator", ["*/read", "Microsoft.Authorization/*", "Microsoft.Support/*"], [], []);
var blobReader = new Role("Storage Blob Data Reader (simplified)", [], [],
    ["Microsoft.Storage/storageAccounts/blobServices/containers/blobs/read"]);

const string createVm = "Microsoft.Compute/virtualMachines/write";
const string assignRole = "Microsoft.Authorization/roleAssignments/write";
const string readBlob = "Microsoft.Storage/storageAccounts/blobServices/containers/blobs/read";

Console.WriteLine($"Contributor creates a VM:        {Allowed(createVm, contributor)}");
Console.WriteLine($"Contributor assigns a role:      {Allowed(assignRole, contributor)}");
Console.WriteLine($"Contributor + access admin:      {Allowed(assignRole, contributor, accessAdmin)}");
Console.WriteLine($"Contributor reads blob data:     {DataAllowed(readBlob, contributor)}");
Console.WriteLine($"Blob Data Reader reads blobs:    {DataAllowed(readBlob, blobReader)}");

static bool Matches(string pattern, string action) =>
    Regex.IsMatch(action, "^" + Regex.Escape(pattern).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase);

static bool Allowed(string action, params Role[] roles) => roles.Any(role =>
    role.Actions.Any(p => Matches(p, action)) && !role.NotActions.Any(p => Matches(p, action)));

static bool DataAllowed(string action, params Role[] roles) => roles.Any(role =>
    role.DataActions.Any(p => Matches(p, action)));

record Role(string Name, string[] Actions, string[] NotActions, string[] DataActions);
```

```text
Contributor creates a VM:        True
Contributor assigns a role:      False
Contributor + access admin:      True
Contributor reads blob data:     False
Blob Data Reader reads blobs:    True
```

- A role's effective permissions are `Actions` minus `NotActions`.
- Different assignments are unioned, so what one role excludes another may grant.
- `DataActions` are evaluated separately: `Contributor` cannot read blobs through Entra ID.

> ⚠️ Check: The real evaluation also considers deny assignments and assignment conditions; token issuance by a real Entra ID and managed identity in Azure were not exercised.

## Related materials

- [Expert theory](expert.en.md)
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

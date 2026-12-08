---
title: "01 · Cloud and Azure fundamentals: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 01 · Cloud and Azure fundamentals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). What happens when you "create a resource".

## Resource Manager is a REST API

The portal, CLI, SDKs and templates all call one service — Azure Resource Manager at `https://management.azure.com`. To see the request, we replace the SDK transport with a stub.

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

The `using` directives for the examples:

```csharp
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
```

```csharp
const string subscriptionId = "11111111-1111-1111-1111-111111111111";
var fake = new FakeAzure((request, n) =>
{
    Console.WriteLine($"{request.Method} {request.RequestUri!.AbsoluteUri}");
    if (request.Content is not null) Console.WriteLine($"body: {request.Content.ReadAsStringAsync().Result}");
    return FakeAzure.Json("""
        {"id":"/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/demo",
         "name":"demo","location":"westeurope","properties":{"provisioningState":"Succeeded"}}
        """);
});
var arm = new ArmClient(new FakeCredential(), subscriptionId,
    new ArmClientOptions { Transport = new HttpClientTransport(fake) });

var groups = arm.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId))
    .GetResourceGroups();
var data = new ResourceGroupData(AzureLocation.WestEurope);
data.Tags.Add("env", "learn");
var operation = await groups.CreateOrUpdateAsync(WaitUntil.Completed, "demo", data);
Console.WriteLine($"{operation.Value.Data.Name}: {operation.Value.Data.ResourceGroupProvisioningState}");
```

```text
token requested for scope https://management.azure.com//.default
PUT https://management.azure.com/subscriptions/11111111-1111-1111-1111-111111111111/resourcegroups/demo?api-version=2022-09-01
body: {"tags":{"env":"learn"},"location":"westeurope"}
demo: Succeeded
```

Three things show: the SDK first obtains a token for Resource Manager, creation is a `PUT` to the resource identifier rather than a "create new" `POST`, and the body describes the desired state. Repeating the `PUT` with the same body does not create a second resource: the operation is idempotent by design.

## Control plane and data plane

| | Control plane | Data plane |
|---|---|---|
| Examples | create a storage account or a machine | read and write blobs, RDP in, query data |
| Endpoint | `management.azure.com` | the resource's own endpoint |
| Permissions | roles with actions on resources | roles with data actions, or access keys |

It follows that permission to manage a resource is not permission to read its data — although whoever can retrieve access keys through management gets the data too.

## Locks and tags

| | Locks | Tags |
|---|---|---|
| Purpose | protect against accidental change or deletion | labels for accounting and search |
| Kinds | `CanNotDelete`, `ReadOnly` | name–value pairs, up to 50 per object |
| Inheritance | inherited downwards, the strictest wins | not inherited |
| Not on | management groups | management groups |

Locks apply to the control plane only: `ReadOnly` on a storage account does not forbid writing blobs. A delete lock on one resource blocks deleting the whole group. Tag names are case-insensitive, values are case-sensitive.

## Template deployment modes

A model of the documented behaviour (not an Azure call):

```csharp
var existing = new Dictionary<string, string> { ["vnet"] = "v1", ["storage"] = "v1", ["manual-vm"] = "by hand" };
var template = new Dictionary<string, string> { ["vnet"] = "v1", ["storage"] = "v2", ["queue"] = "v1" };

Console.WriteLine($"incremental: {Deploy(existing, template, complete: false)}");
Console.WriteLine($"complete:    {Deploy(existing, template, complete: true)}");

static string Deploy(Dictionary<string, string> current, Dictionary<string, string> template, bool complete)
{
    var result = complete ? new Dictionary<string, string>() : new Dictionary<string, string>(current);
    foreach (var (name, version) in template) result[name] = version;
    return string.Join(", ", result.OrderBy(r => r.Key).Select(r => $"{r.Key}={r.Value}"));
}
```

```text
incremental: manual-vm=by hand, queue=v1, storage=v2, vnet=v1
complete:    queue=v1, storage=v2, vnet=v1
```

- **Incremental** (default): resources absent from the template are left alone.
- **Complete**: resources of the group that are absent from the template are deleted. Microsoft does not recommend this mode and offers deployment stacks for managed deletion.

Even in incremental mode a resource listed in the template is brought to the described state: properties changed by hand may be overwritten.

> ⚠️ Check: The behaviour of Resource Manager, locks and tags follows the documentation: it was not exercised on a real subscription.

## Related materials

- [Expert theory](expert.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Azure Resource Manager overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/overview)
- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Control plane and data plane](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/control-plane-and-data-plane)
- [Lock resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tag resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Deployment modes](https://learn.microsoft.com/en-us/azure/azure-resource-manager/templates/deployment-modes)
- [Shared responsibility](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [AWS to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)

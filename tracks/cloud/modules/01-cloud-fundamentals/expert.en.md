---
title: "01 · Cloud and Azure fundamentals: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 01 · Cloud and Azure fundamentals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Platform limits, equivalents in other providers and common mistakes.

## Throttling and retries

The management API limits request rates and answers `429` with a `Retry-After` header. The SDK retries by itself:

```csharp
const string subscriptionId = "11111111-1111-1111-1111-111111111111";
var attempts = 0;
var fake = new FakeAzure((request, n) =>
{
    attempts = n;
    var busy = FakeAzure.Json("""{"error":{"code":"TooManyRequests","message":"slow down"}}""",
        System.Net.HttpStatusCode.TooManyRequests);
    busy.Headers.Add("Retry-After", "1");
    return busy;
});
var options = new ArmClientOptions { Transport = new HttpClientTransport(fake) };
Console.WriteLine($"MaxRetries by default: {options.Retry.MaxRetries}");
var arm = new ArmClient(new FakeCredential(), subscriptionId, options);
try
{
    await arm.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId))
        .GetResourceGroups().GetAsync("demo");
}
catch (RequestFailedException e)
{
    Console.WriteLine($"status {e.Status}, code {e.ErrorCode}, attempts {attempts}");
}
```

```text
MaxRetries by default: 3
token requested for scope https://management.azure.com//.default
status 429, code TooManyRequests, attempts 4
```

One attempt plus the default retries, and only then an exception. A retry loop of your own on top multiplies the requests and makes the overload worse.

## AWS and Google Cloud equivalents

| Azure | AWS | Google Cloud |
|---|---|---|
| Subscription | Account | closest is a project |
| Management group | Organizations OU | closest is a folder |
| Resource group | AWS Resource Groups (different semantics) | no direct equivalent |
| Resource Manager and Bicep | CloudFormation, CDK | Deployment Manager |
| Microsoft Entra ID | IAM Identity Center, IAM | Cloud Identity |
| Azure Policy | AWS Config (and service control policies as guardrails) | Organization Policy Service |

The main difference: an Azure resource group is a container with a lifecycle whose deletion deletes the resources; AWS resource groups are queries over tags or stacks.

> ⚠️ Check: The mappings are approximate. The comparison tables used do not state an equivalence for project and folder.

## Organising subscriptions and groups

- Separate production from the rest at least by subscription: they need different permissions, quotas and budgets.
- Group resources by lifecycle: what is created and deleted together.
- Set tags such as `owner`, `env`, `cost-center` at creation and enforce them with policy.
- Quotas apply per subscription and region: check them before launch, not during an incident.
- Not every resource type can move between groups: design up front.

> ⚠️ Check: Quotas and resource moves depend on the resource type and subscription and were not checked.

## Interview questions

<details><summary>1. What stays yours even in SaaS?</summary>

Data, accounts, endpoints and access management.

→ [basics](basics.en.md#service-models-and-responsibility)

</details>

<details><summary>2. What happens when a resource group is deleted?</summary>

All its resources are deleted.

→ [basics](basics.en.md#the-resource-hierarchy)

</details>

<details><summary>3. Can a resource be in a different region than its group?</summary>

Yes.

→ [basics](basics.en.md#the-resource-hierarchy)

</details>

<details><summary>4. Zonal versus zone-redundant?</summary>

One zone versus spread across zones by the service.

→ [basics](basics.en.md#regions-and-availability-zones)

</details>

<details><summary>5. Does a region pair replicate your data?</summary>

No, only specific service features do.

→ [basics](basics.en.md#regions-and-availability-zones)

</details>

<details><summary>6. Why does repeating a create not duplicate resources?</summary>

It is a `PUT` to an identifier describing the state.

→ [advanced](advanced.en.md#resource-manager-is-a-rest-api)

</details>

<details><summary>7. Does `ReadOnly` forbid writing blobs?</summary>

No, that is the data plane.

→ [advanced](advanced.en.md#control-plane-and-data-plane)

</details>

<details><summary>8. Are tags inherited from the group?</summary>

No.

→ [advanced](advanced.en.md#locks-and-tags)

</details>

<details><summary>9. Why is complete mode dangerous?</summary>

It deletes whatever is not in the template.

→ [advanced](advanced.en.md#template-deployment-modes)

</details>

<details><summary>10. What to do about `429`?</summary>

Rely on SDK retries and `Retry-After`, lower the rate.

→ [expert](expert.en.md#throttling-and-retries)

</details>

<details><summary>11. The AWS equivalent of a subscription?</summary>

An account.

→ [expert](expert.en.md#aws-and-google-cloud-equivalents)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

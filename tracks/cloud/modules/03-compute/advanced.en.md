---
title: "03 · Compute: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Compute: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Configuration, deployment and scaling.

## Configuration from the environment

App Service application settings and container variables reach the process as environment variables. In .NET `__` in a name means nesting:

```csharp
File.WriteAllText("settings.json", """{ "Db": { "Host": "localhost", "PoolSize": 10 } }""");

// App settings of App Service and env vars of containers reach the app the same way.
Environment.SetEnvironmentVariable("Db__Host", "prod-db.internal");

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("settings.json")
    .AddEnvironmentVariables()
    .Build();

Console.WriteLine($"Host: {configuration["Db:Host"]}");
Console.WriteLine($"PoolSize: {configuration["Db:PoolSize"]}");
```

```text
Host: prod-db.internal
PoolSize: 10
```

The same image runs in every environment: only the environment differs. Do not put secrets into variables as plain text — use a [managed identity](../02-identity-and-access/basics.en.md) and a secret store.

## App Service deployment slots

Slots are available on Standard, Premium and Isolated tiers. A new version is deployed to `staging`, then swapped:

1. the target slot's settings are applied to the source, whose instances restart;
2. the platform waits for the restart and warms the instances up (by default a request to `/`, and any HTTP response counts);
3. routing is switched.

| Moves with the version | Stays with the slot |
|---|---|
| app settings and connection strings (unless slot-specific), runtime version, public certificates | domains, scale settings, managed identity, VNet integration, settings marked slot-specific |

Rollback is swapping the same slots again. Long-running work on recycled instances is abandoned.

> ⚠️ Check: Swaps and slot rules follow the documentation and were not performed.

## Scaling on load

By default Container Apps keep 0 to 10 replicas, and the HTTP rule targets 10 concurrent requests per replica. A simplified model of that calculation:

```csharp
const int target = 10, min = 0, max = 10; // concurrent requests per replica and the limits
foreach (var load in new[] { 0, 1, 25, 95, 400 })
{
    var replicas = Math.Clamp((int)Math.Ceiling(load / (double)target), min, max);
    Console.WriteLine($"{load,3} concurrent requests -> {replicas} replicas");
}
```

```text
  0 concurrent requests -> 0 replicas
  1 concurrent requests -> 1 replicas
 25 concurrent requests -> 3 replicas
 95 concurrent requests -> 10 replicas
400 concurrent requests -> 10 replicas
```

- Scaling to zero saves money, but the first request waits for a start.
- With ingress disabled and no custom rule, an app at zero can never start again.
- The replica count is a target, not a guarantee.

## Flapping

A constant load and two sets of thresholds (a model):

```csharp
Console.WriteLine($"narrow thresholds: {Simulate(outAbove: 70, inBelow: 60)}");
Console.WriteLine($"wide thresholds:   {Simulate(outAbove: 70, inBelow: 30)}");

static string Simulate(int outAbove, int inBelow)
{
    const int totalLoad = 150; // constant load, percent of one instance
    var instances = 2;
    var history = new List<int> { instances };
    for (var step = 0; step < 6; step++)
    {
        var cpu = totalLoad / instances;
        if (cpu > outAbove) instances++;
        else if (cpu < inBelow && instances > 1) instances--;
        history.Add(instances);
    }
    return string.Join(" ", history);
}
```

```text
narrow thresholds: 2 3 2 3 2 3 2
wide thresholds:   2 3 3 3 3 3 3
```

With a narrow gap, removing an instance immediately exceeds the upper threshold again. Use one metric for both rules and leave room between thresholds and between minimum and maximum. With several rules, scale-out happens if any is met, scale-in only when all are.

> ⚠️ Check: Real Azure autoscale can detect flapping and abort such a scale-in; the model does not.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Compute decision tree](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Virtual Machine Scale Sets](https://learn.microsoft.com/en-us/azure/virtual-machine-scale-sets/overview)
- [App Service plans](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans)
- [Deployment slots](https://learn.microsoft.com/en-us/azure/app-service/deploy-staging-slots)
- [Container Apps scaling](https://learn.microsoft.com/en-us/azure/container-apps/scale-app)
- [Azure Functions hosting](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
- [Autoscale best practices](https://learn.microsoft.com/en-us/azure/azure-monitor/autoscale/autoscale-best-practices)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)

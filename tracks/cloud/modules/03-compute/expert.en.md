---
title: "03 · Compute: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Compute: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Interruptions, serverless plans and choosing.

## Graceful shutdown

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Worker>();
builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(10));
var host = builder.Build();

await host.StartAsync();
await Task.Delay(100);
Console.WriteLine("platform asks to stop (scale-in, deployment, eviction)");
await host.StopAsync();
Console.WriteLine("process can exit");

sealed class Worker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var item = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            item++;
            Console.WriteLine($"item {item} started");
            await Task.Delay(300); // work in progress is not cancelled halfway
            Console.WriteLine($"item {item} finished");
        }
        Console.WriteLine("worker stopped taking new items");
    }
}
```

```text
item 1 started
platform asks to stop (scale-in, deployment, eviction)
item 1 finished
worker stopped taking new items
process can exit
```

On a stop signal the host cancels `stoppingToken` and waits for services no longer than `ShutdownTimeout`. The item in progress is finished here. Work longer than the time allowed must be repeatable: the message returns to the queue and another instance processes it.

## Spot VMs

Spot VMs use spare capacity at a lower price, with no SLA and eviction with 30 seconds' notice (events are best effort). The eviction policy is `Deallocate` (default; disks remain and are billed) or `Delete`. They suit batch processing, CI agents and other interruptible work with checkpoints.

## Azure Functions plans

| Plan | Default / maximum timeout | Note |
|---|---|---|
| Flex Consumption | 30 min / unbounded | the recommended serverless plan for new apps |
| Premium | 30 min / unbounded | pre-warmed instances |
| Dedicated (App Service) | 30 min / unbounded | unbounded needs Always On |
| Consumption | 5 / 10 min | legacy |

An HTTP function must respond within 230 seconds whatever the settings: long operations are made asynchronous (accept, return a status). More in the [serverless module](../08-serverless/overview.en.md).

## AWS and Google Cloud equivalents

| Azure | AWS | Google Cloud |
|---|---|---|
| Virtual Machines | EC2 | Compute Engine |
| Scale Sets | Auto Scaling | managed instance groups |
| App Service | Elastic Beanstalk | App Engine |
| Container Apps | Fargate, App Runner | Cloud Run |
| Functions | Lambda | Cloud Functions |
| AKS | EKS | GKE |

The mappings are approximate: scaling and billing models differ.

## Interview questions

<details><summary>1. You shut a VM down from the OS. Do you stop paying?</summary>

No, it must be deallocated.

→ [basics](basics.en.md#vm-power-states-and-billing)

</details>

<details><summary>2. What do apps in one plan share?</summary>

Machines and their scaling.

→ [basics](basics.en.md#the-app-service-plan)

</details>

<details><summary>3. App Service or Container Apps?</summary>

A web app without container specifics, or containers with event-driven scaling.

→ [basics](basics.en.md#the-spectrum-of-services)

</details>

<details><summary>4. How to set `Db:Host` by environment variable?</summary>

`Db__Host`.

→ [advanced](advanced.en.md#configuration-from-the-environment)

</details>

<details><summary>5. What does a swap not move?</summary>

Domains, scale settings, managed identity, slot settings.

→ [advanced](advanced.en.md#app-service-deployment-slots)

</details>

<details><summary>6. The price of scaling to zero?</summary>

Latency of the first request.

→ [advanced](advanced.en.md#scaling-on-load)

</details>

<details><summary>7. How to avoid flapping?</summary>

One metric and a gap between thresholds.

→ [advanced](advanced.en.md#flapping)

</details>

<details><summary>8. What about a task longer than the shutdown time?</summary>

Make it repeatable and requeue it.

→ [expert](expert.en.md#graceful-shutdown)

</details>

<details><summary>9. What suits Spot?</summary>

Interruptible work with checkpoints.

→ [expert](expert.en.md#spot-vms)

</details>

<details><summary>10. Why not keep a long operation in an HTTP function?</summary>

The response is limited to 230 seconds.

→ [expert](expert.en.md#azure-functions-plans)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

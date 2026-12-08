---
title: "09 · Containers in Azure: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Containers in Azure: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Rollout and application health.

## Container Apps revisions

Every change to the app's template (image, container settings, scale rules) creates a **revision**, an immutable snapshot. Configuration changes (secrets, ingress, traffic splitting) do not create one.

| Mode | Behaviour |
|---|---|
| Single (default) | traffic moves to the new revision; if the update fails it stays on the old one |
| Multiple | several active revisions, traffic split by percentage |

A model of a 90/10 split for a canary rollout:

```csharp
var weights = new (string Revision, int Percent)[] { ("app--v1", 90), ("app--v2", 10) };
var counts = weights.ToDictionary(w => w.Revision, _ => 0);
for (var request = 0; request < 1000; request++)
{
    var point = request % 100;
    var sum = 0;
    counts[weights.First(w => point < (sum += w.Percent)).Revision]++;
}
Console.WriteLine(string.Join(", ", counts.Select(c => $"{c.Key}: {c.Value}")));
```

```text
app--v1: 900, app--v2: 100
```

> ⚠️ Check: Revisions and traffic splitting were not exercised in Azure; real distribution is statistical, not strictly ordered.

## Health checks

```csharp
var port = Random.Shared.Next(20000, 40000);
var listener = new System.Net.HttpListener();
listener.Prefixes.Add($"http://127.0.0.1:{port}/");
listener.Start();
var ready = false;

var server = Task.Run(async () =>
{
    while (listener.IsListening)
    {
        var context = await listener.GetContextAsync();
        context.Response.StatusCode = context.Request.Url!.AbsolutePath switch
        {
            "/live" => 200,                    // the process works: do not restart it
            "/ready" => ready ? 200 : 503,     // may it receive traffic yet?
            _ => 404,
        };
        context.Response.Close();
    }
});

using var http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}/") };
async Task Probe(string label) => Console.WriteLine(
    $"{label}: live {(int)(await http.GetAsync("live")).StatusCode}, ready {(int)(await http.GetAsync("ready")).StatusCode}");

await Probe("warming up");
ready = true;
await Probe("started");
listener.Stop();
```

```text
warming up: live 200, ready 503
started: live 200, ready 200
```

- **Liveness** — is the process alive; failure leads to a restart. Do not check the database in it: its outage would restart all instances at once.
- **Readiness** — may traffic be sent; failure removes the instance from balancing.
- **Startup** — gives a slow application time before the other probes.

Both Container Apps and [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.en.md) support probes.

## Related materials

- [Expert theory](expert.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [Docker images and registries](../../../docker/modules/02-images-and-registries/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Publishing an image from CI](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [Registry SKUs](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus)
- [ACR Tasks](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-tasks-overview)
- [Container Apps revisions](https://learn.microsoft.com/en-us/azure/container-apps/revisions)
- [Container options comparison](https://learn.microsoft.com/en-us/azure/container-apps/compare-options)
- [AKS core concepts](https://learn.microsoft.com/en-us/azure/aks/core-aks-concepts)
- [AKS workload identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)

---
title: "13 · Reliability and disaster recovery: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Reliability and disaster recovery: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Replicas, backups and recovery strategies.

## Storage redundancy

| Option | Copies | Survives |
|---|---|---|
| LRS | one datacentre | a disk or server failure |
| ZRS | synchronously across zones | a zone failure |
| GRS | LRS plus asynchronously to a second region | loss of a region |
| GZRS | ZRS plus asynchronously to a second region | a zone and a region |

The secondary region is readable only with `RA-GRS` and `RA-GZRS`. The .NET client can retry a read against the secondary address:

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

```csharp
var fake = new FakeAzure((request, n) =>
{
    var host = request.RequestUri!.Host;
    Console.WriteLine($"request {n}: {request.Method} {host}");
    if (!host.Contains("-secondary")) return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
    var ok = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("stale but readable") };
    ok.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue("\"1\"");
    ok.Content.Headers.LastModified = DateTimeOffset.UnixEpoch;
    return ok;
});

var options = new BlobClientOptions
{
    Transport = new HttpClientTransport(fake),
    GeoRedundantSecondaryUri = new Uri("https://learn-secondary.blob.core.windows.net"),
};
options.Retry.Delay = TimeSpan.Zero;
options.Retry.MaxDelay = TimeSpan.Zero;

var blob = new BlobClient(new Uri("https://learn.blob.core.windows.net/reports/today.txt"), options);
var content = await blob.DownloadContentAsync();
Console.WriteLine($"got: {content.Value.Content}");
```

```text
request 1: GET learn.blob.core.windows.net
request 2: GET learn-secondary.blob.core.windows.net
got: stale but readable
```

A read from the secondary may return stale data. Writing there is impossible.

> ⚠️ Check: The client was answered by an in-process stub, not a storage account.

## Asynchrony and data loss

A model: a write every 10 seconds, a replica lag of 25 seconds, the primary region lost at second 103.

```csharp
// Asynchronous replication: the secondary lags behind the primary.
var writes = Enumerable.Range(1, 10).Select(i => (Id: i, At: i * 10)).ToArray(); // one write every 10 s
const int lag = 25;     // seconds
const int failure = 103; // the primary region is lost at this second

var acknowledged = writes.Where(w => w.At <= failure).ToArray();
var replicated = writes.Where(w => w.At + lag <= failure).ToArray();
Console.WriteLine($"acknowledged: {acknowledged.Length}, on the secondary: {replicated.Length}");
Console.WriteLine($"lost: {string.Join(", ", acknowledged.Except(replicated).Select(w => w.Id))}");
```

```text
acknowledged: 10, on the secondary: 7
lost: 8, 9, 10
```

The client was told about writes that the replica does not have. If that is unacceptable, you need synchronous replication (between zones); between regions, accept that RPO is above zero and reconcile after recovery.

## Backups

Replication repeats a mistaken `DELETE` instantly. Copies from the past protect you:

- **Azure SQL Database** backs up automatically: a full backup weekly, differentials every 12 or 24 hours, the log about every 10 minutes. Point-in-time restore covers 7 days by default (1–35); long-term retention goes up to 10 years and is enabled separately.
- **Azure Backup** keeps copies in a vault. Soft delete of removed backups is 14 days by default, configurable up to 180; **immutability** forbids changing or deleting recovery points.

## Cross-region strategies

| Strategy | What runs in the second region | RTO and cost |
|---|---|---|
| Backups only | nothing | hours to days, cheap |
| Cold standby | almost nothing, deployed on disaster | hours |
| Warm standby | a scaled-down copy | minutes |
| Active-active | a full copy taking traffic | seconds, expensive and complex |

Describe the second region with the same [code](../10-infrastructure-as-code/overview.en.md) as the first. For virtual machines Azure Site Recovery does replication and failover, including a test failover that does not affect replication.

> ⚠️ Check: The RTO magnitudes in the table are typical guides, not Azure guarantees.

## Related materials

- [Expert theory](expert.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Multi-region and DR](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [12 · Observability](../../modules/12-observability/overview.en.md)

## Sources

- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [Reliability metrics](https://learn.microsoft.com/en-us/azure/well-architected/reliability/metrics)
- [Disaster recovery](https://learn.microsoft.com/en-us/azure/well-architected/reliability/disaster-recovery)
- [Storage redundancy](https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy)
- [Azure Backup](https://learn.microsoft.com/en-us/azure/backup/backup-overview)
- [Backup soft delete](https://learn.microsoft.com/en-us/azure/backup/backup-azure-security-feature-cloud)
- [Azure SQL automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [Site Recovery](https://learn.microsoft.com/en-us/azure/site-recovery/site-recovery-overview)

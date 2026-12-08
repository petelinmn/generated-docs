---
title: "04 · Storage: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 04-storage
part: 1
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 04 · Storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Concurrency, access by link and the cost of keeping data.

## Optimistic concurrency

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("counters");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("visits.txt");
await blob.UploadAsync(BinaryData.FromString("10"), overwrite: true);

try { await blob.UploadAsync(BinaryData.FromString("0")); } // create only
catch (RequestFailedException e) { Console.WriteLine($"create again: {e.Status} {e.ErrorCode}"); }

var a = (await blob.DownloadContentAsync()).Value;
var b = (await blob.DownloadContentAsync()).Value;
await Write(a);
try { await Write(b); }
catch (RequestFailedException e) { Console.WriteLine($"second writer: {e.Status} {e.ErrorCode}"); }
Console.WriteLine((await blob.DownloadContentAsync()).Value.Content);

Task Write(BlobDownloadResult seen) => blob.UploadAsync(
    BinaryData.FromString((int.Parse(seen.Content.ToString()) + 1).ToString()),
    new BlobUploadOptions { Conditions = new BlobRequestConditions { IfMatch = seen.Details.ETag } });
```

```text
create again: 409 BlobAlreadyExists
second writer: 412 ConditionNotMet
11
```

Every blob version has an ETag. A write with `IfMatch` succeeds only if the blob has not changed since it was read; the loser re-reads and retries. Without the condition the second writer would silently overwrite the first.

## Blob leases

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("locks");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("leader.txt");
await blob.UploadAsync(BinaryData.FromString("free"), overwrite: true);

var lease = blob.GetBlobLeaseClient();
await lease.AcquireAsync(TimeSpan.FromSeconds(15));
try { await blob.UploadAsync(BinaryData.FromString("stolen"), overwrite: true); }
catch (RequestFailedException e) { Console.WriteLine($"without the lease: {e.Status} {e.ErrorCode}"); }
await lease.ReleaseAsync();
await blob.UploadAsync(BinaryData.FromString("taken"), overwrite: true);
Console.WriteLine("written after release");
```

```text
without the lease: 412 LeaseIdMissing
written after release
```

A lease is a write lock: while it holds, only the holder of the lease ID may change the blob. Short leases (15 to 60 seconds) must be renewed; infinite ones exist too. This is a way to elect a single runner of a background job.

## Shared access signatures

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("shared");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("invoice.txt");
await blob.UploadAsync(BinaryData.FromString("amount: 100"), overwrite: true);

var link = blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(5));
var guest = new BlobClient(link); // no account key, only the URL
Console.WriteLine((await guest.DownloadContentAsync()).Value.Content);

await Try("write with a read SAS", () => guest.UploadAsync(BinaryData.FromString("x"), overwrite: true));
await Try("expired SAS", () => new BlobClient(
    blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(-5))).DownloadContentAsync());
await Try("no SAS at all", () => new BlobClient(blob.Uri).DownloadContentAsync());

static async Task Try(string label, Func<Task> action)
{
    try { await action(); Console.WriteLine($"{label}: allowed"); }
    catch (RequestFailedException e) { Console.WriteLine($"{label}: {e.Status} {e.ErrorCode}"); }
}
```

```text
amount: 100
write with a read SAS: 403 AuthorizationPermissionMismatch
expired SAS: 403 AuthorizationFailure
no SAS at all: 403 AuthorizationFailure
```

A SAS is a signed URL: permissions, expiry and resource are in its parameters.

| Kind | Signed with | Note |
|---|---|---|
| User delegation SAS | a key obtained with Entra ID credentials | recommended by Microsoft |
| Service SAS | the account key | one service; can be tied to a stored access policy |
| Account SAS | the account key | several services, the broadest |

A SAS issued without a stored access policy cannot be revoked individually: keep it short-lived. Stored access policies exist only for service SAS, at most five per container. The emulator signs with the `devstoreaccount1` key — a well-known development key, not a secret.

> ⚠️ Check: User delegation SAS and stored access policies were not exercised; the real service's failure codes may differ from the emulator's.

## Access tiers

| Tier | Minimum retention | Note |
|---|---|---|
| Hot | none | costly storage, cheap access |
| Cool | 30 days | |
| Cold | 90 days | |
| Archive | 180 days | offline: readable only after rehydration, up to 15 hours |

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("cold");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("old-logs.txt");
await blob.UploadAsync(BinaryData.FromString("..."), overwrite: true);

await blob.SetAccessTierAsync(AccessTier.Archive);
Console.WriteLine($"tier: {(await blob.GetPropertiesAsync()).Value.AccessTier}");
try { await blob.DownloadContentAsync(); }
catch (RequestFailedException e) { Console.WriteLine($"read: {e.Status} {e.ErrorCode}"); }
```

```text
tier: Archive
read: 409 BlobArchived
```

Deleting, overwriting or moving earlier than the minimum is charged for the remaining days. The colder the tier, the cheaper to keep and the dearer to access.

## Related materials

- [Expert theory](expert.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Caching and CDN](../../../system-design/modules/03-caching/overview.en.md)
- [RabbitMQ queues and delivery](../../../rabbitmq/modules/03-queues-and-delivery/overview.en.md)

## Sources

- [Storage redundancy](https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy)
- [Access tiers](https://learn.microsoft.com/en-us/azure/storage/blobs/access-tiers-overview)
- [Shared access signatures](https://learn.microsoft.com/en-us/azure/storage/common/storage-sas-overview)
- [Queue Storage](https://learn.microsoft.com/en-us/azure/storage/queues/storage-queues-introduction)
- [Get Messages](https://learn.microsoft.com/en-us/rest/api/storageservices/get-messages)
- [Blob types](https://learn.microsoft.com/en-us/rest/api/storageservices/understanding-block-blobs--append-blobs--and-page-blobs)
- [Azurite](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite)
- [Entity group transactions](https://learn.microsoft.com/en-us/rest/api/storageservices/performing-entity-group-transactions)

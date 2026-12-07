---
title: "04 · Storage"
lang: en
track: cloud
kind: module
doc: overview
slug: 04-storage
part: 1
levels: [1, 2, 3, 4]
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 04 · Storage

🌐 [Русский](overview.ru.md) · **English**

> An Azure storage account bundles several stores: objects (Blob), queues, key-value tables and file shares.

## In short

All examples ran against Azurite, the official local emulator of Blob, Queue and Table. An emulator does not replace the service: the module shows a place where it behaves differently.

## Key ideas

- A blob is replaced as a whole; ETags or leases protect concurrent writes.
- A queue message is deleted only after processing, otherwise it comes back.
- A SAS grants limited access by link; plan revocation before you need it.
- The archive tier cannot be read without rehydration.
- Choose redundancy by the failure you must survive.

## Minimal example

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true");
var container = service.GetBlobContainerClient("reports");
await container.CreateIfNotExistsAsync();
await container.GetBlobClient("a.txt").UploadAsync(BinaryData.FromString("hello"), overwrite: true);
```

## When to use and when not

| Data | Store |
|---|---|
| Files, images, backups, static content | Blob |
| A simple task queue | Queue |
| Simple keyed records in bulk | Table (or Cosmos DB) |
| A shared drive over SMB or NFS | Azure Files |
| A VM's disk | Managed Disks |
| Relations, transactions, complex queries | a relational database |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | storage account, blobs, queues, tables |
| [2. Advanced theory](advanced.en.md) | concurrency, SAS, access tiers, redundancy |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 04-storage level 5` |
| 6. Tests | not created yet — `/learn cloud 04-storage level 6` |

## Related materials

- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Caching and CDN](../../../system-design/modules/03-caching/overview.en.md)
- [RabbitMQ queues and delivery](../../../rabbitmq/modules/03-queues-and-delivery/overview.en.md)
- [Cloud: databases](../06-databases/overview.en.md)
- [Cloud: messaging](../07-messaging/overview.en.md)
- [Cloud: reliability and disaster recovery](../13-reliability-and-disaster-recovery/overview.en.md)
- [Cloud: cost management](../15-cost-management/overview.en.md)

---
title: "04 · Storage: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 04-storage
part: 1
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 04 · Storage: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Durability, emulator differences and equivalents.

## Redundancy

| Option | Where copies are | Survives |
|---|---|---|
| LRS | one datacenter | drive, server, rack failure |
| ZRS | three or more zones | a zone failure, with reads and writes |
| GRS | LRS here + asynchronously LRS in another region | a region failure after failover |
| GZRS | ZRS here + asynchronously LRS in another region | zone and region failures |

- Only `RA-GRS` and `RA-GZRS` let you read the secondary region without failover.
- Cross-region replication is asynchronous: the latest writes may be lost in a disaster.
- Redundancy does not protect against your code deleting or corrupting data: copies follow. That needs soft delete, versioning and backups.
- The archive tier is not supported on ZRS and GZRS.

## The emulator is not the service

```csharp
var table = new TableClient("UseDevelopmentStorage=true", "batches");
await table.CreateIfNotExistsAsync();
var response = await table.SubmitTransactionAsync(
[
    new TableTransactionAction(TableTransactionActionType.Add, new TableEntity("alice", "1")),
    new TableTransactionAction(TableTransactionActionType.Add, new TableEntity("bob", "1")),
]);
Console.WriteLine($"Azurite accepted {response.Value.Count} entities from two partitions");
```

```text
Azurite accepted 2 entities from two partitions
```

The real Table service requires all entities of a transaction to belong to one partition, yet the emulator accepted this one. Tests against Azurite check your code, not the service's limits. Azurite also lacks Azure Files and Data Lake Gen2 and is unfit for load testing.

> ⚠️ Check: The single-partition requirement follows the Table service documentation; the request was not run against the real service.

## Operations and equivalents

- Give applications data roles and a managed identity; disable shared key access where possible.
- Public container access only deliberately.
- Lifecycle rules move old blobs to colder tiers and delete them automatically.
- Clients upload large files directly with a SAS, bypassing your server.

| Azure | AWS | Google Cloud |
|---|---|---|
| Blob Storage | S3 | Cloud Storage |
| Queue Storage | SQS | Cloud Tasks |
| Table Storage | DynamoDB (closest model) | Bigtable |
| Azure Files | EFS, FSx | Filestore |
| Managed Disks | EBS | Persistent Disk |

> ⚠️ Check: Lifecycle rules and disabling shared key were not checked; the mappings are approximate.

## Interview questions

<details><summary>1. Are there folders in Blob Storage?</summary>

No, they are name prefixes.

→ [basics](basics.en.md#blobs)

</details>

<details><summary>2. What if a message is not deleted?</summary>

It becomes visible again.

→ [basics](basics.en.md#queues)

</details>

<details><summary>3. What is a poison message?</summary>

One that fails every time; it is set aside.

→ [basics](basics.en.md#queues)

</details>

<details><summary>4. What determines table query speed?</summary>

Whether partition and row keys are given.

→ [basics](basics.en.md#tables)

</details>

<details><summary>5. How to avoid a lost concurrent write?</summary>

`IfMatch` with the ETag and a retry.

→ [advanced](advanced.en.md#optimistic-concurrency)

</details>

<details><summary>6. How to revoke a SAS?</summary>

A stored access policy, rotating the key, or waiting for expiry.

→ [advanced](advanced.en.md#shared-access-signatures)

</details>

<details><summary>7. Which SAS is recommended?</summary>

User delegation.

→ [advanced](advanced.en.md#shared-access-signatures)

</details>

<details><summary>8. Can an archived blob be read?</summary>

Only after rehydration.

→ [advanced](advanced.en.md#access-tiers)

</details>

<details><summary>9. Does GRS protect against accidental deletion?</summary>

No, the deletion replicates.

→ [expert](expert.en.md#redundancy)

</details>

<details><summary>10. Is cross-region replication synchronous?</summary>

No.

→ [expert](expert.en.md#redundancy)

</details>

<details><summary>11. Are emulator tests enough?</summary>

No, the service's limits may differ.

→ [expert](expert.en.md#the-emulator-is-not-the-service)

</details>


## Related materials

- [Quiz](quiz.en.md)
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

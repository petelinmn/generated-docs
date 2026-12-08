---
title: "04 · Storage: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 04-storage
part: 1
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 04 · Storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Run the emulator with `npm install azurite` and `npx azurite --inMemoryPersistence`. The connection string `UseDevelopmentStorage=true` points at it. Packages: `Azure.Storage.Blobs`, `Azure.Storage.Queues`, `Azure.Data.Tables`.

## Blobs

The `using` directives for all examples:

```csharp
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Queues;
using Azure.Storage.Sas;
```

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true"); // Azurite
var container = service.GetBlobContainerClient("reports");
await container.CreateIfNotExistsAsync();

var blob = container.GetBlobClient("2026/12/sales.csv");
await blob.UploadAsync(BinaryData.FromString("id,total\n1,100\n"), overwrite: true);
await blob.SetMetadataAsync(new Dictionary<string, string> { ["owner"] = "finance" });

var download = await blob.DownloadContentAsync();
Console.Write(download.Value.Content.ToString());
Console.WriteLine($"owner: {download.Value.Details.Metadata["owner"]}");

await foreach (var item in container.GetBlobsAsync(BlobTraits.None, BlobStates.None, "2026/", default))
    Console.WriteLine($"{item.Name}, {item.Properties.ContentLength} bytes");
```

```text
id,total
1,100
owner: finance
2026/12/sales.csv, 15 bytes
```

The hierarchy is account → container → blob. There are no folders: `2026/12/` is part of the name, and "directories" come from filtering by prefix.

| Blob type | For |
|---|---|
| Block | ordinary files; written in blocks, up to 50,000 |
| Append | append only: logs |
| Page | random access in 512-byte pages: disks |

The type is set at creation and cannot change.

## Queues

```csharp
var queue = new QueueClient("UseDevelopmentStorage=true", "jobs");
await queue.CreateIfNotExistsAsync();
await queue.SendMessageAsync("resize-image-17");

var first = (await queue.ReceiveMessageAsync(visibilityTimeout: TimeSpan.FromSeconds(1))).Value;
Console.WriteLine($"received {first.MessageText}, attempt {first.DequeueCount}");
Console.WriteLine($"others see nothing: {(await queue.ReceiveMessageAsync()).Value is null}");

await Task.Delay(1500); // the worker "crashed" and never deleted the message
var again = (await queue.ReceiveMessageAsync()).Value;
Console.WriteLine($"received {again.MessageText}, attempt {again.DequeueCount}");

try { await queue.DeleteMessageAsync(first.MessageId, first.PopReceipt); }
catch (RequestFailedException e) { Console.WriteLine($"old receipt: {e.Status} {e.ErrorCode}"); }
await queue.DeleteMessageAsync(again.MessageId, again.PopReceipt);

try { await queue.SendMessageAsync(new string('x', 70_000)); }
catch (RequestFailedException e) { Console.WriteLine($"70 000 characters: {e.Status} {e.ErrorCode}"); }
```

```text
received resize-image-17, attempt 1
others see nothing: True
received resize-image-17, attempt 2
old receipt: 400 PopReceiptMismatch
70 000 characters: 413 RequestBodyTooLarge
```

Receiving does not delete a message, it hides it for the visibility timeout (30 seconds by default). If the worker does not delete it in time, it reappears with a higher `DequeueCount` — so processing must be idempotent, and after several failures the message is moved to a separate poison queue. A message is up to 64 KiB and lives 7 days by default.

## Tables

```csharp
var table = new TableClient("UseDevelopmentStorage=true", "orders");
await table.CreateIfNotExistsAsync();
foreach (var (customer, order, total) in new[] { ("alice", "002", 20), ("alice", "001", 10), ("bob", "001", 5) })
    await table.UpsertEntityAsync(new TableEntity(customer, order) { ["Total"] = total });

await foreach (var entity in table.QueryAsync<TableEntity>("PartitionKey eq 'alice'"))
    Console.WriteLine($"{entity.RowKey}: {entity["Total"]}");

try { await table.AddEntityAsync(new TableEntity("bob", "001")); }
catch (RequestFailedException e) { Console.WriteLine($"duplicate key: {e.Status} {e.ErrorCode}"); }
```

```text
001: 10
002: 20
duplicate key: 409 EntityAlreadyExists
```

A record's key is the pair `PartitionKey` and `RowKey`. Rows of a partition are stored together and sorted by `RowKey`, which is why `001`, inserted second, came out first. Fast queries give both keys or at least the partition; filtering by an ordinary property scans.

## Related materials

- [Advanced theory](advanced.en.md)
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

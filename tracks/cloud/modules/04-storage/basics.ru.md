---
title: "04 · Хранилище: базовая теория"
lang: ru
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

# 04 · Хранилище: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запустите эмулятор командами `npm install azurite` и `npx azurite --inMemoryPersistence`. На него указывает строка подключения `UseDevelopmentStorage=true`. Пакеты: `Azure.Storage.Blobs`, `Azure.Storage.Queues`, `Azure.Data.Tables`.

## Блобы

Директивы `using` для всех примеров:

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

Иерархия «учётная запись → контейнер → блоб». Папок нет: `2026/12/` — часть имени, а «каталоги» получаются фильтром по префиксу.

| Тип блоба | Для чего |
|---|---|
| Block | обычные файлы; пишется блоками, до 50 000 блоков |
| Append | только дописывание: журналы |
| Page | случайный доступ страницами по 512 байт: диски |

Тип задаётся при создании и не меняется.

## Очереди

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

Получение не удаляет сообщение, а скрывает его на время видимости (по умолчанию 30 секунд). Если обработчик не удалил его вовремя, оно появится снова с большим `DequeueCount` — поэтому обработка должна быть идемпотентной, а после нескольких неудач сообщение перекладывают в отдельную «ядовитую» очередь. Размер сообщения — до 64 КиБ, срок жизни по умолчанию — 7 дней.

## Таблицы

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

Ключ записи — пара `PartitionKey` и `RowKey`. Строки одной партиции хранятся вместе и отсортированы по `RowKey`, поэтому вставленная второй `001` вышла первой. Быстрые запросы задают оба ключа или хотя бы партицию; фильтр по обычному свойству сканирует данные.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Кэширование и CDN](../../../system-design/modules/03-caching/overview.ru.md)
- [Очереди и доставка в RabbitMQ](../../../rabbitmq/modules/03-queues-and-delivery/overview.ru.md)

## Источники

- [Storage redundancy](https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy)
- [Access tiers](https://learn.microsoft.com/en-us/azure/storage/blobs/access-tiers-overview)
- [Shared access signatures](https://learn.microsoft.com/en-us/azure/storage/common/storage-sas-overview)
- [Queue Storage](https://learn.microsoft.com/en-us/azure/storage/queues/storage-queues-introduction)
- [Get Messages](https://learn.microsoft.com/en-us/rest/api/storageservices/get-messages)
- [Blob types](https://learn.microsoft.com/en-us/rest/api/storageservices/understanding-block-blobs--append-blobs--and-page-blobs)
- [Azurite](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite)
- [Entity group transactions](https://learn.microsoft.com/en-us/rest/api/storageservices/performing-entity-group-transactions)

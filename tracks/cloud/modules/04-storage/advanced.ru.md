---
title: "04 · Хранилище: продвинутая теория"
lang: ru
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

# 04 · Хранилище: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Оптимистичная конкуренция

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

Каждая версия блоба имеет ETag. Запись с `IfMatch` проходит, только если блоб не изменился с момента чтения; проигравший перечитывает и повторяет. Без условия второй писатель молча затёр бы первого.

## Аренда блоба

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

Lease — это блокировка на запись: пока она действует, изменить блоб может только тот, кто предъявит идентификатор аренды. Короткие аренды (от 15 до 60 секунд) нужно продлевать; бывают и бессрочные. Так выбирают единственного исполнителя фоновой задачи.

## Shared access signature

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

SAS — это подписанный URL: права, срок и ресурс зашиты в параметрах.

| Вид | Чем подписан | Замечание |
|---|---|---|
| User delegation SAS | ключом, полученным по учётным данным Entra ID | рекомендуется Microsoft |
| Service SAS | ключом учётной записи | один сервис; можно привязать к stored access policy |
| Account SAS | ключом учётной записи | несколько сервисов, самый широкий |

Выданную SAS без stored access policy нельзя отозвать по отдельности: делайте срок коротким. Stored access policy есть только для service SAS, не более пяти на контейнер. Эмулятор подписывает ключом `devstoreaccount1` — это общеизвестный ключ разработки, а не секрет.

> ⚠️ Проверить: 

## Уровни доступа

| Уровень | Минимальный срок хранения | Особенность |
|---|---|---|
| Hot | нет | дорогое хранение, дешёвый доступ |
| Cool | 30 дней | |
| Cold | 90 дней | |
| Archive | 180 дней | офлайн: чтение только после регидратации, до 15 часов |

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

Удаление, перезапись или перенос раньше минимального срока оплачивается как за оставшиеся дни. Чем холоднее уровень, тем дешевле хранить и дороже обращаться.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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

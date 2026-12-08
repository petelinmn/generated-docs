---
title: "17 · Мультиоблако и миграция: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 17 · Мультиоблако и миграция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Переносимость

Переносимость даётся слоями: контейнеры и Kubernetes, стандартные протоколы (PostgreSQL, AMQP, OpenTelemetry, OIDC), инфраструктура как код. В коде — узкий интерфейс на **вашу потребность**, а не обёртка над всем SDK.

Директивы `using`:

```csharp
using System.Security.Cryptography;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
```

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true"); // the Azurite emulator
var container = service.GetBlobContainerClient("port-demo");
await container.DeleteIfExistsAsync();
await container.CreateAsync();

foreach (IDocumentStore store in new IDocumentStore[] { new MemoryStore(), new BlobStore(container) })
{
    // The same contract is checked against every implementation.
    var first = await store.TryCreate("a.txt", "one");
    var second = await store.TryCreate("a.txt", "two");
    Console.WriteLine($"{store.GetType().Name,-11} first={first} second={second} content={await store.Read("a.txt")}");
}
await container.DeleteAsync();

interface IDocumentStore
{
    Task<bool> TryCreate(string name, string content); // false if it already exists
    Task<string> Read(string name);
}

class MemoryStore : IDocumentStore
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _items = new();
    public Task<bool> TryCreate(string name, string content) => Task.FromResult(_items.TryAdd(name, content));
    public Task<string> Read(string name) => Task.FromResult(_items[name]);
}

class BlobStore(BlobContainerClient container) : IDocumentStore
{
    public async Task<bool> TryCreate(string name, string content)
    {
        var options = new BlobUploadOptions { Conditions = new BlobRequestConditions { IfNoneMatch = ETag.All } };
        try { await container.GetBlobClient(name).UploadAsync(BinaryData.FromString(content), options); return true; }
        catch (RequestFailedException e) when (e.Status == 409) { return false; }
    }

    public async Task<string> Read(string name) =>
        (await container.GetBlobClient(name).DownloadContentAsync()).Value.Content.ToString();
}
```

```text
MemoryStore first=True second=False content=one
BlobStore   first=True second=False content=one
```

Один и тот же контракт проверяется на каждой реализации: именно тест, а не интерфейс, доказывает переносимость. Здесь «создать, если нет» на Blob Storage потребовало условного заголовка; у другого поставщика будет свой механизм — или не будет вовсе.

> ⚠️ Проверить: 

## Перенос данных

Пока копируется основной объём, старая система продолжает писать. Поэтому: массовая копия, затем синхронизация изменений, остановка записи, последняя сверка, переключение.

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true");
var source = service.GetBlobContainerClient("old-data");
var target = service.GetBlobContainerClient("new-data");
foreach (var c in new[] { source, target }) { await c.DeleteIfExistsAsync(); await c.CreateAsync(); }
foreach (var i in Enumerable.Range(1, 3))
    await source.GetBlobClient($"order-{i}.json").UploadAsync(BinaryData.FromString($"{{\"id\":{i}}}"));

await Copy();
await Report("after the bulk copy");

// The old system keeps working while we copy.
await source.GetBlobClient("order-2.json").UploadAsync(BinaryData.FromString("{\"id\":2,\"paid\":true}"), overwrite: true);
await source.GetBlobClient("order-4.json").UploadAsync(BinaryData.FromString("{\"id\":4}"));
await Report("a while later");

await Copy();
await Report("after the final sync");
foreach (var c in new[] { source, target }) await c.DeleteAsync();

async Task Copy()
{
    await foreach (var item in source.GetBlobsAsync())
    {
        var data = (await source.GetBlobClient(item.Name).DownloadContentAsync()).Value.Content;
        await target.GetBlobClient(item.Name).UploadAsync(data, overwrite: true);
    }
}

async Task<Dictionary<string, string>> Hashes(BlobContainerClient c)
{
    var result = new Dictionary<string, string>();
    await foreach (var item in c.GetBlobsAsync())
    {
        var data = (await c.GetBlobClient(item.Name).DownloadContentAsync()).Value.Content;
        result[item.Name] = Convert.ToHexString(SHA256.HashData(data.ToArray()));
    }
    return result;
}

async Task Report(string when)
{
    var (a, b) = (await Hashes(source), await Hashes(target));
    var different = a.Where(p => b.GetValueOrDefault(p.Key) != p.Value).Select(p => p.Key).Order().ToArray();
    Console.WriteLine($"{when}: {a.Count} in source, {b.Count} in target, differ: {(different.Length == 0 ? "none" : string.Join(", ", different))}");
}
```

```text
after the bulk copy: 3 in source, 3 in target, differ: none
a while later: 4 in source, 3 in target, differ: order-2.json, order-4.json
after the final sync: 4 in source, 4 in target, differ: none
```

Количество объектов совпало бы и при расхождении содержимого — сверяйте контрольные суммы или данные. Эта модель не замечает удалений в источнике: их надо учитывать отдельно.

## Переключение и откат

- Заранее снизить TTL DNS, подготовить мониторинг и критерии успеха.
- Определить точку невозврата: после записи новых данных в новую систему откат требует обратной синхронизации.
- Переносить волнами, начиная с некритичного приложения без жёстких зависимостей.
- Зависимости переносить вместе: частые запросы между облаками стоят задержки и трафика.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [09 · Контейнеры](../../modules/09-containers/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Стратегии деплоя](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Select a migration strategy](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/plan/select-cloud-migration-strategy)
- [Azure Catalyst](https://azure.microsoft.com/en-us/products/catalyst)
- [Azure Migrate documentation](https://learn.microsoft.com/en-us/azure/migrate/migrate-services-overview)
- [Database Migration Service](https://learn.microsoft.com/en-us/azure/dms/dms-overview)
- [AWS to Azure](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)
- [AzCopy](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azcopy-v10)

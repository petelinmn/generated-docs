---
title: "Упражнения: 04 · Хранилище"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 04-storage
part: 1
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 04 · Хранилище

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Идемпотентное создание

**Задача:** создайте блоб «только если его нет» дважды и выведите, кто победил.

**Ожидаемый результат:** `created`, затем `already exists`.

<details><summary>Подсказка</summary>

Загрузка без `overwrite`.

</details>

<details><summary>Решение</summary>

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("ex1");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("order-1.json");
await blob.DeleteIfExistsAsync();
for (var i = 0; i < 2; i++)
{
    try { await blob.UploadAsync(BinaryData.FromString("{}")); Console.WriteLine("created"); }
    catch (RequestFailedException e) when (e.Status == 409) { Console.WriteLine("already exists"); }
}
```

```text
created
already exists
```

</details>

## 2. Ядовитое сообщение

**Задача:** после трёх неудачных попыток переложите сообщение в очередь `poison`.

**Ожидаемый результат:** три неудачные попытки, затем `poison: broken`.

<details><summary>Подсказка</summary>

Смотрите `DequeueCount`.

</details>

<details><summary>Решение</summary>

```csharp
var work = new QueueClient("UseDevelopmentStorage=true", "ex2-work");
var poison = new QueueClient("UseDevelopmentStorage=true", "ex2-poison");
await work.CreateIfNotExistsAsync();
await poison.CreateIfNotExistsAsync();
await work.ClearMessagesAsync();
await poison.ClearMessagesAsync();
await work.SendMessageAsync("broken");

while (true)
{
    var message = (await work.ReceiveMessageAsync(TimeSpan.FromSeconds(1))).Value;
    if (message is null) { await Task.Delay(300); continue; }
    Console.WriteLine($"attempt {message.DequeueCount} failed");
    if (message.DequeueCount >= 3)
    {
        await poison.SendMessageAsync(message.MessageText);
        await work.DeleteMessageAsync(message.MessageId, message.PopReceipt);
        break;
    }
}
Console.WriteLine($"poison: {(await poison.PeekMessageAsync()).Value.MessageText}");
```

```text
attempt 1 failed
attempt 2 failed
attempt 3 failed
poison: broken
```

</details>

## 3. Счётчик без потерь

**Задача:** пять параллельных увеличений блоба с `IfMatch` и повторами.

**Ожидаемый результат:** `5`.

<details><summary>Подсказка</summary>

Повторяйте весь цикл «прочитать — записать».

</details>

<details><summary>Решение</summary>

```csharp
var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("ex3");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("counter");
await blob.UploadAsync(BinaryData.FromString("0"), overwrite: true);

await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Increment()));
Console.WriteLine((await blob.DownloadContentAsync()).Value.Content);

async Task Increment()
{
    while (true)
    {
        var seen = (await blob.DownloadContentAsync()).Value;
        try
        {
            await blob.UploadAsync(BinaryData.FromString((int.Parse(seen.Content.ToString()) + 1).ToString()),
                new BlobUploadOptions { Conditions = new BlobRequestConditions { IfMatch = seen.Details.ETag } });
            return;
        }
        catch (RequestFailedException e) when (e.Status == 412) { }
    }
}
```

```text
5
```

</details>

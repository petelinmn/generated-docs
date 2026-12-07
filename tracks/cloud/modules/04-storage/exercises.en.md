---
title: "Exercises: 04 · Storage"
lang: en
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

# Exercises: 04 · Storage

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Idempotent creation

**Task:** create a blob "only if absent" twice and print who won.

**Expected result:** `created`, then `already exists`.

<details><summary>Hint</summary>

Upload without `overwrite`.

</details>

<details><summary>Solution</summary>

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

## 2. A poison message

**Task:** after three failed attempts move the message to a `poison` queue.

**Expected result:** three failed attempts, then `poison: broken`.

<details><summary>Hint</summary>

Look at `DequeueCount`.

</details>

<details><summary>Solution</summary>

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

## 3. A counter without losses

**Task:** five parallel increments of a blob with `IfMatch` and retries.

**Expected result:** `5`.

<details><summary>Hint</summary>

Retry the whole read-then-write.

</details>

<details><summary>Solution</summary>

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

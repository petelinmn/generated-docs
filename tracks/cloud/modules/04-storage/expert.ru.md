---
title: "04 · Хранилище: экспертная теория"
lang: ru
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

# 04 · Хранилище: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Избыточность

| Вариант | Где копии | Переживает |
|---|---|---|
| LRS | один датацентр | отказ диска, сервера, стойки |
| ZRS | три и более зоны | отказ зоны, с чтением и записью |
| GRS | LRS здесь + асинхронно LRS в другом регионе | отказ региона после failover |
| GZRS | ZRS здесь + асинхронно LRS в другом регионе | отказ зоны и региона |

- Читать из второго региона без failover позволяют только `RA-GRS` и `RA-GZRS`.
- Репликация между регионами асинхронна: при аварии последние записи могут потеряться.
- Избыточность не защищает от удаления и порчи данных вашим кодом: копии повторят их. Для этого нужны soft delete, версии и резервные копии.
- Архивный уровень не поддерживается на ZRS и GZRS.

## Эмулятор не равен сервису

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

Настоящий Table service требует, чтобы все сущности транзакции были из одной партиции, а эмулятор эту транзакцию принял. Тесты на Azurite проверяют ваш код, но не ограничения сервиса. Кроме того, Azurite не поддерживает Azure Files и Data Lake Gen2 и не годится для нагрузочных проверок.

> ⚠️ Проверить: 

## Эксплуатация и соответствия

- Доступ приложениям давайте ролями данных и managed identity; доступ по общему ключу по возможности отключайте.
- Публичный доступ к контейнерам — только осознанно.
- Правила жизненного цикла сами переводят старые блобы в холодные уровни и удаляют их.
- Большие файлы клиент загружает напрямую по SAS, минуя ваш сервер.

| Azure | AWS | Google Cloud |
|---|---|---|
| Blob Storage | S3 | Cloud Storage |
| Queue Storage | SQS | Cloud Tasks |
| Table Storage | DynamoDB (ближайший по модели) | Bigtable |
| Azure Files | EFS, FSx | Filestore |
| Managed Disks | EBS | Persistent Disk |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Есть ли в Blob Storage папки?</summary>

Нет, это префиксы имён.

→ [основы](basics.ru.md#блобы)

</details>

<details><summary>2. Что будет, если не удалить сообщение?</summary>

Оно снова станет видимым.

→ [основы](basics.ru.md#очереди)

</details>

<details><summary>3. Что такое ядовитое сообщение?</summary>

То, что падает при каждой обработке; его откладывают отдельно.

→ [основы](basics.ru.md#очереди)

</details>

<details><summary>4. От чего зависит скорость запроса к таблице?</summary>

От того, заданы ли ключи партиции и строки.

→ [основы](basics.ru.md#таблицы)

</details>

<details><summary>5. Как не потерять параллельную запись?</summary>

Условие `IfMatch` с ETag и повтор.

→ [продвинутая](advanced.ru.md#оптимистичная-конкуренция)

</details>

<details><summary>6. Как отозвать SAS?</summary>

Stored access policy, смена ключа или дождаться срока.

→ [продвинутая](advanced.ru.md#shared-access-signature)

</details>

<details><summary>7. Какую SAS рекомендуют?</summary>

User delegation.

→ [продвинутая](advanced.ru.md#shared-access-signature)

</details>

<details><summary>8. Можно ли читать архивный блоб?</summary>

Только после регидратации.

→ [продвинутая](advanced.ru.md#уровни-доступа)

</details>

<details><summary>9. Защищает ли GRS от случайного удаления?</summary>

Нет, удаление реплицируется.

→ [эксперт](expert.ru.md#избыточность)

</details>

<details><summary>10. Синхронна ли репликация между регионами?</summary>

Нет.

→ [эксперт](expert.ru.md#избыточность)

</details>

<details><summary>11. Достаточно ли тестов на эмуляторе?</summary>

Нет, ограничения сервиса могут отличаться.

→ [эксперт](expert.ru.md#эмулятор-не-равен-сервису)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

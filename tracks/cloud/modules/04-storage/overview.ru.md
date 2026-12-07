---
title: "04 · Хранилище"
lang: ru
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

# 04 · Хранилище

🌐 **Русский** · [English](overview.en.md)

> Учётная запись хранения Azure объединяет несколько хранилищ: объекты (Blob), очереди, таблицы «ключ — значение» и файловые ресурсы.

## Коротко

Все примеры выполнены против Azurite — официального локального эмулятора Blob, Queue и Table. Эмулятор не заменяет сервис: в модуле показано место, где он ведёт себя иначе.

## Ключевые идеи

- Блоб заменяется целиком; параллельные записи защищают ETag или lease.
- Сообщение очереди удаляется только после обработки, иначе вернётся.
- SAS даёт ограниченный доступ по ссылке; её нельзя «забрать» без плана отзыва.
- Архивный уровень нельзя читать без регидратации.
- Избыточность выбирают по тому, какой отказ нужно пережить.

## Минимальный пример

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true");
var container = service.GetBlobContainerClient("reports");
await container.CreateIfNotExistsAsync();
await container.GetBlobClient("a.txt").UploadAsync(BinaryData.FromString("hello"), overwrite: true);
```

## Когда использовать и когда нет

| Данные | Хранилище |
|---|---|
| Файлы, изображения, бэкапы, статика | Blob |
| Простая очередь задач | Queue |
| Простые записи по ключу в большом объёме | Table (или Cosmos DB) |
| Общий диск по SMB или NFS | Azure Files |
| Диск виртуальной машины | Managed Disks |
| Связи, транзакции, сложные запросы | реляционная база |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | учётная запись, блобы, очереди, таблицы |
| [2. Продвинутая теория](advanced.ru.md) | параллельный доступ, SAS, уровни доступа, избыточность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 04-storage level 5` |
| 6. Тесты | пока не создан — `/learn cloud 04-storage level 6` |

## Связанные материалы

- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Кэширование и CDN](../../../system-design/modules/03-caching/overview.ru.md)
- [Очереди и доставка в RabbitMQ](../../../rabbitmq/modules/03-queues-and-delivery/overview.ru.md)
- [Облака: базы данных](../06-databases/overview.ru.md)
- [Облака: обмен сообщениями](../07-messaging/overview.ru.md)
- [Облака: надёжность и восстановление](../13-reliability-and-disaster-recovery/overview.ru.md)
- [Облака: стоимость](../15-cost-management/overview.ru.md)

---
title: "14 · Безопасность: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 14 · Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## SAS: доступ по ссылке

**Shared access signature** — подписанная ссылка с правами, областью и сроком. Проверим на эмуляторе.

Директивы `using`:

```csharp
using System.Security.Cryptography;
using System.Text;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
```

```csharp
var service = new BlobServiceClient("UseDevelopmentStorage=true"); // the Azurite emulator
var container = service.GetBlobContainerClient("sas-demo");
await container.CreateIfNotExistsAsync();
var blob = container.GetBlobClient("report.txt");
await blob.UploadAsync(BinaryData.FromString("q3 report"), overwrite: true);

// A link that can only read this one blob, for five minutes.
var link = blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(5));
var holder = new BlobClient(link); // the holder has the link and nothing else

Console.WriteLine($"read: {(await holder.DownloadContentAsync()).Value.Content}");
await Try("overwrite", () => holder.UploadAsync(BinaryData.FromString("changed"), overwrite: true));
await Try("delete", () => holder.DeleteAsync());
await Try("another blob", () => new BlobClient(new UriBuilder(link) { Path = "/devstoreaccount1/sas-demo/other.txt" }.Uri).DownloadContentAsync());
var expired = blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(-1));
await Try("expired link", () => new BlobClient(expired).DownloadContentAsync());

await container.DeleteAsync();

static async Task Try(string what, Func<Task> action)
{
    try { await action(); Console.WriteLine($"{what}: allowed"); }
    catch (RequestFailedException e) { Console.WriteLine($"{what}: {e.Status}"); }
}
```

```text
read: q3 report
overwrite: 403
delete: 403
another blob: 403
expired link: 403
```

Ссылка делает ровно то, что в ней записано. Но проверить, кто ею пользуется, нельзя: это «предъявительский» ключ. Эмулятор подписывает ключом учётной записи; в Azure Microsoft советует **user delegation SAS** (подписана через Entra ID), короткий срок, только HTTPS и минимум прав. Одиночную ссылку на ключе учётной записи не отозвать иначе как сменой ключа.

> ⚠️ Проверить: 

## Шифрование

- **At rest** включено по умолчанию с ключами платформы; по желанию — **ключи клиента** (CMK) в Key Vault или Managed HSM.
- **In transit** — TLS 1.2 и новее.
- Внутри применяется **конвертное шифрование**: данные шифрует ключ данных (DEK, AES-256), а его самого — ключ шифрования ключей (KEK), который не покидает хранилище.

Модель этой схемы:

```csharp
using var kek = RSA.Create(3072); // stays in the vault in the real service
var dek = RandomNumberGenerator.GetBytes(32);
var nonce = RandomNumberGenerator.GetBytes(12);
var plain = Encoding.UTF8.GetBytes("card ending 4242");
var cipher = new byte[plain.Length];
var tag = new byte[16];
using (var aes = new AesGcm(dek, 16)) aes.Encrypt(nonce, plain, cipher, tag);
var wrapped = kek.Encrypt(dek, RSAEncryptionPadding.OaepSHA256); // stored next to the data
CryptographicOperations.ZeroMemory(dek);

Console.WriteLine($"read with the KEK: {Read(kek)}");

// Rotating the KEK re-wraps the small key; the data is not re-encrypted.
using var newKek = RSA.Create(3072);
wrapped = newKek.Encrypt(kek.Decrypt(wrapped, RSAEncryptionPadding.OaepSHA256), RSAEncryptionPadding.OaepSHA256);
Console.WriteLine($"after rotation:    {Read(newKek)}");

try { Read(kek); }
catch (CryptographicException) { Console.WriteLine("old KEK:           cannot unwrap the data key"); }

string Read(RSA key)
{
    var unwrapped = key.Decrypt(wrapped, RSAEncryptionPadding.OaepSHA256);
    var output = new byte[cipher.Length];
    using var aes = new AesGcm(unwrapped, 16);
    aes.Decrypt(nonce, cipher, tag, output);
    return Encoding.UTF8.GetString(output);
}
```

```text
read with the KEK: card ending 4242
after rotation:    card ending 4242
old KEK:           cannot unwrap the data key
```

Отключение KEK делает данные недоступными — это и защита, и способ потерять всё по ошибке. Отзыв не мгновенен: сервисы кэшируют ключи данных.

## Defender for Cloud

Оценивает настройки и защищает нагрузки. **Foundational CSPM** бесплатен: рекомендации, secure score, инвентаризация, Microsoft cloud security benchmark, в том числе для AWS и GCP. Платный **Defender CSPM** добавляет анализ путей атаки, сканирование уязвимостей и секретов без агентов, соответствие стандартам. Планы защиты нагрузок (серверы, хранилище, базы) включаются и оплачиваются отдельно по ресурсам.

Secure score — это список работы, а не цель сама по себе: сначала то, что доступно из интернета и ведёт к данным.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [05 · Сети](../../modules/05-networking/overview.ru.md)
- [11 · Секреты и конфигурация](../../modules/11-secrets-and-configuration/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [Безопасность пайплайна](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [Shared responsibility](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [Security design principles](https://learn.microsoft.com/en-us/azure/well-architected/security/principles)
- [Private endpoint](https://learn.microsoft.com/en-us/azure/private-link/private-endpoint-overview)
- [Service endpoints](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-service-endpoints-overview)
- [Encryption at rest](https://learn.microsoft.com/en-us/azure/security/fundamentals/encryption-atrest)
- [Encryption overview](https://learn.microsoft.com/en-us/azure/security/fundamentals/encryption-overview)
- [Cloud security posture management](https://learn.microsoft.com/en-us/azure/defender-for-cloud/concept-cloud-security-posture-management)
- [Web Application Firewall](https://learn.microsoft.com/en-us/azure/web-application-firewall/overview)
- [DDoS Protection](https://learn.microsoft.com/en-us/azure/ddos-protection/ddos-protection-overview)
- [Shared access signatures](https://learn.microsoft.com/en-us/azure/storage/common/storage-sas-overview)

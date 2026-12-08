---
title: "14 · Security: advanced"
lang: en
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

# 14 · Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Link-based access, encryption and posture assessment.

## SAS: access by link

A **shared access signature** is a signed link carrying permissions, scope and expiry. Let us check it against the emulator.

The `using` directives:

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

The link does exactly what it says. But you cannot check who is using it: it is a bearer key. The emulator signs with the account key; in Azure Microsoft advises a **user delegation SAS** (signed through Entra ID), a short lifetime, HTTPS only and minimal permissions. An ad hoc link signed with the account key can only be revoked by rotating the key.

> ⚠️ Check: Checked on Azurite, not on an Azure storage account. A user delegation SAS was not run.

## Encryption

- **At rest** it is on by default with platform keys; optionally **customer-managed keys** (CMK) in Key Vault or Managed HSM.
- **In transit**, TLS 1.2 or later.
- Internally it is **envelope encryption**: a data encryption key (DEK, AES-256) encrypts the data, and a key encryption key (KEK) that never leaves the vault encrypts the DEK.

A model of the scheme:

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

Disabling the KEK makes the data inaccessible — both a protection and a way to lose everything by mistake. Revocation is not instant: services cache data keys.

## Defender for Cloud

It assesses settings and protects workloads. **Foundational CSPM** is free: recommendations, secure score, inventory, the Microsoft cloud security benchmark, including for AWS and GCP. The paid **Defender CSPM** adds attack path analysis, agentless vulnerability and secret scanning, and compliance assessments. Workload protection plans (servers, storage, databases) are enabled and billed separately per resource.

Secure score is a to-do list, not a goal in itself: start with what is reachable from the internet and leads to data.

> ⚠️ Check: Defender for Cloud was not run.

## Related materials

- [Expert theory](expert.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [05 · Networking](../../modules/05-networking/overview.en.md)
- [11 · Secrets and configuration](../../modules/11-secrets-and-configuration/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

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

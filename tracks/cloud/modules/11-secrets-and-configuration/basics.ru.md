---
title: "11 · Секреты и конфигурация: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Секреты и конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что такое Key Vault и как из него читать.

## Key Vault

Хранилище трёх видов объектов: **секреты** (произвольные строки), **ключи** (криптографические операции выполняются внутри) и **сертификаты**. Доступ управляется ролями Azure RBAC — для новых хранилищ это модель по умолчанию; прежние access policies считаются устаревшими. Microsoft советует отдельное хранилище на приложение и среду.

## Секреты как конфигурация .NET

Двоеточие в имени секрета запрещено, поэтому вложенность записывают двумя дефисами.

`Fake.cs`:

```csharp
using System.Net;
using System.Text;
using Azure.Core;

// A stand-in for Azure: nothing leaves the process, every request goes to `respond`.
public sealed class FakeAzure(Func<HttpRequestMessage, int, HttpResponseMessage> respond) : HttpMessageHandler
{
    private int _count;

    protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken token) =>
        respond(request, ++_count);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
        Task.FromResult(respond(request, ++_count));

    public static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}

public sealed class FakeCredential : TokenCredential
{
    public override AccessToken GetToken(TokenRequestContext context, CancellationToken token)
    {
        Console.WriteLine($"token requested for scope {string.Join(",", context.Scopes)}");
        return new AccessToken("fake-token", DateTimeOffset.UtcNow.AddHours(1));
    }

    public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken token) =>
        ValueTask.FromResult(GetToken(context, token));
}
```

Директивы `using`:

```csharp
using System.Text.Json;
using Azure.Core.Pipeline;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
```

```csharp
var secrets = new Dictionary<string, string> { ["Db--Host"] = "db.internal", ["Db--Password"] = "first" };
const string vault = "https://learn.vault.azure.net";
var stamp = 1_700_000_000; // the secret's last update time
var fake = new FakeAzure((request, n) =>
{
    var path = request.RequestUri!.AbsolutePath;
    if (request.Headers.Authorization is null)
    {
        var challenge = new HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized);
        challenge.Headers.Add("WWW-Authenticate",
            "Bearer authorization=\"https://login.microsoftonline.com/tenant\", resource=\"https://vault.azure.net\"");
        return challenge;
    }
    object Item(string name, string? value = null) =>
        new { id = $"{vault}/secrets/{name}", value, attributes = new { enabled = true, updated = stamp } };

    if (path == "/secrets")
        return FakeAzure.Json(JsonSerializer.Serialize(new { value = secrets.Keys.Select(k => Item(k)) }));
    var name = path.Split('/')[2];
    return FakeAzure.Json(JsonSerializer.Serialize(Item(name, secrets[name])));
});

var client = new SecretClient(new Uri(vault), new FakeCredential(),
    new SecretClientOptions { Transport = new HttpClientTransport(fake) });
var configuration = new ConfigurationBuilder()
    .AddAzureKeyVault(client, new AzureKeyVaultConfigurationOptions())
    .Build();

Console.WriteLine($"Db:Host = {configuration["Db:Host"]}");
Console.WriteLine($"Db:Password = {configuration["Db:Password"]}");

secrets["Db--Password"] = "second"; // rotated in the vault
stamp++;
Console.WriteLine($"after rotation: {configuration["Db:Password"]}");
configuration.Reload();
Console.WriteLine($"after Reload:   {configuration["Db:Password"]}");
```

```text
token requested for scope https://vault.azure.net/.default
Db:Host = db.internal
Db:Password = first
after rotation: first
after Reload:   second
```

Приложение читает `Db:Password` и не знает, что значение пришло из Key Vault.

## Удаление и защита

- **Soft delete** включён по умолчанию и не отключается: удалённое хранится от 7 до 90 дней (по умолчанию 90; срок задаётся только при создании).
- **Purge protection** (по желанию) не даёт окончательно удалить объект до конца срока даже администратору.
- Из-за soft delete имя удалённого хранилища или секрета какое-то время занято.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [Конфигурация и DI в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Секреты и environments в CI](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
- [Конфигурация и секреты в Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)

## Источники

- [Key Vault basic concepts](https://learn.microsoft.com/en-us/azure/key-vault/general/basic-concepts)
- [Soft delete](https://learn.microsoft.com/en-us/azure/key-vault/general/soft-delete-overview)
- [Key Vault RBAC](https://learn.microsoft.com/en-us/azure/key-vault/general/rbac-guide)
- [Service limits](https://learn.microsoft.com/en-us/azure/key-vault/general/service-limits)
- [Dual-credential rotation](https://learn.microsoft.com/en-us/azure/key-vault/secrets/tutorial-rotation-dual)
- [Key Vault configuration provider](https://learn.microsoft.com/en-us/aspnet/core/security/key-vault-configuration)
- [App Configuration](https://learn.microsoft.com/en-us/azure/azure-app-configuration/overview)
- [Dynamic configuration](https://learn.microsoft.com/en-us/azure/azure-app-configuration/enable-dynamic-configuration-aspnet-core)

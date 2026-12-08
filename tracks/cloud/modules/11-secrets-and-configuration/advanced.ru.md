---
title: "11 · Секреты и конфигурация: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Секреты и конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Кэш и перезагрузка

Из примера выше: после смены значения в хранилище приложение продолжало видеть старое. Провайдер по умолчанию читает секреты один раз на всё время жизни приложения. Перечитать можно вызовом `Reload()` или параметром `ReloadInterval` (по умолчанию не задан). При перезагрузке провайдер перечитывает только секреты, у которых изменилось время обновления.

Чтобы новое значение дошло до кода, используйте `IOptionsSnapshot<T>` или `IOptionsMonitor<T>`, а не значение, один раз сохранённое в поле. Клиенты, получившие строку подключения при создании, придётся пересоздать.

## Ротация без простоя

Если у сервиса два ключа (как у учётной записи хранения), обновляют тот, что сейчас не используется, и публикуют его новой версией секрета. Модель:

```csharp
var service = new HashSet<string> { "key1-v1", "key2-v1" }; // the service accepts both keys
var secret = "key1-v1";                                   // what the vault currently hands out
var appCache = secret;                                    // what the application still holds

Rotate();
Console.WriteLine($"vault: {secret}; app still uses {appCache}: {(service.Contains(appCache) ? "accepted" : "rejected")}");
appCache = secret; // the application refreshes in its own time
Console.WriteLine($"app now uses {appCache}: {(service.Contains(appCache) ? "accepted" : "rejected")}");

void Rotate()
{
    // Regenerate the key that is NOT in use, then publish it.
    var idle = secret.StartsWith("key1") ? "key2" : "key1";
    var old = service.Single(k => k.StartsWith(idle));
    var fresh = $"{idle}-v{int.Parse(old.Split('v')[1]) + 1}";
    service.Remove(old);
    service.Add(fresh);
    secret = fresh;
}
```

```text
vault: key2-v2; app still uses key1-v1: accepted
app now uses key2-v2: accepted
```

У приложения есть целый цикл ротации, чтобы подхватить новое значение. Key Vault может сообщить о приближении срока событием `SecretNearExpiry` (за 30 дней), по которому функция выполняет ротацию. Учтите: перегенерация ключа хранилища отзывает подписанные им account SAS.

> ⚠️ Проверить: 

## App Configuration

Центральное хранилище настроек и feature flags для многих сервисов. **Метки** (labels) позволяют держать варианты одного ключа, например для сред. Секреты в нём не хранят — для них есть Key Vault.

```csharp
builder.Configuration.AddAzureAppConfiguration(options => options
    .Connect(new Uri("https://learn.azconfig.io"), new DefaultAzureCredential())
    .Select("Shop:*", LabelFilter.Null)
    .ConfigureRefresh(refresh => refresh.RegisterAll()));
```

Обновление запускается входящими запросами (нужен middleware `UseAzureAppConfiguration`), не чаще интервала (по умолчанию 30 секунд): простаивающее приложение ничего не перечитывает. Если сервис недоступен при обновлении, приложение продолжает работать на кэше.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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

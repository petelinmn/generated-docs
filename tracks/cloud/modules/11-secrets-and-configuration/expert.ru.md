---
title: "11 · Секреты и конфигурация: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 11 · Секреты и конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Ограничения частоты

На хранилище в регионе за 10 секунд: 4000 «обычных» операций и 300 операций создания и импорта; на подписку — в пять раз больше предела одного хранилища. Поэтому:

- не читайте секрет на каждый запрос — кэшируйте;
- не заставляйте сотни экземпляров перечитывать всё одновременно;
- не складывайте все приложения в одно хранилище.

## Устойчивость запуска

Если конфигурация читается из Key Vault при старте, недоступность хранилища или ошибка прав не дадут приложению запуститься. Проверьте это заранее: роль назначена на нужную область, сеть пропускает (private endpoint и DNS), identity подключена к ресурсу. App Service и Container Apps умеют подставлять значения Key Vault в настройки сами — тогда коду SDK не нужен.

> ⚠️ Проверить: 

## Частые ошибки и соответствия

- Секрет в репозитории или образе «временно».
- Одно значение на все среды.
- Нет срока действия и ротации.
- Секрет попадает в логи вместе с конфигурацией.
- Ротация сделана, а приложения продолжают держать старое значение.

| Azure | AWS | Google Cloud |
|---|---|---|
| Key Vault (секреты) | Secrets Manager, Parameter Store | Secret Manager |
| Key Vault (ключи) | KMS, CloudHSM | Cloud KMS |
| App Configuration | AppConfig | Firebase Remote Config |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какие объекты хранит Key Vault?</summary>

Секреты, ключи, сертификаты.

→ [основы](basics.ru.md#key-vault)

</details>

<details><summary>2. Как записать `Db:Host` в имени секрета?</summary>

`Db--Host`.

→ [основы](basics.ru.md#секреты-как-конфигурация-net)

</details>

<details><summary>3. Что даёт purge protection?</summary>

Нельзя удалить окончательно до конца срока.

→ [основы](basics.ru.md#удаление-и-защита)

</details>

<details><summary>4. Увидит ли приложение ротацию само?</summary>

Нет без перезагрузки.

→ [продвинутая](advanced.ru.md#кэш-и-перезагрузка)

</details>

<details><summary>5. Зачем два ключа?</summary>

Чтобы ротация не ломала действующих клиентов.

→ [продвинутая](advanced.ru.md#ротация-без-простоя)

</details>

<details><summary>6. Чем App Configuration отличается от Key Vault?</summary>

Настройки и флаги против секретов.

→ [продвинутая](advanced.ru.md#app-configuration)

</details>

<details><summary>7. Когда обновляется конфигурация App Configuration?</summary>

По входящим запросам после интервала.

→ [продвинутая](advanced.ru.md#app-configuration)

</details>

<details><summary>8. Почему не читать секрет на каждый запрос?</summary>

Ограничения частоты и задержка.

→ [эксперт](expert.ru.md#ограничения-частоты)

</details>

<details><summary>9. Что может помешать запуску приложения с Key Vault?</summary>

Права, сеть, неподключённая identity.

→ [эксперт](expert.ru.md#устойчивость-запуска)

</details>

<details><summary>10. Как лучше всего защитить секрет доступа к Azure?</summary>

Не иметь его: managed identity.

→ [эксперт](expert.ru.md#частые-ошибки-и-соответствия)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

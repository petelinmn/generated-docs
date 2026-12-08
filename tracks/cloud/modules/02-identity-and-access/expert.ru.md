---
title: "02 · Идентичность и доступ: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 02 · Идентичность и доступ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Workload identity federation

Внешней нагрузке (CI, кластер вне Azure, другое облако) раньше выдавали секрет или сертификат приложения: он утекает и истекает. Федерация вместо этого доверяет токену внешнего поставщика: на user-assigned identity или регистрацию приложения добавляется federated identity credential, и внешний токен обменивается на токен Entra ID. Хранить секрет не нужно.

Критична точность условия доверия (издатель, субъект, аудитория): слишком широкое условие позволяет получить доступ чужому pipeline или ветке.

> ⚠️ Проверить: 

## Ограничения и управление доступом

- До 5000 назначений ролей на подписку; предел не увеличивается. Поэтому назначайте роли группам, а не людям по одному.
- Пользовательские роли: `Actions`, `NotActions`, `DataActions`, `NotDataActions` и `AssignableScopes`.
- Deny assignment блокирует действие, даже если роль его разрешает.
- Временные привилегии вместо постоянных даёт Privileged Identity Management; Conditional Access добавляет условия входа (например, MFA).
- Роль уровня каталога Entra ID и роль Azure RBAC — разные системы.

> ⚠️ Проверить: 

## Частые ошибки и соответствия

- `Owner` на подписку «чтобы заработало».
- Ключ учётной записи хранения в конфигурации вместо ролей: ключ даёт всё и не показывает, кто действовал.
- Ждать мгновенного действия назначения: изменения прав распространяются не сразу, а токен уже выданный живёт до истечения.
- Одна общая идентичность на все сервисы.

| Azure | AWS | Google Cloud |
|---|---|---|
| Microsoft Entra ID | IAM Identity Center, IAM | Cloud Identity |
| Azure RBAC | IAM policies | IAM |
| Managed identity | IAM role для приложения | service account |
| Workload identity federation | роли с внешним доверием | Workload Identity Federation |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем аутентификация отличается от авторизации?</summary>

Кто это и что ему можно.

→ [основы](basics.ru.md#субъекты)

</details>

<details><summary>2. Из чего состоит назначение роли?</summary>

Субъект, определение роли, область.

→ [основы](basics.ru.md#роли-и-области)

</details>

<details><summary>3. Чем `Contributor` отличается от `Owner`?</summary>

Не может назначать роли.

→ [основы](basics.ru.md#роли-и-области)

</details>

<details><summary>4. Когда нужна user-assigned identity?</summary>

Когда идентичность разделяется или должна пережить ресурс.

→ [основы](basics.ru.md#managed-identity)

</details>

<details><summary>5. Почему не `DefaultAzureCredential` в production?</summary>

Непредсказуемость и лишние попытки.

→ [продвинутая](advanced.ru.md#defaultazurecredential)

</details>

<details><summary>6. Откуда `401` в начале работы с Key Vault?</summary>

Это challenge: клиент узнаёт, какой токен нужен.

→ [продвинутая](advanced.ru.md#токены-и-их-область)

</details>

<details><summary>7. Является ли `NotActions` запретом?</summary>

Нет, другая роль может разрешить.

→ [продвинутая](advanced.ru.md#вычисление-эффективных-прав)

</details>

<details><summary>8. Может ли `Contributor` читать блобы через Entra ID?</summary>

Нет, нужна роль с `DataActions`.

→ [продвинутая](advanced.ru.md#вычисление-эффективных-прав)

</details>

<details><summary>9. Что заменяет workload identity federation?</summary>

Секреты и сертификаты внешней нагрузки.

→ [эксперт](expert.ru.md#workload-identity-federation)

</details>

<details><summary>10. Почему роли назначают группам?</summary>

Удобство и предел числа назначений.

→ [эксперт](expert.ru.md#ограничения-и-управление-доступом)

</details>

<details><summary>11. Чем плох ключ учётной записи хранения?</summary>

Полный доступ без привязки к идентичности.

→ [эксперт](expert.ru.md#частые-ошибки-и-соответствия)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Секреты и environments в CI](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
- [Namespaces и RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Azure RBAC overview](https://learn.microsoft.com/en-us/azure/role-based-access-control/overview)
- [Role definitions](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-definitions)
- [Privileged built-in roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles/privileged)
- [RBAC limits](https://learn.microsoft.com/en-us/azure/role-based-access-control/troubleshoot-limits)
- [Managed identities](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/overview)
- [Credential chains in .NET](https://learn.microsoft.com/en-us/dotnet/azure/sdk/authentication/credential-chains)
- [Workload identity federation](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation)

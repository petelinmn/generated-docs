---
title: "02 · Идентичность и доступ: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 02 · Идентичность и доступ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Кто, что и где.

## Субъекты

| Субъект | Для кого |
|---|---|
| Пользователь | человек |
| Группа | набор пользователей; права удобнее назначать ей |
| Service principal | приложение или автоматизация со своими учётными данными |
| Managed identity | идентичность ресурса Azure, секретами которой управляет платформа |

Все они живут в Microsoft Entra ID (бывший Azure Active Directory). Аутентификация отвечает «кто это», авторизация — «что ему можно».

## Роли и области

Назначение роли связывает субъект, определение роли и область: management group, подписку, группу ресурсов или ресурс. Права наследуются вниз.

| Роль | Что может |
|---|---|
| `Owner` | всё, включая назначение ролей |
| `Contributor` | управлять ресурсами, но не назначать роли |
| `Reader` | только читать |
| `User Access Administrator` | читать и управлять доступом |

Назначайте роль на самую узкую подходящую область и самую узкую роль: принцип наименьших привилегий.

## Managed identity

| | System-assigned | User-assigned |
|---|---|---|
| Создаётся | вместе с ресурсом | отдельным ресурсом |
| Удаляется | вместе с ресурсом | только явно |
| Сколько ресурсов | один | можно несколько |

User-assigned удобна, когда права нужно выдать заранее или разделить между экземплярами: идентичность и её роли переживают пересоздание приложения.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

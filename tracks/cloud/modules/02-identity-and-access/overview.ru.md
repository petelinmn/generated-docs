---
title: "02 · Идентичность и доступ"
lang: ru
track: cloud
kind: module
doc: overview
slug: 02-identity-and-access
part: 1
levels: [1, 2, 3, 4]
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 02 · Идентичность и доступ

🌐 **Русский** · [English](overview.en.md)

> Доступ в Azure отвечает на три вопроса: кто (субъект в Microsoft Entra ID), что можно (определение роли) и где (область). Приложению лучше выдавать managed identity вместо паролей.

## Коротко

Права складываются из назначенных ролей и наследуются вниз по иерархии ресурсов. Роли управления и роли данных — разные. Всё, что можно показать без подписки, выполнено: поведение `DefaultAzureCredential`, запросы токенов SDK и модель вычисления прав.

## Ключевые идеи

- Назначение роли = субъект + роль + область.
- Модель аддитивна; `NotActions` — не запрет.
- `Contributor` управляет ресурсами, но не раздаёт права.
- Роль управления не даёт доступа к данным.
- В production выбирайте конкретный credential, а не всю цепочку.

## Минимальный пример

```csharp
// No password in code or configuration: the platform issues the token.
var credential = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
var blobs = new BlobServiceClient(new Uri("https://account.blob.core.windows.net"), credential);
```

## Когда использовать и когда нет

| Ситуация | Что использовать |
|---|---|
| Код работает в Azure | managed identity |
| CI вне Azure (например, GitHub Actions) | workload identity federation |
| Разработка на своей машине | вход разработчика (CLI, IDE) |
| Секрет или ключ в конфигурации | только если сервис не умеет иначе, и в Key Vault |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | субъекты, роли, области, managed identity |
| [2. Продвинутая теория](advanced.ru.md) | DefaultAzureCredential, токены и области, вычисление прав |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 02-identity-and-access level 5` |
| 6. Тесты | пока не создан — `/learn cloud 02-identity-and-access level 6` |

## Связанные материалы

- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Секреты и environments в CI](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
- [Namespaces и RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Облака: вычисления](../03-compute/overview.ru.md)
- [Облака: хранилище](../04-storage/overview.ru.md)
- [Облака: базы данных](../06-databases/overview.ru.md)
- [Облака: контейнеры в Azure](../09-containers/overview.ru.md)
- [Облака: инфраструктура как код](../10-infrastructure-as-code/overview.ru.md)
- [Облака: секреты и конфигурация](../11-secrets-and-configuration/overview.ru.md)
- [Облака: безопасность](../14-security/overview.ru.md)
- [Облака: управление и стандарты](../16-governance/overview.ru.md)

---
title: "Альтернативы: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; остальные инструменты по документации"
status: draft
updated: 2026-12-30
---

# Альтернативы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модули 01–04](../01-infrastructure-as-code/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Новая команда «Лавки чая» предлагает писать инфраструктуру на TypeScript, админ — на Ansible, а облако предлагает свой язык.

К концу модуля читатель может сравнить варианты по существенным признакам.

## Модель

Два вопроса делят инструменты: описывают результат или шаги, и помнят ли о созданном.

```mermaid
flowchart TB
  Q{"what is managed?"} -->|cloud resources| D["Terraform, OpenTofu, Pulumi, Bicep, CloudFormation"]
  Q -->|inside servers| C["Ansible"]
  Q -->|inside a cluster| K["Kubernetes manifests, Helm"]
```

## Основные понятия

**Форк** — самостоятельное продолжение общего кода.

**BSL** — Business Source License, под которой Terraform выпускается с 2023 года; OpenTofu — MPL 2.0.

**Нативный инструмент облака** — от самого поставщика.

## Сравнение

| Инструмент | Язык | Состояние | Платформы |
|---|---|---|---|
| Terraform | HCL | state-файл | множество провайдеров |
| OpenTofu | HCL | state-файл, есть шифрование | множество провайдеров |
| Pulumi | TypeScript, Python, Go, C# | сервис или свой backend | множество |
| Bicep | Bicep | ведёт Azure | Azure |
| CloudFormation / CDK | YAML, JSON / языки | ведёт AWS | AWS |
| Ansible | YAML | не хранит | серверы и сервисы |

> ⚠️ Проверить: инструменты, кроме Terraform, здесь не запускались; сведения из документации.

## Один ресурс на разных языках

```bicep
resource storage 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: 'teashopfiles'
  location: resourceGroup().location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
}
```

```hcl
resource "azurerm_storage_account" "files" {
  name                     = "teashopfiles"
  resource_group_name      = azurerm_resource_group.shop.name
  location                 = azurerm_resource_group.shop.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
}
```

Разница не в объёме текста: Bicep не требует state, зато работает только с Azure.

## Когда использовать

| Ситуация | Разумный выбор |
|---|---|
| несколько платформ, общий стандарт | Terraform или OpenTofu |
| требуется открытая лицензия | OpenTofu |
| только Azure | Bicep |
| только AWS | CDK или CloudFormation |
| команда разработчиков хочет свой язык | Pulumi |
| настройка ОС и приложений на серверах | Ansible (вместе с любым из выше) |

## Попробуйте сами

<details>
<summary>Что изменится, если через год добавится второе облако?</summary>

Нативный инструмент не подойдёт для него: придётся вести два или переходить.

</details>

<details>
<summary>Можно ли запустить конфигурацию Terraform в OpenTofu?</summary>

Обычно да, но новые возможности расходятся; нужны проверка плана и копия state.

</details>

<details>
<summary>Зачем Ansible, если есть Terraform?</summary>

Terraform создаёт сервер, Ansible настраивает внутри.

</details>

## Ошибки новичка

- ❌ Выбирать по моде.
- ❌ Два инструмента на одни ресурсы.
- ❌ Не учитывать навыки команды.
- ❌ Переходить без плана импорта.

## Итоги

- Решают платформы, команда и лицензия.
- Разные инструменты дополняют друг друга.
- Переход — это проект.

**Дальше:** это последний модуль трека. Миграция — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Linux](../../../linux/overview.ru.md)

## Источники

- [OpenTofu](https://opentofu.org/docs/)
- [Pulumi](https://www.pulumi.com/docs/)
- [Bicep](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [CloudFormation](https://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/Welcome.html)
- [Ansible](https://docs.ansible.com/)
- [HashiCorp license change](https://www.hashicorp.com/blog/hashicorp-adopts-business-source-license)

---
title: "16 · Управление и стандарты: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# 16 · Управление и стандарты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Эффекты

| Эффект | Что делает |
|---|---|
| `audit` | помечает несоответствие |
| `deny` | отклоняет создание или изменение |
| `modify`, `append` | изменяют запрос (например, добавляют тег) |
| `auditIfNotExists` | проверяет, есть ли связанный ресурс |
| `deployIfNotExists` | разворачивает недостающее |
| `denyAction` | запрещает действие, например удаление |
| `disabled` | выключает правило |

`modify` и `deployIfNotExists` действуют от имени managed identity назначения, которой нужны роли. Несколько назначений складываются по принципу «самое строгое».

## Когда вычисляется соответствие

Новое назначение начинает действовать примерно через 5 минут; результат для созданного или изменённого ресурса виден примерно через 15; полный пересчёт — раз в сутки, есть и запуск по требованию (`az policy state trigger-scan`). Уже существующие нарушители при `deny` остаются и числятся несоответствующими; их исправляют отдельно (remediation).

Безопасный порядок: `audit` → разобрать отчёт → договориться об исключениях → `deny`. Определения и назначения держите в репозитории и разворачивайте пайплайном.

> ⚠️ Проверить: 

## Теги и именование

До 50 тегов на ресурс, группу или подписку; имена тегов не чувствительны к регистру, **значения чувствительны**. Ресурсы **не наследуют** теги группы — для этого назначают политику с эффектом `modify`. В тегах не хранят секреты: это открытый текст. Договоритесь об обязательном минимуме (`owner`, `env`, `app`, `cost-center`) и схеме имён.

## Landing zones

Из Cloud Adoption Framework: одна **платформенная** зона (иерархия, identity, сеть, мониторинг, политики) и **зоны нагрузок**, где команды работают внутри заданных ограничений. Смысл — выдавать новую подписку уже настроенной. Для маленькой организации полная схема избыточна: начните с нескольких подписок и небольшого набора политик.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [14 · Безопасность](../../modules/14-security/overview.ru.md)
- [15 · Стоимость](../../modules/15-cost-management/overview.ru.md)
- [Namespaces и RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Azure Policy](https://learn.microsoft.com/en-us/azure/governance/policy/overview)
- [Policy effects](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/effect-basics)
- [Definition structure](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/definition-structure-basics)
- [Compliance data](https://learn.microsoft.com/en-us/azure/governance/policy/how-to/get-compliance-data)
- [Resource locks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tags](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Azure landing zones](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/landing-zone/)
- [Azure Blueprints](https://learn.microsoft.com/en-us/azure/governance/blueprints/overview)

---
title: "16 · Управление и стандарты: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# 16 · Управление и стандарты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Пределы и режимы

- 10 000 management groups на каталог; на область — 500 определений политик и 200 назначений.
- `mode: all` проверяет все типы ресурсов и сами группы с подписками; `indexed` — только типы с тегами и расположением. Microsoft советует `all` в большинстве случаев; в CLI отсутствие `mode` равносильно `indexed`.
- Порядок при создании и изменении: сначала `disabled`, затем `append`/`modify`, затем `deny`, затем `audit` — поэтому `modify` может сделать запрос соответствующим до проверки `deny`.

## Что ломают ограничения

- `deny` на регион мешает глобальным ресурсам, если не сделать исключение.
- `modify` меняет ресурс, а ваш IaC при следующем запуске пытается вернуть прежнее.
- `ReadOnly` на группе останавливает автоматику и масштабирование.
- Блокировка удаления на группе не даёт очищать историю развёртываний; при 800 новые перестают проходить.
- Исключения без срока накапливаются и обесценивают правило.

**Azure Blueprints** выводится из эксплуатации 31 января 2027 года; взамен — deployment stacks и template specs.

## Соответствия

| Azure | AWS | Google Cloud |
|---|---|---|
| Management groups | Organizations, OU | organization, folders |
| Subscription | account | project |
| Azure Policy | SCP, AWS Config | Organization Policy |
| Resource lock | termination protection, object lock | liens |
| Landing zone | Control Tower | landing zone в Cloud Setup |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что наследуется вниз по иерархии?</summary>

Назначения ролей и политик, блокировки.

→ [основы](basics.ru.md#иерархия)

</details>

<details><summary>2. RBAC против Policy?</summary>

Кто может действовать против того, что можно создать.

→ [основы](basics.ru.md#azure-policy)

</details>

<details><summary>3. Действует ли `deny` на владельца подписки?</summary>

Да.

→ [основы](basics.ru.md#azure-policy)

</details>

<details><summary>4. Защищает ли блокировка данные в хранилище?</summary>

Нет, только control plane.

→ [основы](basics.ru.md#блокировки)

</details>

<details><summary>5. Чем действует `deployIfNotExists`?</summary>

Managed identity назначения с ролями.

→ [продвинутая](advanced.ru.md#эффекты)

</details>

<details><summary>6. Что с существующими ресурсами при `deny`?</summary>

Остаются, помечены несоответствующими.

→ [продвинутая](advanced.ru.md#когда-вычисляется-соответствие)

</details>

<details><summary>7. Чувствительны ли теги к регистру?</summary>

Имена нет, значения да.

→ [продвинутая](advanced.ru.md#теги-и-именование)

</details>

<details><summary>8. Что такое landing zone?</summary>

Заранее настроенное основание для нагрузок.

→ [продвинутая](advanced.ru.md#landing-zones)

</details>

<details><summary>9. `all` против `indexed`?</summary>

Все типы против типов с тегами и расположением.

→ [эксперт](expert.ru.md#пределы-и-режимы)

</details>

<details><summary>10. Почему `modify` конфликтует с IaC?</summary>

IaC возвращает своё описание.

→ [эксперт](expert.ru.md#что-ломают-ограничения)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

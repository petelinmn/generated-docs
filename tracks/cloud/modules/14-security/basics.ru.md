---
title: "14 · Безопасность: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 14 · Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Кто за что отвечает и какие есть слои.

## Разделение ответственности

| Область | IaaS | PaaS | SaaS |
|---|---|---|---|
| Данные, учётные записи, настройки | вы | вы | вы |
| Приложение | вы | общая | общая |
| Сетевые меры | вы | общая | Microsoft |
| Операционная система | вы | Microsoft | Microsoft |
| Физические серверы и датацентр | Microsoft | Microsoft | Microsoft |

Чем выше уровень сервиса, тем меньше вам обслуживать — но данные и доступ остаются вашими всегда.

## Zero Trust и слои

Три принципа: **проверяй явно**, **минимальные права** (кому, что, на сколько), **исходи из взлома**. Следствия: расположение в «своей» сети не даёт доверия, у каждого слоя своя проверка, действия записываются в аудит.

Начинают с identity: MFA, никаких общих учётных записей, постоянные привилегии заменяют временными. Затем сеть, данные и наблюдение.

## Сетевая изоляция

| | Service endpoint | Private endpoint |
|---|---|---|
| Адрес сервиса | остаётся публичным | частный IP в вашей VNet |
| DNS | без изменений | нужна настройка (обычно private DNS zone) |
| Из on-premises | нет | да, через VPN или ExpressRoute |
| Стоимость | без доплаты | платный |

Microsoft рекомендует private endpoint. Он **не отключает** публичный доступ сам: это делается отдельно в настройках ресурса. Перед веб-приложением ставят **WAF** (Application Gateway или Front Door) против SQL-инъекций, XSS и подобного; **DDoS Protection** работает на уровнях L3 и L4, для L7 нужен WAF.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [05 · Сети](../../modules/05-networking/overview.ru.md)
- [11 · Секреты и конфигурация](../../modules/11-secrets-and-configuration/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [Безопасность пайплайна](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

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

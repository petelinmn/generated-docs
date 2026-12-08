---
title: "14 · Безопасность: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 14 · Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Типичные пути атаки

- Утёкший секрет приложения → широкая роль → вся подписка.
- Открытый в интернет порт управления на ВМ.
- Публичный контейнер Blob с копией базы.
- Пайплайн CI с постоянным ключом и правами Owner.
- SSRF в приложении → запрос к конечной точке identity → токен.

Против каждого помогает не один инструмент, а ограничение последствий: узкие роли, отсутствие долгоживущих секретов, сегментация и аудит.

## Инцидент

1. Отозвать доступ: отключить identity, сменить ключи (учтите, что SAS на старом ключе перестанут работать).
2. Сохранить улики: логи, снимки дисков — до удаления ресурсов.
3. Оценить, что читали и меняли, по аудиту. Логи, которых не включили, не появятся.
4. Восстановить из кода и копий, а не чинить скомпрометированное.

## Частые ошибки и соответствия

- «Private endpoint создан, значит из интернета не достучаться».
- «Данные зашифрованы, значит в безопасности».
- Owner на подписку «чтобы заработало».
- SAS на год, вставленная в мобильное приложение.
- Рекомендации Defender никто не разбирает.

| Azure | AWS | Google Cloud |
|---|---|---|
| Defender for Cloud | Security Hub, GuardDuty | Security Command Center |
| Private endpoint | Interface VPC endpoint (PrivateLink) | Private Service Connect |
| Azure WAF | AWS WAF | Cloud Armor |
| DDoS Protection | Shield | Cloud Armor |
| SAS | presigned URL | signed URL |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что всегда остаётся на клиенте?</summary>

Данные, учётные записи, доступ, настройки.

→ [основы](basics.ru.md#разделение-ответственности)

</details>

<details><summary>2. Три принципа Zero Trust?</summary>

Проверять явно, минимум прав, считать взлом случившимся.

→ [основы](basics.ru.md#zero-trust-и-слои)

</details>

<details><summary>3. Закрывает ли private endpoint публичный доступ?</summary>

Нет, это отдельная настройка.

→ [основы](basics.ru.md#сетевая-изоляция)

</details>

<details><summary>4. DDoS Protection или WAF для L7?</summary>

WAF.

→ [основы](basics.ru.md#сетевая-изоляция)

</details>

<details><summary>5. Кто может использовать SAS-ссылку?</summary>

Любой, у кого она есть.

→ [продвинутая](advanced.ru.md#sas-доступ-по-ссылке)

</details>

<details><summary>6. Что делает KEK?</summary>

Шифрует ключи данных.

→ [продвинутая](advanced.ru.md#шифрование)

</details>

<details><summary>7. Нужно ли перешифровывать данные при смене KEK?</summary>

Нет, только перезавернуть DEK.

→ [продвинутая](advanced.ru.md#шифрование)

</details>

<details><summary>8. Что даёт бесплатный CSPM?</summary>

Рекомендации, secure score, инвентаризацию.

→ [продвинутая](advanced.ru.md#defender-for-cloud)

</details>

<details><summary>9. Чем опасен SSRF в облаке?</summary>

Можно получить токен identity.

→ [эксперт](expert.ru.md#типичные-пути-атаки)

</details>

<details><summary>10. Что сделать до удаления скомпрометированного ресурса?</summary>

Сохранить логи и снимки.

→ [эксперт](expert.ru.md#инцидент)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

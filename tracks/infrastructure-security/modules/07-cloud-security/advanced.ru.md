---
title: "Безопасность облака: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Безопасность облака: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Организация аккаунтов

Разделяйте среды и команды по аккаунтам/подпискам; корневой аккаунт — под защитой MFA, не для повседневной работы; общие политики и запреты задаются на уровне организации (границы прав). Это ограничивает ущерб от компрометации одной среды.

## Идентичности

- Люди: SSO с MFA, краткоживущие сессии, права по группам ([федерация](../../../identity/modules/09-sso-and-federation/overview.ru.md)).
- Сервисы: управляемые идентичности и федерация рабочих нагрузок вместо статических ключей.
- Регулярный пересмотр: неиспользуемые права и учётные записи убирают.

## Шифрование и ключи

Включайте шифрование по умолчанию на диске и в сервисах; используйте управляемые ключи (KMS) с разделением ролей: администратор ключей ≠ пользователь данных ([управление ключами](../../../cryptography/modules/10-key-management/overview.ru.md)). Передача — только по TLS.

## Журналы и обнаружение

Включите журнал действий в облаке во всех регионах, отправляйте в отдельный аккаунт с запретом удаления, настройте оповещения на опасные действия (отключение журнала, изменение политик, вход без MFA) ([обнаружение](../11-detection-and-monitoring/overview.ru.md)).

## CSPM и политики как код

CSPM (Cloud Security Posture Management) постоянно сверяет конфигурацию с эталонами (CIS) и находит открытые хранилища, лишние права, незашифрованные диски. Те же проверки выполняют в конвейере над кодом инфраструктуры до развёртывания ([IaC](../08-iac-security/overview.ru.md)).

## Типичные инциденты

- Публичное хранилище с данными.
- Утёкший ключ с правами администратора.
- Открытый порт управления в интернет.
- Отключённый журнал, незамеченные действия злоумышленника.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [NIST SP 800-144: Guidelines on Security and Privacy in Public Cloud Computing](https://csrc.nist.gov/pubs/sp/800/144/final)
- [AWS: Policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Azure: Security best practices](https://learn.microsoft.com/en-us/azure/security/fundamentals/best-practices-and-patterns)
- [CIS Benchmarks (cloud)](https://www.cisecurity.org/cis-benchmarks)
- [Python: fnmatch](https://docs.python.org/3/library/fnmatch.html)

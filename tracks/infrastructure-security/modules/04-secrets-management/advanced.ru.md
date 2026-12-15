---
title: "Управление секретами: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Управление секретами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модель хранилища (Vault)

Типичное хранилище секретов: запечатано при старте, вскрывается долями (Shamir); клиент аутентифицируется методом (Kubernetes, облачная роль, AppRole), получает токен с политикой; секреты выдаются движками (статические пары «ключ-значение» или динамические для БД и облаков); всё журналируется. Плюс облачные аналоги (менеджеры секретов провайдеров) с интеграцией в IAM ([облако](../07-cloud-security/overview.ru.md)).

## Ротация

- Статические секреты меняют по расписанию и после инцидента; приложение должно перечитывать секрет без перезапуска или перезапускаться плавно.
- Динамические секреты избавляют от ротации: они сами истекают.
- Двойная работа во время смены: старый и новый секрет принимаются короткое время.

## Секреты в Kubernetes и CI

Объект Secret в Kubernetes кодируется Base64, но не зашифрован по умолчанию; включайте шифрование данных в etcd и внешние хранилища ([Kubernetes](../06-kubernetes-security/overview.ru.md)). В CI используйте краткоживущие токены по OIDC вместо хранения ключей ([CI/CD](../../../cicd/overview.ru.md)).

## Утечка и реакция

Закоммитили секрет — считайте скомпрометированным: **отзовите и выпустите новый**, а не только удалите из Git (история и клоны остаются). Порядок действий — в [реагировании на инциденты](../12-incident-response/overview.ru.md).

## Антипаттерны

- Секреты в переменных окружения, попадающих в журналы и дампы.
- Один общий секрет на все среды.
- Мастер-ключ рядом с зашифрованными данными.
- Доступ ко всем секретам «на всякий случай».

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Vault: Seal/Unseal concepts](https://developer.hashicorp.com/vault/docs/concepts/seal)
- [Vault: Secrets engines](https://developer.hashicorp.com/vault/docs/secrets)
- [Shamir's secret sharing (Shamir, 1979)](https://dl.acm.org/doi/10.1145/359168.359176)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [cryptography: AESGCM](https://cryptography.io/en/latest/hazmat/primitives/aead/)

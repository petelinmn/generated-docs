---
title: "14 · Безопасность"
lang: ru
track: cloud
kind: module
doc: overview
slug: 14-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 14 · Безопасность

🌐 **Русский** · [English](overview.en.md)

> Облако защищает датацентр и гипервизор; кто имеет доступ, что открыто в сеть и что лежит в данных — всегда ваша часть. Защиту строят слоями и исходят из того, что один слой уже пробит.

## Коротко

Права и срок действия SAS-ссылки проверены на эмуляторе Azurite. Конвертное шифрование показано моделью на криптографии .NET. Сетевая изоляция, WAF и Defender for Cloud описаны по документации и не запускались.

## Ключевые идеи

- Zero Trust: проверяй явно, давай минимум, считай, что взлом уже был.
- Identity — главный периметр.
- Private endpoint сам по себе не закрывает публичный доступ.
- Шифрование at rest есть по умолчанию и не защищает от того, у кого есть права.
- Ссылку SAS может использовать любой, у кого она есть.

## Минимальный пример

```text
user ── MFA, conditional access ──► identity (Entra ID)
internet ── DDoS protection ──► WAF ──► application (managed identity)
                                            │ private endpoint
                                            ▼
                                      data (encrypted, public access off)
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Доступ людей | Entra ID, MFA, временные роли |
| Доступ сервисов | managed identity и RBAC |
| Убрать сервис из интернета | private endpoint и отключение публичного доступа |
| Атаки на веб-приложение | WAF |
| Найти слабые настройки | Defender for Cloud |
| Временный доступ к файлу | user delegation SAS с коротким сроком |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | разделение ответственности, слои защиты, сеть |
| [2. Продвинутая теория](advanced.ru.md) | SAS, шифрование, Defender for Cloud |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 14-security level 5` |
| 6. Тесты | пока не создан — `/learn cloud 14-security level 6` |

## Связанные материалы

- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [05 · Сети](../../modules/05-networking/overview.ru.md)
- [11 · Секреты и конфигурация](../../modules/11-secrets-and-configuration/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [Безопасность пайплайна](../../../cicd/modules/14-pipeline-security/overview.ru.md)
- [Облака: управление и стандарты](../16-governance/overview.ru.md)
- Как работает шифрование данных: [симметричное шифрование](../../../cryptography/modules/03-symmetric-encryption/overview.ru.md)
- Как устроено управление ключами: [управление ключами](../../../cryptography/modules/10-key-management/overview.ru.md)

---
title: "11 · Секреты и конфигурация"
lang: ru
track: cloud
kind: module
doc: overview
slug: 11-secrets-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-07
---

# 11 · Секреты и конфигурация

🌐 **Русский** · [English](overview.en.md)

> Секреты хранят в Key Vault, обычные настройки и флаги — в App Configuration или переменных окружения. А лучший секрет — тот, которого нет, потому что есть managed identity.

## Коротко

Проверено настоящим провайдером конфигурации Key Vault, которому отвечает заглушка внутри процесса: так видны отображение имён и условия перезагрузки. Настоящее хранилище не использовалось.

## Ключевые идеи

- Секрет — не настройка: разные хранилища и права.
- `--` в имени секрета становится `:` в конфигурации.
- Значения кэшируются: ротация требует перезагрузки.
- Ротация без простоя — это два действующих ключа.
- Soft delete включён всегда, purge protection — по выбору.

## Минимальный пример

```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri("https://learn.vault.azure.net"),
    new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));
```

## Когда использовать и когда нет

| Что хранить | Где |
|---|---|
| Пароль, ключ API, сертификат | Key Vault |
| Настройка, общая для многих сервисов | App Configuration |
| Флаг функции | App Configuration (feature flags) |
| Простая настройка одного приложения | переменная окружения |
| Доступ к сервису Azure | managed identity, без секрета |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что где хранить, Key Vault, провайдер конфигурации |
| [2. Продвинутая теория](advanced.ru.md) | перезагрузка, ротация, App Configuration, ограничения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 11-secrets-and-configuration level 5` |
| 6. Тесты | пока не создан — `/learn cloud 11-secrets-and-configuration level 6` |

## Связанные материалы

- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [Конфигурация и DI в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Секреты и environments в CI](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
- [Конфигурация и секреты в Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)
- [Облака: безопасность](../14-security/overview.ru.md)
- Безопасность приложений: [Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)

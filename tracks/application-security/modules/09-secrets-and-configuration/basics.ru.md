---
title: "Секреты и конфигурация: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Секреты и конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** git, переменные окружения · **Время:** ~1,5 ч

## Зачем это нужно

Ключ, записанный в код, видят все, у кого есть репозиторий, образ или сборка. Автоматические сканеры находят ключи в публичных репозиториях очень быстро.

## Где брать секреты

| Среда | Способ |
|---|---|
| разработка | файл `.env` вне git; в .NET — `dotnet user-secrets` |
| CI | секреты системы сборки |
| рабочая | хранилище секретов (Key Vault, Vault) или управляемая идентичность |

User secrets лежат в профиле пользователя (`%APPDATA%\Microsoft\UserSecrets\` на Windows) и **не шифруются**: это способ не положить секрет в репозиторий, а не защитить его.

## git помнит всё

Секрет добавили, а следующим коммитом удалили:

```bash
git log -p --all -S sk_live_ --format='%s'
```

```text
remove secret
-API_KEY=sk_live_demo123
add config
+API_KEY=sk_live_demo123
```

Файла уже нет, а значение читается из истории. Порядок действий: сначала отозвать и заменить ключ, потом чистить историю.

## Отладка в рабочей среде

```csharp
app.MapGet("/fail", string () => throw new InvalidOperationException("Password for db is s3cr3t"));
```

Приложение запущено дважды с разным именем среды:

```text
Development: 500, length>0=True, leaks=True
Production: 500, length>0=False, leaks=False
```

В `Development` страница ошибки содержит сообщение исключения. Не запускай рабочие серверы в этой среде.

## Ошибки новичка

- ❌ Ключ в `appsettings.json` в репозитории → ✅ секрет из окружения.
- ❌ Удалить файл и считать дело сделанным → ✅ заменить ключ.
- ❌ Один ключ на все среды → ✅ разные ключи с минимальными правами.

## Связанные материалы

- [Конфигурация в Python](../../../python/recipes/config-management/overview.ru.md)
- [DI, конфигурация и логирование в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [ASP.NET Core: Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-11.0)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)

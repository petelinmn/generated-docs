---
title: "Секреты и конфигурация: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Секреты и конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Жизненный цикл секрета

Выдача, хранение, ротация, отзыв. Для каждого ключа нужно знать владельца, права и способ замены. Ротация без простоя строится на двух действующих значениях: добавить новое, переключить клиентов, убрать старое.

## Без секрета вовсе

Управляемые идентичности в облаке и OIDC-федерация в CI дают приложению короткоживущий токен по факту того, где оно запущено. Хранить и ротировать нечего.

## Диагностика выдаёт секреты

```csharp
var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Db:Password"] = "s3cr3t", ["Db:Host"] = "db" })
    .Build();
Console.WriteLine(config.GetDebugView());
```

```text
Db:
  Host=db (MemoryConfigurationProvider)
  Password=s3cr3t (MemoryConfigurationProvider)
```

Такой вывод в лог или на диагностическую страницу раскрывает всё. То же относится к дампам памяти, выводу `env` в CI и отчётам об ошибках.

## Заголовки безопасности

```csharp
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h.XContentTypeOptions = "nosniff";
    h.ContentSecurityPolicy = "frame-ancestors 'none'";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});
```

Ответ приложения:

```text
Server: Kestrel
X-Content-Type-Options: nosniff
Content-Security-Policy: frame-ancestors 'none'
Referrer-Policy: strict-origin-when-cross-origin
```

Заголовок `Server` раскрывает ПО сервера; в Kestrel его убирает `AddServerHeader = false`. Для HTTPS добавляют HSTS (`UseHsts`).

## Усиление конфигурации

- Отключи неиспользуемые службы, порты и учётные записи по умолчанию.
- Закрой служебные конечные точки (Swagger, health с деталями, метрики) от посторонних.
- Храни конфигурацию как код и проверяй её в CI.
- Отличия между средами — только в значениях.

## Лучшие практики

- Сканер секретов до коммита и в CI.
- Секреты читаются при старте и не печатаются; в логах — маска.
- Проверяй обязательные настройки при запуске и падай с понятной ошибкой без самих значений.

## Частые ошибки

- ❌ Секрет в аргументе командной строки: виден в списке процессов.
- ❌ Секрет в `ARG` или `ENV` образа: остаётся в слоях и метаданных.
- ❌ Секрет в коде фронтенда: всё, что получил браузер, открыто.

## Связанные материалы

- [Build secrets в Docker](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Секреты и окружения в GitHub Actions](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)

## Источники

- [OWASP: HTTP Headers Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTTP_Headers_Cheat_Sheet.html)
- [ASP.NET Core: Enforce HTTPS and HSTS](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl)
- [OWASP Top 10:2025, A02](https://top10.owasp.org/2025/A02_2025-Security_Misconfiguration)

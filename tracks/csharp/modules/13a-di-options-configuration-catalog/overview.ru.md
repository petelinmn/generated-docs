---
title: "Справочник DI, Options и Configuration"
lang: ru
track: csharp
kind: module
doc: overview
slug: 13a-di-options-configuration-catalog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [dependency-injection, service-lifetime, service-provider, keyed-services, disposal, configuration, configuration-providers, options-pattern, options-validation, change-token, generic-host]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Справочник DI, Options и Configuration

🌐 **Русский** · [English](overview.en.md)

## Коротко

Три механизма, на которых держится любое приложение .NET: контейнер внедрения зависимостей, конфигурация из слоёв источников и шаблон Options, который превращает настройки в проверенные типизированные объекты. Этот модуль — справочник по всем их возможностям: регистрации и время жизни, keyed-сервисы, декораторы и фабрики, источники конфигурации и привязка, `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`, все способы проверки, перезагрузка, генераторы кода, устройство и стоимость. Вводное объяснение — в [модуле 13](../13-di-config-logging/overview.ru.md), логирование остаётся там.

## Ключевые идеи

- Время жизни — `Singleton`, `Scoped`, `Transient`; singleton не должен получать scoped-сервис.
- Для одного интерфейса один запрос получает последнюю регистрацию, `IEnumerable<T>` — все.
- Проверки `ValidateScopes` и `ValidateOnBuild` включены только в `Development`.
- Конфигурация — плоские строки с ключами через `:`; последний источник побеждает, списки при привязке дополняются.
- `IOptions` не меняется, `IOptionsSnapshot` пересчитывается в каждой области, `IOptionsMonitor` уведомляет об изменениях.
- `ValidateOnStart` роняет приложение при старте, а не на первом запросе; асинхронная проверка (.NET 11) работает только так.
- Разрешение сервисов стоит десятки наносекунд, а привязка конфигурации — микросекунды; генератор привязки ускоряет её в разы.

## Минимальный пример

```csharp
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions<MailOptions>()
    .BindConfiguration("Mail")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton<IMailSender, SmtpSender>();
using var host = builder.Build();
await host.RunAsync();

sealed class SmtpSender(IOptions<MailOptions> options) : IMailSender { /* uses options.Value */ }
```

## Когда применять, а когда нет

- ✅ Выбор времени жизни и интерфейса Options, разбор ошибок разрешения, проверка настроек, свой источник конфигурации, ревью и собеседование.
- ❌ Первое знакомство с DI — начните с [модуля 13](../13-di-config-logging/basics.ru.md). Настройка ASP.NET Core по запросам — [ASP.NET Core 07](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md). Секреты в продакшене — [application-security 09](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | карта инструментов, регистрации, время жизни, `TryAdd`, открытые обобщения, источники конфигурации, привязка, Options |
| [2. Продвинутая теория](advanced.ru.md) | выбор конструктора, `ActivatorUtilities`, захваченные зависимости, освобождение, keyed-сервисы, декораторы, порядок настройки, проверки и асинхронная проверка, перезагрузка, хост |
| [3. Экспертная теория](expert.ru.md) | устройство разрешения и Options, свой провайдер, источники хоста, генераторы, замеры, справочник, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): `Decorate`, сканирование сборки, маршрутизатор, свой провайдер, межполевая проверка, `OnChange` без повторов |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Registration.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [13 · DI, конфигурация, логирование](../13-di-config-logging/overview.ru.md)
- Рядом: [ASP.NET Core 07 · Конфигурация и DI](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md), [ASP.NET Core 14 · Фоновые сервисы](../../../aspnet-core/modules/14-background-services/overview.ru.md), [20 · Reflection и source generators](../20-reflection-and-source-generators/overview.ru.md)
- Дальше: [21 · Архитектура](../21-architecture/overview.ru.md), [16 · Модульные тесты](../16-testing-unit/overview.ru.md)
- Аналог: [Angular 05 · Dependency injection](../../../angular/modules/05-dependency-injection/overview.ru.md)

---
title: "YARP"
lang: ru
track: system-design
kind: library
doc: overview
slug: yarp
part: 2
levels: [1, 2, 3, 4]
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-07
---

# YARP

🌐 **Русский** · [English](overview.en.md)

> YARP (Yet Another Reverse Proxy) — библиотека для построения reverse proxy и API-шлюза внутри приложения ASP.NET Core.

## Коротко

Прокси описывается маршрутами и кластерами, а всё остальное — обычный конвейер ASP.NET Core: аутентификация, ограничение частоты, свой middleware. Все примеры выполнены на YARP 2.3.0 и .NET 11: прокси и backend'ы поднимаются в одном процессе на loopback.

## Ключевые идеи

- Маршрут решает, что совпало; кластер — куда отправить.
- Конфигурация обновляется без перезапуска.
- `Host` по умолчанию заменяется на адрес назначения.
- Клиентским `X-Forwarded-*` прокси не доверяет.
- Повторы запросов YARP сам не делает.

## Минимальный пример

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
var app = builder.Build();
app.MapReverseProxy();
app.Run();
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Шлюз с логикой на C# | YARP |
| Только маршрутизация и TLS в кластере | Ingress или Gateway API |
| Готовый прокси без кода | Nginx, Envoy, HAProxy |
| Управляемый API-шлюз с порталом и квотами | облачный API Management |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, кластеры, конфигурация |
| [2. Продвинутая теория](advanced.ru.md) | преобразования, балансировка, проверки здоровья, таймауты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn system-design yarp level 5` |
| 6. Тесты | пока не создан — `/learn system-design yarp level 6` |

## Связанные материалы

- [02 · Масштабирование и балансировка](../../modules/02-scalability-and-load-balancing/overview.ru.md)
- [05 · Проектирование API](../../modules/05-api-design/overview.ru.md)
- [09 · Паттерны надёжности](../../modules/09-reliability-patterns/overview.ru.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [Ingress и Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)
- [Orleans](../../libraries/orleans/overview.ru.md)
- [Облака: сети](../../../cloud/modules/05-networking/overview.ru.md)

---
title: "03 · Вычисления: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Вычисления: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Конфигурация из окружения

Настройки приложения в App Service и переменные контейнера приходят в процесс как переменные окружения. В .NET `__` в имени означает вложенность:

```csharp
File.WriteAllText("settings.json", """{ "Db": { "Host": "localhost", "PoolSize": 10 } }""");

// App settings of App Service and env vars of containers reach the app the same way.
Environment.SetEnvironmentVariable("Db__Host", "prod-db.internal");

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("settings.json")
    .AddEnvironmentVariables()
    .Build();

Console.WriteLine($"Host: {configuration["Db:Host"]}");
Console.WriteLine($"PoolSize: {configuration["Db:PoolSize"]}");
```

```text
Host: prod-db.internal
PoolSize: 10
```

Один и тот же образ работает в разных средах: отличается только окружение. Секреты не кладите в переменные открытым текстом — используйте [управляемую идентичность](../02-identity-and-access/basics.ru.md) и хранилище секретов.

## Слоты развёртывания App Service

Слоты доступны на уровнях Standard, Premium и Isolated. Новая версия выкладывается в `staging`, затем выполняется swap:

1. настройки целевого слота применяются к исходному, и его экземпляры перезапускаются;
2. платформа ждёт перезапуска и прогревает экземпляры (по умолчанию запрос к `/`, причём годится любой HTTP-ответ);
3. переключается маршрутизация.

| Переезжает вместе с версией | Остаётся в слоте |
|---|---|
| настройки и строки подключения (если не помечены как slot-specific), версия runtime, публичные сертификаты | домены, настройки масштабирования, managed identity, интеграция с VNet, настройки, помеченные slot-specific |

Откат — повторный swap тех же слотов. Долгие операции на перезапускаемых экземплярах прерываются.

> ⚠️ Проверить: 

## Масштабирование по нагрузке

Container Apps по умолчанию держат от 0 до 10 реплик, а HTTP-правило целится в 10 одновременных запросов на реплику. Упрощённая модель этого расчёта:

```csharp
const int target = 10, min = 0, max = 10; // concurrent requests per replica and the limits
foreach (var load in new[] { 0, 1, 25, 95, 400 })
{
    var replicas = Math.Clamp((int)Math.Ceiling(load / (double)target), min, max);
    Console.WriteLine($"{load,3} concurrent requests -> {replicas} replicas");
}
```

```text
  0 concurrent requests -> 0 replicas
  1 concurrent requests -> 1 replicas
 25 concurrent requests -> 3 replicas
 95 concurrent requests -> 10 replicas
400 concurrent requests -> 10 replicas
```

- Масштабирование до нуля экономит деньги, но первый запрос ждёт запуска.
- Без входящего трафика (ingress выключен) и без своего правила приложение из нуля не поднимется.
- Число реплик — цель, а не гарантия.

## Колебания масштаба

Постоянная нагрузка и два набора порогов (модель):

```csharp
Console.WriteLine($"narrow thresholds: {Simulate(outAbove: 70, inBelow: 60)}");
Console.WriteLine($"wide thresholds:   {Simulate(outAbove: 70, inBelow: 30)}");

static string Simulate(int outAbove, int inBelow)
{
    const int totalLoad = 150; // constant load, percent of one instance
    var instances = 2;
    var history = new List<int> { instances };
    for (var step = 0; step < 6; step++)
    {
        var cpu = totalLoad / instances;
        if (cpu > outAbove) instances++;
        else if (cpu < inBelow && instances > 1) instances--;
        history.Add(instances);
    }
    return string.Join(" ", history);
}
```

```text
narrow thresholds: 2 3 2 3 2 3 2
wide thresholds:   2 3 3 3 3 3 3
```

При узком зазоре удаление экземпляра сразу снова превышает верхний порог. Используйте одну метрику для обоих правил, оставляйте запас между порогами и между минимумом и максимумом. Если правил несколько, расширение выполняется при срабатывании любого, а сжатие — только когда выполнены все.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Compute decision tree](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Virtual Machine Scale Sets](https://learn.microsoft.com/en-us/azure/virtual-machine-scale-sets/overview)
- [App Service plans](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans)
- [Deployment slots](https://learn.microsoft.com/en-us/azure/app-service/deploy-staging-slots)
- [Container Apps scaling](https://learn.microsoft.com/en-us/azure/container-apps/scale-app)
- [Azure Functions hosting](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
- [Autoscale best practices](https://learn.microsoft.com/en-us/azure/azure-monitor/autoscale/autoscale-best-practices)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)

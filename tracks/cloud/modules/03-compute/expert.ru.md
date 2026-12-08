---
title: "03 · Вычисления: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Вычисления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Корректное завершение

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Worker>();
builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(10));
var host = builder.Build();

await host.StartAsync();
await Task.Delay(100);
Console.WriteLine("platform asks to stop (scale-in, deployment, eviction)");
await host.StopAsync();
Console.WriteLine("process can exit");

sealed class Worker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var item = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            item++;
            Console.WriteLine($"item {item} started");
            await Task.Delay(300); // work in progress is not cancelled halfway
            Console.WriteLine($"item {item} finished");
        }
        Console.WriteLine("worker stopped taking new items");
    }
}
```

```text
item 1 started
platform asks to stop (scale-in, deployment, eviction)
item 1 finished
worker stopped taking new items
process can exit
```

Получив сигнал остановки, хост отменяет `stoppingToken` и ждёт завершения сервисов не дольше `ShutdownTimeout`. Начатый элемент здесь доделывается. Работа длиннее отведённого времени должна быть повторяемой: сообщение вернётся в очередь, и его обработает другой экземпляр.

## Spot-машины

Spot VM используют свободную ёмкость дешевле, но без SLA и с вытеснением по уведомлению за 30 секунд (события приходят по возможности). Политика вытеснения: `Deallocate` (по умолчанию, диски остаются и оплачиваются) или `Delete`. Подходят для пакетной обработки, CI-агентов и других прерываемых задач с контрольными точками.

## Планы Azure Functions

| План | Таймаут по умолчанию / максимум | Замечание |
|---|---|---|
| Flex Consumption | 30 мин / не ограничен | рекомендуемый бессерверный план для новых приложений |
| Premium | 30 мин / не ограничен | прогретые экземпляры |
| Dedicated (App Service) | 30 мин / не ограничен | без ограничения требует Always On |
| Consumption | 5 / 10 мин | устаревший (legacy) |

Для HTTP-функций ответ должен прийти за 230 секунд независимо от настроек: долгие операции оформляют как асинхронные (принять запрос, вернуть статус). Подробнее — в [модуле о serverless](../08-serverless/overview.ru.md).

## Соответствия AWS и Google Cloud

| Azure | AWS | Google Cloud |
|---|---|---|
| Virtual Machines | EC2 | Compute Engine |
| Scale Sets | Auto Scaling | managed instance groups |
| App Service | Elastic Beanstalk | App Engine |
| Container Apps | Fargate, App Runner | Cloud Run |
| Functions | Lambda | Cloud Functions |
| AKS | EKS | GKE |

Соответствия приблизительны: модели масштабирования и оплаты различаются.

## Вопросы с собеседований

<details><summary>1. Выключили VM из ОС. Перестанете платить?</summary>

Нет, нужна deallocation.

→ [основы](basics.ru.md#состояния-виртуальной-машины-и-оплата)

</details>

<details><summary>2. Что делят приложения одного плана?</summary>

Машины и их масштабирование.

→ [основы](basics.ru.md#app-service-plan)

</details>

<details><summary>3. Когда App Service, а когда Container Apps?</summary>

Веб-приложение без контейнерной специфики или контейнеры с событийным масштабированием.

→ [основы](basics.ru.md#спектр-сервисов)

</details>

<details><summary>4. Как задать `Db:Host` переменной окружения?</summary>

`Db__Host`.

→ [продвинутая](advanced.ru.md#конфигурация-из-окружения)

</details>

<details><summary>5. Что не переезжает при swap?</summary>

Домены, масштабирование, managed identity, slot-настройки.

→ [продвинутая](advanced.ru.md#слоты-развёртывания-app-service)

</details>

<details><summary>6. Цена масштабирования до нуля?</summary>

Задержка первого запроса.

→ [продвинутая](advanced.ru.md#масштабирование-по-нагрузке)

</details>

<details><summary>7. Как избежать колебаний?</summary>

Одна метрика и зазор между порогами.

→ [продвинутая](advanced.ru.md#колебания-масштаба)

</details>

<details><summary>8. Что делать с задачей длиннее времени остановки?</summary>

Сделать повторяемой и вернуть в очередь.

→ [эксперт](expert.ru.md#корректное-завершение)

</details>

<details><summary>9. Что подходит для Spot?</summary>

Прерываемые задачи с контрольными точками.

→ [эксперт](expert.ru.md#spot-машины)

</details>

<details><summary>10. Почему долгую операцию нельзя держать в HTTP-функции?</summary>

Ответ ограничен 230 секундами.

→ [эксперт](expert.ru.md#планы-azure-functions)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

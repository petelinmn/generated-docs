---
title: "01 · Основы облаков и Azure: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 01 · Основы облаков и Azure: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Resource Manager это REST API

Портал, CLI, SDK и шаблоны обращаются к одной службе — Azure Resource Manager по адресу `https://management.azure.com`. Чтобы увидеть запрос, подменим транспорт SDK заглушкой.

`Fake.cs`:

```csharp
using System.Net;
using System.Text;
using Azure.Core;

// A stand-in for Azure: nothing leaves the process, every request goes to `respond`.
public sealed class FakeAzure(Func<HttpRequestMessage, int, HttpResponseMessage> respond) : HttpMessageHandler
{
    private int _count;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
        Task.FromResult(respond(request, ++_count));

    public static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}

public sealed class FakeCredential : TokenCredential
{
    public override AccessToken GetToken(TokenRequestContext context, CancellationToken token)
    {
        Console.WriteLine($"token requested for scope {string.Join(",", context.Scopes)}");
        return new AccessToken("fake-token", DateTimeOffset.UtcNow.AddHours(1));
    }

    public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken token) =>
        ValueTask.FromResult(GetToken(context, token));
}
```

Директивы `using` для примеров:

```csharp
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
```

```csharp
const string subscriptionId = "11111111-1111-1111-1111-111111111111";
var fake = new FakeAzure((request, n) =>
{
    Console.WriteLine($"{request.Method} {request.RequestUri!.AbsoluteUri}");
    if (request.Content is not null) Console.WriteLine($"body: {request.Content.ReadAsStringAsync().Result}");
    return FakeAzure.Json("""
        {"id":"/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/demo",
         "name":"demo","location":"westeurope","properties":{"provisioningState":"Succeeded"}}
        """);
});
var arm = new ArmClient(new FakeCredential(), subscriptionId,
    new ArmClientOptions { Transport = new HttpClientTransport(fake) });

var groups = arm.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId))
    .GetResourceGroups();
var data = new ResourceGroupData(AzureLocation.WestEurope);
data.Tags.Add("env", "learn");
var operation = await groups.CreateOrUpdateAsync(WaitUntil.Completed, "demo", data);
Console.WriteLine($"{operation.Value.Data.Name}: {operation.Value.Data.ResourceGroupProvisioningState}");
```

```text
token requested for scope https://management.azure.com//.default
PUT https://management.azure.com/subscriptions/11111111-1111-1111-1111-111111111111/resourcegroups/demo?api-version=2022-09-01
body: {"tags":{"env":"learn"},"location":"westeurope"}
demo: Succeeded
```

Видно три вещи: SDK сначала получает токен для Resource Manager, создание — это `PUT` по идентификатору ресурса, а не `POST` «создай новый», и тело описывает желаемое состояние. Повторный `PUT` с тем же телом не создаст второй ресурс: операция идемпотентна по смыслу.

## Плоскость управления и плоскость данных

| | Плоскость управления | Плоскость данных |
|---|---|---|
| Примеры | создать учётную запись хранения или машину | читать и писать блобы, войти по RDP, запросить данные |
| Адрес | `management.azure.com` | адрес самого ресурса |
| Права | роли с действиями над ресурсами | роли с действиями над данными или ключи доступа |

Из этого следует: право управлять ресурсом не равно праву читать его данные — хотя тот, кто может получить ключи доступа через управление, получит и данные.

## Блокировки и теги

| | Блокировки (locks) | Теги (tags) |
|---|---|---|
| Назначение | защита от случайного изменения или удаления | метки для учёта и поиска |
| Виды | `CanNotDelete`, `ReadOnly` | пары имя–значение, до 50 на объект |
| Наследование | наследуются вниз, действует самая строгая | не наследуются |
| Где нельзя | на management group | на management group |

Блокировки действуют только в плоскости управления: `ReadOnly` на учётной записи хранения не запрещает писать блобы. Блокировка удаления на одном ресурсе не даёт удалить всю группу. Имена тегов не чувствительны к регистру, значения — чувствительны.

## Режимы развёртывания шаблонов

Модель документированного поведения (это не вызов Azure):

```csharp
var existing = new Dictionary<string, string> { ["vnet"] = "v1", ["storage"] = "v1", ["manual-vm"] = "by hand" };
var template = new Dictionary<string, string> { ["vnet"] = "v1", ["storage"] = "v2", ["queue"] = "v1" };

Console.WriteLine($"incremental: {Deploy(existing, template, complete: false)}");
Console.WriteLine($"complete:    {Deploy(existing, template, complete: true)}");

static string Deploy(Dictionary<string, string> current, Dictionary<string, string> template, bool complete)
{
    var result = complete ? new Dictionary<string, string>() : new Dictionary<string, string>(current);
    foreach (var (name, version) in template) result[name] = version;
    return string.Join(", ", result.OrderBy(r => r.Key).Select(r => $"{r.Key}={r.Value}"));
}
```

```text
incremental: manual-vm=by hand, queue=v1, storage=v2, vnet=v1
complete:    queue=v1, storage=v2, vnet=v1
```

- **Incremental** (по умолчанию): ресурсы, которых нет в шаблоне, не трогаются.
- **Complete**: ресурсы группы, отсутствующие в шаблоне, удаляются. Microsoft не рекомендует этот режим и предлагает deployment stacks для управляемого удаления.

Даже в incremental перечисленный в шаблоне ресурс приводится к описанному состоянию: свойства, изменённые руками, могут быть перезаписаны.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Azure Resource Manager overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/overview)
- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Control plane and data plane](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/control-plane-and-data-plane)
- [Lock resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tag resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Deployment modes](https://learn.microsoft.com/en-us/azure/azure-resource-manager/templates/deployment-modes)
- [Shared responsibility](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [AWS to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)

---
title: "09 · Контейнеры в Azure: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Контейнеры в Azure: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ревизии Container Apps

Каждое изменение шаблона приложения (образ, настройки контейнера, правила масштабирования) создаёт **ревизию** — неизменяемый снимок. Изменения конфигурации (секреты, ingress, распределение трафика) новой ревизии не создают.

| Режим | Поведение |
|---|---|
| Single (по умолчанию) | трафик переходит на новую ревизию; если обновление не удалось — остаётся на старой |
| Multiple | несколько активных ревизий, трафик делится в процентах |

Модель деления 90/10 для канареечной выкладки:

```csharp
var weights = new (string Revision, int Percent)[] { ("app--v1", 90), ("app--v2", 10) };
var counts = weights.ToDictionary(w => w.Revision, _ => 0);
for (var request = 0; request < 1000; request++)
{
    var point = request % 100;
    var sum = 0;
    counts[weights.First(w => point < (sum += w.Percent)).Revision]++;
}
Console.WriteLine(string.Join(", ", counts.Select(c => $"{c.Key}: {c.Value}")));
```

```text
app--v1: 900, app--v2: 100
```

> ⚠️ Проверить: 

## Проверки здоровья

```csharp
var port = Random.Shared.Next(20000, 40000);
var listener = new System.Net.HttpListener();
listener.Prefixes.Add($"http://127.0.0.1:{port}/");
listener.Start();
var ready = false;

var server = Task.Run(async () =>
{
    while (listener.IsListening)
    {
        var context = await listener.GetContextAsync();
        context.Response.StatusCode = context.Request.Url!.AbsolutePath switch
        {
            "/live" => 200,                    // the process works: do not restart it
            "/ready" => ready ? 200 : 503,     // may it receive traffic yet?
            _ => 404,
        };
        context.Response.Close();
    }
});

using var http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}/") };
async Task Probe(string label) => Console.WriteLine(
    $"{label}: live {(int)(await http.GetAsync("live")).StatusCode}, ready {(int)(await http.GetAsync("ready")).StatusCode}");

await Probe("warming up");
ready = true;
await Probe("started");
listener.Stop();
```

```text
warming up: live 200, ready 503
started: live 200, ready 200
```

- **Liveness** — жив ли процесс; неудача ведёт к перезапуску. Не проверяйте в ней базу: её сбой перезапустит все экземпляры разом.
- **Readiness** — можно ли слать трафик; неудача убирает экземпляр из балансировки.
- **Startup** — даёт медленному приложению время на старт до остальных проверок.

Пробы поддерживают и Container Apps, и [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [Образы и registry в Docker](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Публикация образа в CI](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [Registry SKUs](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus)
- [ACR Tasks](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-tasks-overview)
- [Container Apps revisions](https://learn.microsoft.com/en-us/azure/container-apps/revisions)
- [Container options comparison](https://learn.microsoft.com/en-us/azure/container-apps/compare-options)
- [AKS core concepts](https://learn.microsoft.com/en-us/azure/aks/core-aks-concepts)
- [AKS workload identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)

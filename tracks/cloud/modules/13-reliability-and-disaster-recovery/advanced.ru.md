---
title: "13 · Надёжность и аварийное восстановление: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Надёжность и аварийное восстановление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Избыточность хранилища

| Вариант | Копии | Переживает |
|---|---|---|
| LRS | один датацентр | отказ диска, сервера |
| ZRS | синхронно по зонам | отказ зоны |
| GRS | LRS и асинхронно во второй регион | потерю региона |
| GZRS | ZRS и асинхронно во второй регион | зону и регион |

Вторичный регион читается только в вариантах `RA-GRS` и `RA-GZRS`. Клиент .NET умеет повторять чтение на вторичном адресе:

`Fake.cs`:

```csharp
using System.Net;
using System.Text;
using Azure.Core;

// A stand-in for Azure: nothing leaves the process, every request goes to `respond`.
public sealed class FakeAzure(Func<HttpRequestMessage, int, HttpResponseMessage> respond) : HttpMessageHandler
{
    private int _count;

    protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken token) =>
        respond(request, ++_count);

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

```csharp
var fake = new FakeAzure((request, n) =>
{
    var host = request.RequestUri!.Host;
    Console.WriteLine($"request {n}: {request.Method} {host}");
    if (!host.Contains("-secondary")) return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
    var ok = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("stale but readable") };
    ok.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue("\"1\"");
    ok.Content.Headers.LastModified = DateTimeOffset.UnixEpoch;
    return ok;
});

var options = new BlobClientOptions
{
    Transport = new HttpClientTransport(fake),
    GeoRedundantSecondaryUri = new Uri("https://learn-secondary.blob.core.windows.net"),
};
options.Retry.Delay = TimeSpan.Zero;
options.Retry.MaxDelay = TimeSpan.Zero;

var blob = new BlobClient(new Uri("https://learn.blob.core.windows.net/reports/today.txt"), options);
var content = await blob.DownloadContentAsync();
Console.WriteLine($"got: {content.Value.Content}");
```

```text
request 1: GET learn.blob.core.windows.net
request 2: GET learn-secondary.blob.core.windows.net
got: stale but readable
```

Чтение с вторичного адреса может вернуть устаревшие данные. Запись туда невозможна.

> ⚠️ Проверить: 

## Асинхронность и потеря данных

Модель: запись каждые 10 секунд, отставание копии 25 секунд, основной регион пропадает на 103-й секунде.

```csharp
// Asynchronous replication: the secondary lags behind the primary.
var writes = Enumerable.Range(1, 10).Select(i => (Id: i, At: i * 10)).ToArray(); // one write every 10 s
const int lag = 25;     // seconds
const int failure = 103; // the primary region is lost at this second

var acknowledged = writes.Where(w => w.At <= failure).ToArray();
var replicated = writes.Where(w => w.At + lag <= failure).ToArray();
Console.WriteLine($"acknowledged: {acknowledged.Length}, on the secondary: {replicated.Length}");
Console.WriteLine($"lost: {string.Join(", ", acknowledged.Except(replicated).Select(w => w.Id))}");
```

```text
acknowledged: 10, on the secondary: 7
lost: 8, 9, 10
```

Клиенту подтвердили записи, которых на копии нет. Если это недопустимо, нужна синхронная репликация (между зонами), а между регионами — понимание, что RPO больше нуля, и сверка после восстановления.

## Резервные копии

Репликация мгновенно повторит ошибочный `DELETE`. Защищают копии из прошлого:

- **Azure SQL Database** копирует автоматически: полная раз в неделю, разностные раз в 12 или 24 часа, журнал примерно каждые 10 минут. Восстановление на момент времени — 7 дней по умолчанию (1–35), долгосрочное хранение — до 10 лет и включается отдельно.
- **Azure Backup** хранит копии в vault. Soft delete удалённых копий — 14 дней по умолчанию, настраивается до 180; **неизменяемость** запрещает менять и удалять точки восстановления.

## Стратегии между регионами

| Стратегия | Что работает во втором регионе | RTO и цена |
|---|---|---|
| Только копии | ничего | часы и дни, дёшево |
| Холодный резерв | почти ничего, разворачивается при аварии | часы |
| Тёплый резерв | уменьшенная копия | минуты |
| Active-active | полная копия принимает трафик | секунды, дорого и сложно |

Инфраструктуру второго региона описывайте тем же [кодом](../10-infrastructure-as-code/overview.ru.md), что и первого. Для виртуальных машин репликацию и переключение делает Azure Site Recovery, включая пробный failover без влияния на репликацию.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Мультирегиональность и DR](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [12 · Наблюдаемость](../../modules/12-observability/overview.ru.md)

## Источники

- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [Reliability metrics](https://learn.microsoft.com/en-us/azure/well-architected/reliability/metrics)
- [Disaster recovery](https://learn.microsoft.com/en-us/azure/well-architected/reliability/disaster-recovery)
- [Storage redundancy](https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy)
- [Azure Backup](https://learn.microsoft.com/en-us/azure/backup/backup-overview)
- [Backup soft delete](https://learn.microsoft.com/en-us/azure/backup/backup-azure-security-feature-cloud)
- [Azure SQL automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [Site Recovery](https://learn.microsoft.com/en-us/azure/site-recovery/site-recovery-overview)

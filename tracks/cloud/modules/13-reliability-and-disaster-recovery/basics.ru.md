---
title: "13 · Надёжность и аварийное восстановление: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Надёжность и аварийное восстановление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Числа, которыми выражают надёжность, и из чего состоит регион.

## SLA, SLO и арифметика

**SLA** — договор с поставщиком и компенсацией, **SLO** — ваша внутренняя цель. Если запросу нужны все зависимости, их доступности перемножаются; независимые копии перемножают вероятности отказа.

Директивы `using`:

```csharp
using System.Globalization;
using System.Net;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Storage.Blobs;
```

```csharp
double Serial(params double[] parts) => parts.Aggregate(1.0, (a, b) => a * b);
double Parallel(double one, int copies) => 1 - Math.Pow(1 - one, copies);
string Show(string name, double a) => string.Create(CultureInfo.InvariantCulture,
    $"{name,-28} {a * 100:F4}%  downtime per 30 days: {(1 - a) * 30 * 24 * 60:F1} min");

var chain = Serial(0.9995, 0.9999, 0.999);
Console.WriteLine(Show("three dependencies in a row", chain));
Console.WriteLine(Show("two independent regions", Parallel(chain, 2)));
Console.WriteLine(Show("behind a 99.99% router", Serial(0.9999, Parallel(chain, 2))));
```

```text
three dependencies in a row  99.8401%  downtime per 30 days: 69.1 min
two independent regions      99.9997%  downtime per 30 days: 0.1 min
behind a 99.99% router       99.9897%  downtime per 30 days: 4.4 min
```

Цепочка получилась хуже самой слабой зависимости. Расчёт для двух регионов — верхняя граница: он предполагает независимые отказы и мгновенное безошибочное переключение.

## Зоны и регионы

**Зона доступности** — один или несколько физически отдельных датацентров с независимым питанием, охлаждением и сетью.

- **Zone-redundant** ресурс сервис сам распределяет по зонам.
- **Zonal** ресурс живёт в выбранной зоне. Это изоляция, но не устойчивость: копии в других зонах, репликацию и переключение делаете вы.
- **Регион** может состоять в **паре**. Пара влияет на порядок восстановления и обновлений, но **не переключает ваши ресурсы**. У части новых регионов пары нет.

## RPO и RTO

**RPO** — сколько данных (во времени) допустимо потерять, **RTO** — сколько времени можно быть недоступным. Их определяет бизнес, а не инженер: чем меньше числа, тем дороже решение. Разные части системы могут иметь разные цели.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

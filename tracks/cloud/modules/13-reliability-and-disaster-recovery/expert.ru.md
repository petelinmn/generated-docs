---
title: "13 · Надёжность и аварийное восстановление: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Надёжность и аварийное восстановление: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Переключение и возврат

Проверьте заранее: кто принимает решение, по каким признакам, как перенаправляется трафик (DNS TTL, Front Door), что с очередями и фоновыми заданиями, не заработают ли две копии планировщика. **Failback** — отдельная процедура: за время аварии данные разошлись. Microsoft советует не полагаться на управляемый ею failover пары регионов как на основной план.

## Скрытые зависимости

План разваливается на мелочах: образы только в registry одного региона, Key Vault и конфигурация там же, квоты во втором регионе не запрошены, нужной SKU там нет, мониторинг и CI живут в потерянном регионе. Составьте список всего, без чего приложение не запустится, и проверьте учениями. Тесты восстановления и пересмотр плана Microsoft советует проводить регулярно, идеально — раз в полгода.

## Частые ошибки и соответствия

- «У нас GRS, значит есть резервные копии».
- SLA одного сервиса принят за доступность всей системы.
- Zonal-ресурс в одной зоне считается отказоустойчивым.
- RTO обещан без учёта времени на обнаружение и решение.
- Копии удаляются той же учётной записью, что и данные.

| Azure | AWS | Google Cloud |
|---|---|---|
| Availability zones | Availability Zones | Zones |
| Region pairs | нет прямого аналога | dual-region у Cloud Storage |
| Azure Backup | AWS Backup | Backup and DR Service |
| Site Recovery | Elastic Disaster Recovery | Backup and DR Service |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем SLA отличается от SLO?</summary>

SLA — договор, SLO — внутренняя цель.

→ [основы](basics.ru.md#sla-slo-и-арифметика)

</details>

<details><summary>2. Что происходит с доступностью зависимостей подряд?</summary>

Перемножается и падает.

→ [основы](basics.ru.md#sla-slo-и-арифметика)

</details>

<details><summary>3. Zonal против zone-redundant?</summary>

Одна выбранная зона против распределения сервисом.

→ [основы](basics.ru.md#зоны-и-регионы)

</details>

<details><summary>4. Что такое RPO?</summary>

Допустимая потеря данных во времени.

→ [основы](basics.ru.md#rpo-и-rto)

</details>

<details><summary>5. Когда вторичный регион читается?</summary>

В RA-GRS и RA-GZRS.

→ [продвинутая](advanced.ru.md#избыточность-хранилища)

</details>

<details><summary>6. Почему асинхронная копия теряет данные?</summary>

Последние подтверждённые записи не успели дойти.

→ [продвинутая](advanced.ru.md#асинхронность-и-потеря-данных)

</details>

<details><summary>7. Почему репликация не заменяет копии?</summary>

Ошибки реплицируются.

→ [продвинутая](advanced.ru.md#резервные-копии)

</details>

<details><summary>8. Что такое тёплый резерв?</summary>

Уменьшенная работающая копия.

→ [продвинутая](advanced.ru.md#стратегии-между-регионами)

</details>

<details><summary>9. Почему failback отдельно?</summary>

Данные разошлись.

→ [эксперт](expert.ru.md#переключение-и-возврат)

</details>

<details><summary>10. Пример скрытой зависимости от региона?</summary>

Registry или Key Vault только там.

→ [эксперт](expert.ru.md#скрытые-зависимости)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

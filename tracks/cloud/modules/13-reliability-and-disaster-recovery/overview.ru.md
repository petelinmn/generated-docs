---
title: "13 · Надёжность и аварийное восстановление"
lang: ru
track: cloud
kind: module
doc: overview
slug: 13-reliability-and-disaster-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-07
---

# 13 · Надёжность и аварийное восстановление

🌐 **Русский** · [English](overview.en.md)

> Отказы неизбежны. Внутри региона от них защищают зоны доступности, от потери региона — план восстановления, а от ошибки человека или злоумышленника — только резервные копии. Цели задают два числа: RTO и RPO.

## Коротко

Расчёты доступности и асинхронной репликации — модели на C#. Настоящий клиент Blob Storage при отказе основного адреса сходил на вторичный: ему отвечала заглушка. Переключения регионов и восстановление из копий не выполнялись.

## Ключевые идеи

- Зависимости подряд перемножают доступность вниз.
- Zone-redundant переживает потерю зоны, но не региона.
- Пара регионов сама по себе не даёт failover.
- Репликация копирует и ошибки: нужны резервные копии.
- Непроверенное восстановление — это надежда, а не план.

## Минимальный пример

```text
RPO — how much data (measured in time) may be lost
RTO — how long the application may be unavailable

last backup / replicated write      failure                service restored
------------|------------------------|-----------------------------|------>
             <-------- RPO -------->  <----------- RTO ----------->
```

## Когда использовать и когда нет

| Угроза | Защита |
|---|---|
| Отказ сервера или стойки | несколько экземпляров |
| Отказ датацентра | зоны доступности |
| Потеря региона | второй регион и план переключения |
| Удаление или порча данных | резервные копии, PITR, soft delete |
| Злоумышленник с правами администратора | неизменяемые и изолированные копии |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SLA, зоны, регионы, RPO и RTO |
| [2. Продвинутая теория](advanced.ru.md) | избыточность, резервные копии, стратегии DR |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 13-reliability-and-disaster-recovery level 5` |
| 6. Тесты | пока не создан — `/learn cloud 13-reliability-and-disaster-recovery level 6` |

## Связанные материалы

- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Мультирегиональность и DR](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [12 · Наблюдаемость](../../modules/12-observability/overview.ru.md)

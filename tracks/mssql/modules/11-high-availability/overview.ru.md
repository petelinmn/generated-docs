---
title: "Высокая доступность"
lang: ru
track: mssql
kind: module
doc: overview
slug: 11-high-availability
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Высокая доступность

🌐 **Русский** · [English](overview.en.md)

## Коротко

FCI, группы доступности, log shipping и репликация решают разные задачи; выбор определяют RPO и RTO.

## Ключевые идеи

- Синхронность — против потерь, цена — задержка.
- HA не заменяет бэкапы.
- Объекты экземпляра переносите отдельно.

## Минимальный пример

```sql
SELECT SERVERPROPERTY('IsHadrEnabled');
```

## Когда применять, а когда нет

- ✅ Когда простой дорого стоит.
- ❌ Без людей и процедур, способных это сопровождать.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | RPO/RTO и подходы |
| [2. Продвинутая теория](advanced.ru.md) | режимы AG, log shipping, репликация |
| [3. Экспертная теория](expert.ru.md) | лимиты, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 11 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [резервные копии](../12-backups-and-recovery/overview.ru.md)
- Дальше: [эксплуатация](../14-operations/overview.ru.md)
- Аналог: [PostgreSQL: репликация](../../../postgresql/modules/11-replication/overview.ru.md)

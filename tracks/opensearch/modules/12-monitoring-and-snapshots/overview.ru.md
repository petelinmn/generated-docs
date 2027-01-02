---
title: "Мониторинг и резервные копии"
lang: ru
track: opensearch
kind: module
doc: overview
slug: 12-monitoring-and-snapshots
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Мониторинг и резервные копии

🌐 **Русский** · [English](overview.en.md)

> Как увидеть состояние кластера и как восстановить данные, когда что-то пошло не так.

## Коротко

Здоровье кластера показывают цвета и cat API, подробности — статистика узлов и индексов, медленные запросы — slow log. Реплики не заменяют резервную копию: удаление повторяется на всех копиях. Копии делают снимками (snapshots) в репозиторий; они инкрементальные. Примеры выполнены на одном узле OpenSearch 3.10.1 с файловым репозиторием.

## Ключевые идеи

- `yellow` — не хватает реплик, `red` — потеряны первичные шарды.
- Спросите кластер, почему шард не размещён.
- Реплика — не резервная копия.
- Снимки инкрементальные, но удалять старые безопасно.
- Непроверенное восстановление — не резервная копия.

## Минимальный пример

```console
GET /_cluster/health
GET /_cat/indices?v
PUT /_snapshot/local/snap-1?wait_for_completion=true
```

## Когда использовать и когда нет

| Вопрос | Инструмент |
|---|---|
| Всё ли в порядке? | `_cluster/health` |
| Почему жёлтый? | `_cluster/allocation/explain` |
| Что нагружает узел? | `_nodes/stats`, hot threads, tasks |
| Какие запросы медленные? | slow log |
| Как вернуть данные? | restore из снимка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | здоровье кластера, cat API, первый снимок |
| [2. Продвинутая теория](advanced.ru.md) | метрики узлов, slow log, восстановление, политики снимков |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch 12-monitoring-and-snapshots level 5` |
| 6. Тесты | пока не создан — `/learn opensearch 12-monitoring-and-snapshots level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [10 · Производительность](../../modules/10-performance/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [PostgreSQL: резервные копии](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)
- [Модуль 14: OpenSearch в Kubernetes](../../modules/14-kubernetes/overview.ru.md)

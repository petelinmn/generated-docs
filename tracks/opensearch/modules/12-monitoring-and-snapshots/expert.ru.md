---
title: "Мониторинг и резервные копии: экспертная теория"
lang: ru
track: opensearch
kind: module
doc: expert
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Мониторинг и резервные копии: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Инкрементальность

```python
client.index(index="orders", body={"n": 99}, refresh=True)
client.indices.flush(index="orders")
client.snapshot.create(repository="local", snapshot="snap-2", body={"indices": "orders"},
                       params={"wait_for_completion": "true"})
for name in ("snap-1", "snap-2"):
    s = client.snapshot.status(repository="local", snapshot=name)["snapshots"][0]["stats"]
    print(name, "new files:", s["incremental"]["file_count"], "all files:", s["total"]["file_count"])
client.snapshot.delete(repository="local", snapshot="snap-1")
print([s["snapshot"] for s in client.snapshot.get(repository="local", snapshot="_all")["snapshots"]])
```

```text
snap-1 new files: 10 all files: 10
snap-2 new files: 12 all files: 21
['snap-2']
```

Второй снимок скопировал только новые файлы сегментов. Удаление первого не ломает второй: репозиторий следит, какие файлы ещё нужны. Не удаляйте файлы репозитория вручную.

## Политики снимков

```python
r = client.transport.perform_request("POST", "/_plugins/_sm/policies/nightly", body={
    "description": "nightly snapshots",
    "creation": {"schedule": {"cron": {"expression": "0 2 * * *", "timezone": "UTC"}}},
    "deletion": {"schedule": {"cron": {"expression": "0 3 * * *", "timezone": "UTC"}},
                 "condition": {"max_age": "14d", "max_count": 14, "min_count": 7}},
    "snapshot_config": {"repository": "local", "indices": "orders*"}})
print(r["_id"], r["sm_policy"]["enabled"])
client.transport.perform_request("DELETE", "/_plugins/_sm/policies/nightly")
```

```text
nightly-sm-policy True
```

Snapshot Management создаёт и удаляет снимки по расписанию. Следите, что политика действительно выполняется: настройте оповещение об ошибках.

## Задачи и внешние средства

```python
r = client.tasks.list(params={"detailed": "true"})
actions = {t["action"] for n in r["nodes"].values() for t in n["tasks"].values()}
print("cluster:monitor/tasks/lists" in actions)
```

```text
True
```

- `_tasks` показывает долгие операции, их можно отменить (`_tasks/<id>/_cancel`).
- Метрики в Prometheus собирают через экспортёр или плагин.
- Плагин Alerting шлёт уведомления по запросам, Query Insights показывает самые дорогие запросы.
- Мониторинг кластера держите вне самого кластера: упавший кластер не расскажет о себе.

> ⚠️ Проверить: экспортёр Prometheus, Alerting и Query Insights здесь не настраивались.

## Правила восстановления

- Нельзя восстановить поверх открытого индекса с тем же именем: закройте, удалите или переименуйте.
- Снимок восстанавливается в ту же или более новую совместимую версию, но не в старую.
- Системные индексы и настройки кластера требуют осознанного `include_global_state`.
- Время восстановления зависит от объёма и пропускной способности репозитория — измерьте его.
- Репозиторий, подключённый к двум кластерам на запись, повреждается: второму — `readonly`.

## Вопросы с собеседований

<details><summary>1. Что означает `yellow`?</summary>

Первичные шарды есть, часть реплик не размещена.

→ [основы](basics.ru.md#здоровье-кластера)

</details>

<details><summary>2. Как узнать причину?</summary>

`_cluster/allocation/explain`.

→ [основы](basics.ru.md#почему-шард-не-размещён)

</details>

<details><summary>3. Зачем `rename_pattern`?</summary>

Восстановить рядом, не затирая.

→ [основы](basics.ru.md#восстановление)

</details>

<details><summary>4. Что значит рост `rejected`?</summary>

Пул не успевает.

→ [продвинутая](advanced.ru.md#статистика-узлов)

</details>

<details><summary>5. Как получить скорость из счётчиков?</summary>

Разница между замерами на интервал.

→ [продвинутая](advanced.ru.md#статистика-индекса)

</details>

<details><summary>6. Чем рискован slow log?</summary>

В нём тексты запросов, возможны персональные данные.

→ [продвинутая](advanced.ru.md#slow-log)

</details>

<details><summary>7. Что значит инкрементальный снимок?</summary>

Копируются только новые файлы.

→ [эксперт](expert.ru.md#инкрементальность)

</details>

<details><summary>8. Что делает Snapshot Management?</summary>

Создаёт и удаляет снимки по расписанию.

→ [эксперт](expert.ru.md#политики-снимков)

</details>

<details><summary>9. Почему мониторинг вне кластера?</summary>

Упавший кластер не сообщит о себе.

→ [эксперт](expert.ru.md#задачи-и-внешние-средства)

</details>

<details><summary>10. Можно ли восстановить в старую версию?</summary>

Нет.

→ [эксперт](expert.ru.md#правила-восстановления)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [10 · Производительность](../../modules/10-performance/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [PostgreSQL: резервные копии](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [Cluster health](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-health/)
- [Allocation explain](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-allocation/)
- [Take and restore snapshots](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-restore/)
- [Snapshot management](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-management/)
- [Logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Nodes stats](https://docs.opensearch.org/latest/api-reference/nodes-apis/nodes-stats/)

---
title: "Аналитика логов"
lang: ru
track: opensearch
kind: recipe
doc: overview
slug: log-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Аналитика логов

🌐 **Русский** · [English](overview.en.md)

> Приём, поиск и анализ логов приложений: data stream, разбор строк, агрегации по времени, автоматическое удаление старого.

## Коротко

Логи — это поток событий, который только дописывают и со временем удаляют целыми индексами. Для этого есть data stream с шаблоном индекса, ingest-конвейер для разбора и ISM-политика для rollover и удаления. Примеры выполнены на OpenSearch 3.10.1; ISM-политика создана, но её переходы по времени не дожидались.

## Ключевые идеи

- Один data stream на тип логов, а не индекс на всё.
- Отображение фиксированное: динамические поля разрастаются.
- Старые данные удаляют индексами, а не запросами.
- Перцентили полезнее среднего.
- Доставка должна переживать недоступность кластера.

## Минимальный пример

```console
GET logs-app/_search
{"size": 0, "aggs": {"per_minute": {"date_histogram": {"field": "@timestamp", "fixed_interval": "1m"}}}}
```

## Когда использовать и когда нет

| Нужно | Чем решать |
|---|---|
| Полнотекстовый поиск по логам и разбор инцидентов | OpenSearch |
| Числовые метрики и алерты | Prometheus и подобные |
| Трассировка запросов | трассировочный бэкенд, в том числе Trace Analytics |
| Долгий дешёвый архив | объектное хранилище |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | data stream, приём и агрегации по времени |
| [2. Продвинутая теория](advanced.ru.md) | конвейер разбора, rollover и ISM, перцентили и хранение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch log-analytics level 5` |
| 6. Тесты | пока не создан — `/learn opensearch log-analytics level 6` |

## Связанные материалы

- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [13 · Приём данных](../../modules/13-ingest-pipelines/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.ru.md)
- [Kubernetes: наблюдаемость](../../../kubernetes/modules/16-observability/overview.ru.md)
- [Рецепт: аналитика логов в ClickHouse](../../../clickhouse/recipes/log-analytics/overview.ru.md)

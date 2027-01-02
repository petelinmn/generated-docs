---
title: "Приём данных"
lang: ru
track: opensearch
kind: module
doc: overview
slug: 13-ingest-pipelines
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Приём данных

🌐 **Русский** · [English](overview.en.md)

> Преобразование документов перед индексацией: разбор строк, обогащение, фильтрация — средствами самого OpenSearch и Data Prepper.

## Коротко

Ingest-конвейер — это список процессоров, которые узел применяет к документу перед записью. Его проверяют через `_simulate`, назначают параметром запроса или настройкой индекса, а для ошибок задают `on_failure`. Для тяжёлой обработки и приёма из внешних источников есть отдельный сервис Data Prepper. Примеры ingest и search pipelines выполнены на OpenSearch 3.10.1; Data Prepper не запускался.

## Ключевые идеи

- Процессоры выполняются по порядку.
- Проверяйте конвейер до записи данных.
- Ошибка процессора отклоняет документ, если не обработана.
- Конвейер по умолчанию задаётся индексом.
- Тяжёлый разбор нагружает узлы кластера.

## Минимальный пример

```console
PUT /_ingest/pipeline/env
{"processors": [{"set": {"field": "env", "value": "dev"}}]}
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Разобрать строку, добавить поле | ingest pipeline |
| Буферизация, много источников и приёмников | Data Prepper или Kafka с обработчиком |
| Изменить запрос или ответ поиска | search pipeline |
| Пересчитать существующие документы | `_reindex` или `_update_by_query` с конвейером |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | конвейер и процессоры, simulate |
| [2. Продвинутая теория](advanced.ru.md) | условия, ошибки, значения по умолчанию, search pipelines и Data Prepper |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch 13-ingest-pipelines level 5` |
| 6. Тесты | пока не создан — `/learn opensearch 13-ingest-pipelines level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [02 · Отображения и анализ](../../modules/02-mappings-and-analysis/overview.ru.md)
- [Рецепт: аналитика логов](../../recipes/log-analytics/overview.ru.md)

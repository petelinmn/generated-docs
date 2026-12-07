---
title: "Приём данных: экспертная теория"
lang: ru
track: opensearch
kind: module
doc: expert
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Приём данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Основные процессоры

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [
    {"date": {"field": "t", "formats": ["dd/MM/yyyy HH:mm"], "timezone": "UTC", "target_field": "@timestamp"}},
    {"split": {"field": "tags", "separator": ","}},
    {"convert": {"field": "count", "type": "integer"}},
    {"dissect": {"field": "kv", "pattern": "%{user}:%{action}"}}]},
    "docs": [{"_source": {"t": "05/11/2026 13:45", "tags": "a,b", "count": "7", "kv": "ann:login"}}]})
for key, value in sorted(r["docs"][0]["doc"]["_source"].items()):
    print(key, repr(value))
```

```text
@timestamp '2026-11-05T13:45:00.000Z'
action 'login'
count 7
kv 'ann:login'
t '05/11/2026 13:45'
tags ['a', 'b']
user 'ann'
```

| Группа | Процессоры |
|---|---|
| Разбор | `grok`, `dissect`, `json`, `kv`, `csv`, `date`, `user_agent` |
| Поля | `set`, `remove`, `rename`, `convert`, `copy` |
| Строки | `lowercase`, `uppercase`, `trim`, `split`, `join`, `gsub` |
| Управление | `pipeline`, `foreach`, `drop`, `fail`, `script` |
| Обогащение | `ip2geo`, `text_embedding` |

`dissect` проще и быстрее `grok`, когда формат строго фиксирован.

## Search pipelines

```python
client.index(index="goods", body={"name": "pen", "visible": True}, refresh=True)
client.index(index="goods", body={"name": "secret pen", "visible": False}, refresh=True)
client.transport.perform_request("PUT", "/_search/pipeline/only-visible", body={
    "request_processors": [{"filter_query": {"query": {"term": {"visible": True}}}}],
    "response_processors": [{"rename_field": {"field": "name", "target_field": "title"}}]})
r = client.search(index="goods", params={"search_pipeline": "only-visible"})
print([h["_source"] for h in r["hits"]["hits"]])
print(len(client.search(index="goods")["hits"]["hits"]))
```

```text
[{'visible': True, 'title': 'pen'}]
2
```

Search pipeline меняет запрос или ответ на стороне кластера. Это не защита доступа: запрос без параметра видит всё (см. [модуль 11](../11-security/overview.ru.md)).

## Data Prepper

Отдельный сервис, принимающий данные (HTTP, OpenTelemetry, Kafka, S3 и другие), обрабатывающий их и отправляющий в OpenSearch:

```yaml
log-pipeline:
  source:
    http:
      ssl: false
  processor:
    - grok:
        match:
          log: ["%{COMMONAPACHELOG}"]
  sink:
    - opensearch:
        hosts: ["https://opensearch:9200"]
        index: apache-logs
```

> ⚠️ Проверить: Data Prepper не запускался; конфигурация составлена по документации.

## Наблюдение и подвохи

```python
for message in ("10.0.0.5 GET /a 200 1", "garbage"):
    try:
        client.index(index="logs", body={"message": message}, params={"pipeline": "access"})
    except Exception:
        pass
s = client.nodes.stats(metric="ingest")["nodes"]
pipeline = next(iter(s.values()))["ingest"]["pipelines"]["access"]
print("count > 0:", pipeline["count"] > 0, "failed > 0:", pipeline["failed"] > 0)
```

```text
count > 0: True failed > 0: True
```

- Растущий `failed` означает, что формат источника изменился.
- Удаление конвейера, назначенного по умолчанию, ломает запись в индекс.
- Конвейер выполняется при `index`, `create` и bulk; для `update` по частичному документу он не применяется.
- Изменение конвейера не пересчитывает уже записанные документы.
- Тяжёлые grok-шаблоны заметно нагружают узлы — выделяйте ingest-роли при больших объёмах.

## Вопросы с собеседований

<details><summary>1. Зачем `_simulate`?</summary>

Проверить конвейер без записи.

→ [основы](basics.ru.md#проверка-через-simulate)

</details>

<details><summary>2. Как получить число из grok?</summary>

Указать тип: `%{NUMBER:ms:int}`.

→ [основы](basics.ru.md#использование)

</details>

<details><summary>3. Что с остальными документами bulk при ошибке одного?</summary>

Они записываются.

→ [продвинутая](advanced.ru.md#что-происходит-при-ошибке)

</details>

<details><summary>4. Как не потерять неразобранные документы?</summary>

`on_failure` с записью в другой индекс.

→ [продвинутая](advanced.ru.md#on_failure)

</details>

<details><summary>5. Что делает `drop`?</summary>

Отбрасывает документ.

→ [продвинутая](advanced.ru.md#условия-и-скрипты)

</details>

<details><summary>6. Чем `final_pipeline` отличается от `default_pipeline`?</summary>

Выполняется всегда и не отключается запросом.

→ [продвинутая](advanced.ru.md#конвейер-по-умолчанию)

</details>

<details><summary>7. Когда `dissect` вместо `grok`?</summary>

При фиксированном формате.

→ [эксперт](expert.ru.md#основные-процессоры)

</details>

<details><summary>8. Является ли search pipeline защитой?</summary>

Нет.

→ [эксперт](expert.ru.md#search-pipelines)

</details>

<details><summary>9. Для чего Data Prepper?</summary>

Приём и обработка вне узлов кластера.

→ [эксперт](expert.ru.md#data-prepper)

</details>

<details><summary>10. Пересчитает ли изменение конвейера старые документы?</summary>

Нет, нужен reindex или update by query.

→ [эксперт](expert.ru.md#наблюдение-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [02 · Отображения и анализ](../../modules/02-mappings-and-analysis/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)

## Источники

- [Ingest pipelines](https://docs.opensearch.org/latest/ingest-pipelines/)
- [Ingest processors](https://docs.opensearch.org/latest/ingest-pipelines/processors/index-processors/)
- [Handling pipeline failures](https://docs.opensearch.org/latest/ingest-pipelines/pipeline-failures/)
- [Search pipelines](https://docs.opensearch.org/latest/search-plugins/search-pipelines/index/)
- [Data Prepper](https://docs.opensearch.org/latest/data-prepper/)

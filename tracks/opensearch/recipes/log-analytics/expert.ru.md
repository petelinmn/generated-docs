---
title: "Аналитика логов: экспертная теория"
lang: ru
track: opensearch
kind: recipe
doc: expert
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Аналитика логов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что нельзя делать с потоком

```python
from opensearchpy.exceptions import RequestError

first = client.indices.get_data_stream(name="logs-app")["data_streams"][0]["indices"][0]["index_name"]
try:
    client.index(index="logs-app", id="1", body={"line": "x"})
except RequestError as e:
    print(e.status_code, e.info["error"]["type"])
try:
    client.indices.delete(index=client.indices.get_data_stream(name="logs-app")["data_streams"][0]["indices"][-1]["index_name"])
except RequestError as e:
    print(e.status_code, e.info["error"]["reason"][:60])
```

```text
400 illegal_argument_exception
400 index [.ds-logs-app-000003] is the write index for data stre
```

Запись с заданным `_id` обычной операцией `index` отклонена, как и удаление текущего write index. Изменить или удалить отдельное событие можно только напрямую в backing index или через `_delete_by_query`.

## Произвольный контекст

```python
client.index(index="logs-app", body={"line": "2026-12-07T11:01:00Z billing 200 5 /api/pay",
                                     "context": {"user": {"id": "u-42"}, "trace": "abc"}}, params={"refresh": "true"})
r = client.search(index="logs-app", body={"query": {"term": {"context.user.id": "u-42"}}})
print(r["hits"]["total"]["value"])
mapping = client.indices.get_mapping(index="logs-app")
print(sorted({k for m in mapping.values() for k in m["mappings"]["properties"]}))
```

```text
1
['@timestamp', 'context', 'level', 'message', 'ms', 'path', 'service', 'status']
```

Тысячи разных ключей в `context` не разрастаются в отображении. Платой служит то, что значения ведут себя как `keyword`: без полнотекстового анализа и числовых диапазонов.

## Оценка объёмов

```python
daily_gb, retention_days, replicas, index_overhead, headroom = 100, 14, 1, 1.1, 0.75

stored = daily_gb * index_overhead * (1 + replicas) * retention_days
print(f"on disk: {stored:,.0f} GB")
print(f"disk to provision: {stored / headroom:,.0f} GB")
print(f"primary shards per day at 30 GB each: {-(-daily_gb * index_overhead // 30):.0f}")
```

```text
on disk: 3,080 GB
disk to provision: 4,107 GB
primary shards per day at 30 GB each: 4
```

Коэффициенты (раздувание при индексации, запас под watermark и слияния) — предположения: измерьте на своих логах. Держите шард логов примерно 30–50 ГБ.

## Доставка и эксплуатация

- Приложение пишет в stdout или файл; агент (Fluent Bit, Vector, Data Prepper) доставляет с буфером и повторами. Приложение не должно зависеть от доступности OpenSearch.
- Для пиков и нескольких потребителей между агентом и кластером ставят [Kafka](../../../kafka/overview.ru.md).
- Увеличьте `refresh_interval` (например, `30s`) для тяжёлой записи.
- Пароли, токены и персональные данные вырезайте до отправки; доступ ограничьте ролями.
- Мониторьте сам конвейер: отставание, отклонённые документы, долю `unparsed`.
- Сэмплируйте или понижайте уровень шумных сервисов: хранение логов часто дороже самих сервисов.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает `dynamic: false`?</summary>

Не индексирует неизвестные поля.

→ [основы](basics.ru.md#шаблон-и-data-stream)

</details>

<details><summary>2. Какая операция записи нужна в data stream?</summary>

`create`.

→ [основы](basics.ru.md#запись)

</details>

<details><summary>3. Почему всегда фильтр по времени?</summary>

Отсекает лишние данные и шарды.

→ [основы](basics.ru.md#поиск-по-сообщению)

</details>

<details><summary>4. Почему p99, а не среднее?</summary>

Среднее скрывает хвост.

→ [продвинутая](advanced.ru.md#перцентили)

</details>

<details><summary>5. Что делать с неразобранными строками?</summary>

Сохранять с пометкой и следить.

→ [продвинутая](advanced.ru.md#разбор-на-входе)

</details>

<details><summary>6. Куда пишет data stream после rollover?</summary>

В новый backing index.

→ [продвинутая](advanced.ru.md#rollover)

</details>

<details><summary>7. Почему после rollover пропал разбор строк?</summary>

Настройка не была в шаблоне.

→ [продвинутая](advanced.ru.md#настройки-после-rollover)

</details>

<details><summary>8. Чем удалять старые логи?</summary>

Удалением индексов через ISM.

→ [продвинутая](advanced.ru.md#политика-хранения)

</details>

<details><summary>9. Можно ли удалить write index?</summary>

Нет.

→ [эксперт](expert.ru.md#что-нельзя-делать-с-потоком)

</details>

<details><summary>10. Чего не умеет `flat_object`?</summary>

Анализ текста и числовые диапазоны.

→ [эксперт](expert.ru.md#произвольный-контекст)

</details>

<details><summary>11. Зачем агент между приложением и кластером?</summary>

Буфер и повторы.

→ [эксперт](expert.ru.md#доставка-и-эксплуатация)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [13 · Приём данных](../../modules/13-ingest-pipelines/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.ru.md)
- [Kubernetes: наблюдаемость](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
- [ISM policies](https://docs.opensearch.org/latest/im-plugin/ism/policies/)
- [Date histogram aggregation](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
- [Flat object field type](https://docs.opensearch.org/latest/mappings/supported-field-types/flat-object/)

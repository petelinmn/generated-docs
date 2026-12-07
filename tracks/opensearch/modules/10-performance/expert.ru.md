---
title: "Производительность: экспертная теория"
lang: ru
track: opensearch
kind: module
doc: expert
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Индексация

```console
PUT /events/_settings
{
  "index": {
    "refresh_interval": "30s"
  }
}
```

```json
{
  "acknowledged": true
}
```

| Настройка при загрузке | Эффект |
|---|---|
| bulk пачками по несколько мегабайт | меньше накладных расходов |
| больший `refresh_interval` или `-1` | меньше мелких сегментов |
| `number_of_replicas: 0` на время разовой загрузки | вдвое меньше работы, но без копий |
| автоматические `_id` | без проверки существования |
| несколько параллельных клиентов | загрузка всех шардов |

Размер пачки подбирают измерением; при 429 уменьшают параллелизм и повторяют с задержкой.

## Сегменты

```python
client.indices.create(index="seg", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0}})
for i in range(5):
    client.index(index="seg", body={"n": i}, refresh=True)


def segments():
    return len(client.cat.segments(index="seg", format="json"))


print("before:", segments())
client.indices.forcemerge(index="seg", max_num_segments=1)
client.indices.refresh(index="seg")
print("after:", segments())
```

```text
before: 5
after: 1
```

`_forcemerge` имеет смысл только для индексов, в которые больше не пишут: слияние дорого, а на активном индексе огромные сегменты накапливают удалённые документы.

## Узел

```console
PUT /events/_settings
{
  "index": {
    "search": {
      "slowlog": {
        "threshold": {
          "query": {
            "warn": "1s",
            "info": "200ms"
          }
        }
      }
    }
  }
}
```

```json
{
  "acknowledged": true
}
```

```python
for row in client.cat.thread_pool(thread_pool_patterns="search,write", format="json", h="name,type,size,queue_size,rejected"):
    print(row["name"], row["type"], "queue_size", row["queue_size"], "rejected", row["rejected"])
```

```text
search resizable queue_size 1000 rejected 0
write fixed queue_size 10000 rejected 0
```

- Heap — не больше половины памяти и ниже порога сжатых указателей (около 32 ГБ); остальное нужно page cache.
- Swap отключают.
- Слишком много мелких шардов расходуют heap.
- `GET /_nodes/hot_threads` показывает, чем занят процессор.
- Отказы (`rejected`) и срабатывания circuit breaker — признаки перегрузки.

> ⚠️ Проверить: рекомендации по heap и настройкам индексации взяты из документации; их эффект на этом стенде не измерялся.

## Вопросы с собеседований

<details><summary>1. Чем `filter` отличается от `must`?</summary>

Не считает оценку и кэшируется.

→ [основы](basics.ru.md#фильтры-вместо-оценки)

</details>

<details><summary>2. Что означает `relation: gte`?</summary>

Найдено не меньше указанного числа.

→ [основы](basics.ru.md#сколько-всего-найдено)

</details>

<details><summary>3. Почему нельзя `from: 10000`?</summary>

Предел `index.max_result_window`.

→ [основы](basics.ru.md#постраничность)

</details>

<details><summary>4. Что показывает profile?</summary>

Дерево запроса и время узлов.

→ [продвинутая](advanced.ru.md#профилировщик)

</details>

<details><summary>5. Когда работает request cache?</summary>

Для повторных запросов с `size: 0` на неизменившихся данных.

→ [продвинутая](advanced.ru.md#кэши)

</details>

<details><summary>6. Как агрегировать строковое поле?</summary>

По `keyword`.

→ [продвинутая](advanced.ru.md#агрегации-по-text)

</details>

<details><summary>7. Что ускоряет разовую загрузку?</summary>

Bulk, редкий refresh, нулевые реплики на время.

→ [эксперт](expert.ru.md#индексация)

</details>

<details><summary>8. Когда делать forcemerge?</summary>

Только для неизменяемых индексов.

→ [эксперт](expert.ru.md#сегменты)

</details>

<details><summary>9. Почему не отдавать всю память heap?</summary>

Нужен page cache.

→ [эксперт](expert.ru.md#узел)

</details>

<details><summary>10. Что значат rejected в пуле?</summary>

Очередь переполнена, узел перегружен.

→ [эксперт](expert.ru.md#узел)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- модуль 12 дорожной карты (Мониторинг и резервные копии)
- [PostgreSQL: производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)

## Источники

- [Query and filter context](https://docs.opensearch.org/latest/query-dsl/query-filter-context/)
- [Paginate results](https://docs.opensearch.org/latest/search-plugins/searching-data/paginate/)
- [Profile API](https://docs.opensearch.org/latest/api-reference/search-apis/profile/)
- [Index request cache](https://docs.opensearch.org/latest/search-plugins/caching/request-cache/)
- [Search shard slow logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Tuning for indexing speed](https://docs.opensearch.org/latest/tuning-your-cluster/performance/)

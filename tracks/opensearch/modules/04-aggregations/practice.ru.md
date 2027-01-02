---
title: "Практикум: Агрегации"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 04-aggregations
part: 1
tags: [aggregations, buckets, metrics, cardinality, composite-aggregation]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Агрегации

🌐 **Русский** · [English](practice.en.md)

На таблице продаж строятся сводки: по городам, по месяцам, вложенные и с вычислением поверх результатов.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker и около 1,5 ГБ свободной памяти. Узел работает в отдельном контейнере `os-practice` без открытых портов, защита отключена: такой узел годится только для учёбы.

```bash
docker run -d --name os-practice -e discovery.type=single-node -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
os() { docker exec -i os-practice curl -s -X "$1" "localhost:9200$2" -H 'Content-Type: application/json' ${3:+-d "$3"}; echo; }
bulk() { docker exec -i os-practice curl -s -X POST "localhost:9200/$1/_bulk?refresh=true&filter_path=errors,items.*.status" -H 'Content-Type: application/x-ndjson' --data-binary @- | grep -oE '"errors":[a-z]+|"status":[0-9]+' | sort | uniq -c; }
why() { grep -oE '"reason":"[^"]*' | head -1 | cut -d'"' -f4 | cut -c1-140; }
until os GET '/_cluster/health?filter_path=status' | grep -qE 'green|yellow'; do sleep 2; done
os GET '/?filter_path=version.number'
```

```text
{
  "version" : {
    "number" : "3.10.1"
  }
}
```

Функция `os` отправляет запрос: метод, путь и тело. Функция `bulk` загружает пакет документов и печатает, сколько их принято, а `why` оставляет от ответа с ошибкой только причину. Параметр `filter_path` оставляет в ответе только названные поля.

```bash
os PUT /sales '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"city":{"type":"keyword"},"product":{"type":"keyword"},"price":{"type":"double"},"qty":{"type":"integer"},"day":{"type":"date"}}}}'
{ while read -r city product price qty day; do echo '{"index":{}}'; echo "{\"city\":\"$city\",\"product\":\"$product\",\"price\":$price,\"qty\":$qty,\"day\":\"$day\"}"; done <<'EOT'
Riga mug 10 2 2026-01-05
Riga lamp 30 1 2026-01-20
Riga mug 10 5 2026-03-02
Oslo mug 12 1 2026-01-11
Oslo desk 100 1 2026-03-15
Oslo lamp 35 2 2026-03-16
Bern desk 120 1 2026-03-30
EOT
} | bulk sales
agg() { docker exec -i os-practice curl -s "localhost:9200/sales/_search?size=0&format=yaml&filter_path=aggregations" -H 'Content-Type: application/json' -d "$1" | grep -vE '^---|^aggregations|doc_count_error|sum_other|buckets:|  key: [0-9]{12}' | tr -d '"'; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"sales"}
      1 "errors":false
      7 "status":201
```

## Часть 1. Числа

```bash
agg '{"aggs":{"price":{"stats":{"field":"price"}},"cities":{"cardinality":{"field":"city"}}}}'
```

```text
  cities:
    value: 3
  price:
    count: 7
    min: 10.0
    max: 120.0
    avg: 45.285714285714285
    sum: 317.0
```

## Часть 2. Группы

```bash
agg '{"aggs":{"by_city":{"terms":{"field":"city"},"aggs":{"items":{"sum":{"field":"qty"}}}}}}'
agg '{"aggs":{"by_city":{"terms":{"field":"city","order":{"items":"desc"}},"aggs":{"items":{"sum":{"field":"qty"}}}}}}' | grep key
```

```text
  by_city:
    - key: Oslo
      doc_count: 3
      items:
        value: 4.0
    - key: Riga
      doc_count: 3
      items:
        value: 8.0
    - key: Bern
      doc_count: 1
      items:
        value: 1.0
    - key: Riga
    - key: Oslo
    - key: Bern
```

**Проверка:** по умолчанию группы стоят по числу документов; во втором ответе — по сумме `items`.

## Часть 3. Месяцы

```bash
agg '{"aggs":{"by_month":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"}}}}'
```

```text
  by_month:
    - key_as_string: 2026-01
      doc_count: 3
    - key_as_string: 2026-02
      doc_count: 0
    - key_as_string: 2026-03
      doc_count: 4
```

**Проверка:** в феврале продаж не было, но корзина есть, с нулём: график не потеряет месяц.

## Часть 4. Фильтр и сводка

Запрос ограничивает документы для агрегаций, `post_filter` — только для списка найденного.

```bash
agg '{"query":{"term":{"product":"mug"}},"aggs":{"by_city":{"terms":{"field":"city"}}}}'
agg '{"post_filter":{"term":{"product":"mug"}},"aggs":{"by_product":{"terms":{"field":"product"}}}}'
```

```text
  by_city:
    - key: Riga
      doc_count: 2
    - key: Oslo
      doc_count: 1
  by_product:
    - key: mug
      doc_count: 3
    - key: desk
      doc_count: 2
    - key: lamp
      doc_count: 2
```

**Проверка:** с `post_filter` сводка считает все товары: так в магазине показывают количество рядом с каждым фильтром.

## Часть 5. Расчёт поверх сводки

```bash
agg '{"aggs":{"by_month":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"},"aggs":{"items":{"sum":{"field":"qty"}},"running":{"cumulative_sum":{"buckets_path":"items"}}}},"best":{"max_bucket":{"buckets_path":"by_month>items"}}}}' | grep -vE '^ +(key_as|doc)' 
```

```text
  by_month:
    - key_as_string: 2026-01
      items:
        value: 4.0
      running:
        value: 4.0
    - key_as_string: 2026-02
      items:
        value: 0.0
      running:
        value: 4.0
    - key_as_string: 2026-03
      items:
        value: 9.0
      running:
        value: 13.0
  best:
    value: 9.0
    keys:
    - 2026-03
```

## Часть 6. Агрегация по text

```bash
os PUT '/notes/_doc/1?refresh=true&filter_path=result' '{"tag":"red mug"}'
os GET '/notes/_search?size=0' '{"aggs":{"t":{"terms":{"field":"tag"}}}}' | why
os GET '/notes/_search?size=0&filter_path=aggregations.t.buckets.key' '{"aggs":{"t":{"terms":{"field":"tag.keyword"}}}}'
```

```text
{"result":"created"}
Text fields are not optimised for operations that require per-document field data like aggregations and sorting, so these operations are dis
{"aggregations":{"t":{"buckets":[{"key":"red mug"}]}}}
```

**Проверка:** по полю `text` группировать нельзя, для этого есть `keyword`.

## Убрать за собой

```bash
docker rm -f -v os-practice
```

```text
os-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)

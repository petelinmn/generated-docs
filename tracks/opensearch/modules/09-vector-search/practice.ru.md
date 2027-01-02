---
title: "Практикум: Векторный и гибридный поиск"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 09-vector-search
part: 2
tags: [vector-search, knn, embeddings, hybrid-search, hnsw]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Векторный и гибридный поиск

🌐 **Русский** · [English](practice.en.md)

Товары описаны тремя числами вместо настоящих векторов модели: так видно, почему ближайшие находятся именно такими. Затем добавляются фильтр и сочетание с поиском по словам.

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

## Часть 1. Индекс с векторами

Числа означают «техника», «мебель», «еда».

```bash
os PUT /items '{"settings":{"index.knn":true,"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"title":{"type":"text"},"category":{"type":"keyword"},"price":{"type":"integer"},"v":{"type":"knn_vector","dimension":3,"space_type":"l2","method":{"name":"hnsw","engine":"lucene"}}}}}'
bulk items <<'EOT'
{"index":{"_id":"1"}}
{"title":"wireless mouse","category":"tech","price":20,"v":[0.9,0.1,0.0]}
{"index":{"_id":"2"}}
{"title":"wired keyboard","category":"tech","price":35,"v":[0.7,0.3,0.0]}
{"index":{"_id":"3"}}
{"title":"office chair","category":"furniture","price":120,"v":[0.0,0.9,0.1]}
{"index":{"_id":"4"}}
{"title":"standing desk","category":"furniture","price":300,"v":[0.1,0.8,0.2]}
{"index":{"_id":"5"}}
{"title":"coffee beans","category":"food","price":15,"v":[0.0,0.1,0.9]}
{"index":{"_id":"6"}}
{"title":"mouse pad","category":"tech","price":8,"v":[0.8,0.2,0.1]}
EOT
near() { docker exec -i os-practice curl -s "localhost:9200/items/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.title${2}" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"items"}
      1 "errors":false
      6 "status":201
```

## Часть 2. Ближайшие

```bash
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}}}'
awk 'BEGIN{d=(0.9-0.85)^2+(0.1-0.15)^2; printf "1/(1+distance^2) for the mouse = %.4f\n", 1/(1+d)}'
```

```text
_score: 0.99502486 title: wireless mouse
_score: 0.9852217 title: mouse pad
_score: 0.95693785 title: wired keyboard
1/(1+distance^2) for the mouse = 0.9950
```

**Проверка:** оценка — это `1 / (1 + расстояние²)`: посчитанная вручную совпала с ответом.

## Часть 3. Фильтр

```bash
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3,"filter":{"range":{"price":{"lte":15}}}}}}}'
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}},"post_filter":{"range":{"price":{"lte":15}}}}'
```

```text
_score: 0.9852217 title: mouse pad
_score: 0.39447734 title: coffee beans
_score: 0.9852217 title: mouse pad
```

**Проверка:** фильтр внутри `knn` нашёл всё подходящее; `post_filter` отсеял уже найденную тройку, поэтому ответов меньше.

## Часть 4. Неверная размерность

```bash
os PUT /items/_doc/7 '{"title":"bad","v":[1,2]}' | why
```

```text
failed to parse field [v] of type [knn_vector] in document with id '7'. Preview of field's value: 'null'
```

## Часть 5. Слова и смысл вместе

Конвейер приводит оценки двух запросов к одному масштабу и складывает их с весами.

```bash
os PUT /_search/pipeline/hybrid '{"phase_results_processors":[{"normalization-processor":{"normalization":{"technique":"min_max"},"combination":{"technique":"arithmetic_mean","parameters":{"weights":[0.3,0.7]}}}}]}'
near '{"size":4,"query":{"match":{"title":"mouse"}}}'
near '{"size":4,"query":{"hybrid":{"queries":[{"match":{"title":"mouse"}},{"knn":{"v":{"vector":[0.75,0.25,0.0],"k":4}}}]}}}' '&search_pipeline=hybrid'
```

```text
{"acknowledged":true}
_score: 0.46800882 title: wireless mouse
_score: 0.46800882 title: mouse pad
_score: 0.9839837 title: mouse pad
_score: 0.937774 title: wireless mouse
_score: 0.7 title: wired keyboard
_score: 7.0000003E-4 title: standing desk
```

**Проверка:** поиск по слову не нашёл клавиатуру, а общий список её содержит: она близка по вектору.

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

---
title: "Словарь терминов: OpenSearch"
lang: ru
track: opensearch
kind: track
doc: glossary
slug: opensearch
tags: [opensearch, glossary]
versions: "OpenSearch 3.10; Python opensearch-py 3.2"
status: draft
updated: 2026-12-09
---

# Словарь терминов: OpenSearch

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Индекс

<!-- match: ~индекс, ~индекса, ~индексы, ~индексов, ~индексу, ~индексом, ~индексе, ~index, ~indices, ~indexes -->

Логическая коллекция документов, разбитая на шарды; примерно аналог таблицы в реляционной БД. [Подробнее](modules/01-opensearch-basics/basics.ru.md)

## Документ

<!-- match: ~документ, ~документа, ~документы, ~документов, ~документу, ~документом, ~документе, ~document, ~documents -->

Единица данных в индексе — JSON-объект с идентификатором. [Подробнее](modules/01-opensearch-basics/basics.ru.md)

## Шард

<!-- match: шард, шарда, шарды, шардов, шарду, шардом, шарде, shard, shards -->

Часть индекса — отдельный индекс Lucene; поиск идёт по всем шардам параллельно. [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Реплика

<!-- match: реплика, реплики, реплик, реплике, реплику, репликой, replica, replicas -->

Копия шарда на другом узле: даёт отказоустойчивость и ускоряет чтение. [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Lucene

<!-- match: lucene -->

Библиотека полнотекстового поиска, на которой построены шарды OpenSearch. [Подробнее](modules/01-opensearch-basics/basics.ru.md)

## Инвертированный индекс

<!-- match: инвертированный индекс, инвертированного индекса, инвертированному индексу, инвертированным индексом, inverted index -->

Структура «термин → список документов»: позволяет быстро находить документы по словам. [Подробнее](modules/01-opensearch-basics/basics.ru.md)

## Маппинг

<!-- match: маппинг, маппинга, маппинги, маппингов, маппингу, маппингом, mapping, mappings -->

Схема индекса: типы полей и способ их индексации. [Подробнее](modules/02-mappings-and-analysis/basics.ru.md)

## Анализатор

<!-- match: анализатор, анализатора, анализаторы, анализаторов, анализатору, анализатором, analyzer, analyzers -->

Цепочка «символьные фильтры → токенайзер → фильтры токенов», превращающая текст в термины. [Подробнее](modules/02-mappings-and-analysis/basics.ru.md)

## Токенайзер

<!-- match: токенайзер, токенайзера, токенайзеры, tokenizer, tokenizers -->

Часть анализатора, которая разбивает текст на токены. [Подробнее](modules/02-mappings-and-analysis/basics.ru.md)

## Тип text и keyword

<!-- match: `text`, `keyword`, keyword-поле, text-поле -->

`text` анализируется для полнотекстового поиска; `keyword` хранится как есть для точного совпадения, сортировки и агрегаций. [Подробнее](modules/02-mappings-and-analysis/basics.ru.md)

## Query DSL

<!-- match: query dsl -->

JSON-язык запросов OpenSearch: `match`, `term`, `bool` и другие. [Подробнее](modules/03-search-queries/basics.ru.md)

## Bool-запрос

<!-- match: bool-запрос, bool-запроса, bool query, bool queries, `bool` -->

Комбинирует запросы через `must`, `should`, `filter` и `must_not`. [Подробнее](modules/03-search-queries/basics.ru.md)

## Релевантность

<!-- match: релевантность, релевантности, релевантностью, релевантный, релевантные, relevance, relevancy -->

Насколько документ подходит запросу; в OpenSearch выражается оценкой `_score`. [Подробнее](modules/06-relevance-tuning/basics.ru.md)

## BM25

<!-- match: =BM25, bm25 -->

Функция оценки по умолчанию: учитывает частоту термина, редкость термина и длину поля. [Подробнее](modules/06-relevance-tuning/basics.ru.md)

## Агрегация

<!-- match: агрегация, агрегации, агрегаций, агрегацию, агрегацией, агрегациям, aggregation, aggregations -->

Вычисление над результатами поиска: группы (buckets), метрики, конвейерные расчёты. [Подробнее](modules/04-aggregations/basics.ru.md)

## Bulk API

<!-- match: bulk api, `_bulk`, bulk-запрос -->

Один запрос для пакета операций индексации, обновления или удаления — основной способ быстро загружать данные. [Подробнее](modules/05-indexing-at-scale/basics.ru.md)

## Refresh

<!-- match: refresh, refresh_interval -->

Операция, делающая записанные документы видимыми для поиска; по умолчанию раз в секунду. [Подробнее](modules/05-indexing-at-scale/basics.ru.md)

## Сегмент

<!-- match: сегмент, сегмента, сегменты, сегментов, сегменту, сегментом, сегменте, segment, segments -->

Неизменяемый файл индекса внутри шарда; сегменты сливаются в фоне. [Подробнее](modules/05-indexing-at-scale/basics.ru.md)

## Translog

<!-- match: translog, журнал транзакций -->

Журнал последних операций шарда, из которого данные восстанавливаются после сбоя до следующего сброса на диск. [Подробнее](modules/05-indexing-at-scale/basics.ru.md)

## Кластер

<!-- match: ~кластер, ~кластера, ~кластеры, ~кластеров, ~кластеру, ~кластером, ~кластере, ~cluster, ~clusters -->

Группа узлов OpenSearch, которая вместе хранит данные и обрабатывает запросы. [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Узел

<!-- match: ~узел, ~узла, ~узлы, ~узлов, ~узлу, ~узлом, ~узле, ~node, ~nodes -->

Один экземпляр OpenSearch в кластере; бывает cluster manager, data, ingest и т. д. [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Cluster manager

<!-- match: cluster manager, cluster_manager, мастер-узел -->

Узел, который управляет состоянием кластера: создаёт индексы, размещает шарды (ранее master). [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Состояние кластера

<!-- match: cluster health, состояние кластера, `green`, `yellow` -->

Статус `green`, `yellow` или `red`: все шарды размещены / нет реплик / нет первичных шардов. [Подробнее](modules/07-cluster-and-shards/basics.ru.md)

## Управление жизненным циклом индекса

<!-- match: index state management, ism, жизненный цикл индекса -->

Политики плагина, которые автоматически переводят индекс между состояниями: rollover, закрытие, удаление. [Подробнее](modules/08-index-lifecycle/basics.ru.md)

## Rollover

<!-- match: rollover -->

Создание нового индекса по достижении размера, возраста или числа документов. [Подробнее](modules/08-index-lifecycle/basics.ru.md)

## Алиас

<!-- match: алиас, алиаса, алиасы, алиасов, алиасу, алиасом, alias, aliases -->

Постоянное имя, указывающее на один или несколько индексов; позволяет менять индексы без изменения клиентов. [Подробнее](modules/08-index-lifecycle/basics.ru.md)

## Векторный поиск

<!-- match: векторный поиск, векторного поиска, векторному поиску, vector search, k-nn, knn, `knn_vector` -->

Поиск ближайших по расстоянию векторов (эмбеддингов), а не по словам. [Подробнее](modules/09-vector-search/basics.ru.md)

## HNSW

<!-- match: =HNSW, hnsw -->

Графовый алгоритм приближённого поиска ближайших соседей: быстрый, но с настраиваемой точностью. [Подробнее](modules/09-vector-search/basics.ru.md)

## Эмбеддинг

<!-- match: эмбеддинг, эмбеддинга, эмбеддинги, эмбеддингов, embedding, embeddings -->

Числовой вектор, представляющий смысл текста или другого объекта. [Подробнее](modules/09-vector-search/basics.ru.md)

## Ingest pipeline

<!-- match: ingest pipeline, ingest pipelines, ingest-конвейер, процессор ingest -->

Цепочка процессоров, которая преобразует документ перед индексацией. [Подробнее](modules/13-ingest-pipelines/basics.ru.md)

## Снимок

<!-- match: снимок, снимка, снимки, снимков, снимку, снимком, snapshot, snapshots -->

Резервная копия индексов или состояния кластера в репозитории (S3, файловая система). [Подробнее](modules/12-monitoring-and-snapshots/basics.ru.md)

## Security plugin

<!-- match: security plugin, плагин безопасности -->

Плагин аутентификации, авторизации по ролям и шифрования TLS. [Подробнее](modules/11-security/basics.ru.md)

## Роль

<!-- match: ~роль, ~роли, ~ролей, ~роль, ~ролью, ~ролям, ~role, ~roles -->

Набор разрешений на кластер и индексы, который назначается пользователям через сопоставление ролей. [Подробнее](modules/11-security/basics.ru.md)

## Elasticsearch

<!-- match: elasticsearch -->

Проект, от которого OpenSearch был ответвлён; API во многом совместимы, но расходятся в новых возможностях. [Подробнее](modules/15-elasticsearch/basics.ru.md)

## Scroll и search_after

<!-- match: scroll, search_after, `search_after`, `scroll` -->

Способы глубокой постраничной выборки без дорогого `from`/`size`. [Подробнее](modules/05-indexing-at-scale/basics.ru.md)

## Fielddata и doc values

<!-- match: doc values, doc_values, fielddata -->

Колоночная структура на диске, из которой берутся значения для сортировки и агрегаций; `fielddata` — аналог для `text` в памяти. [Подробнее](modules/04-aggregations/basics.ru.md)

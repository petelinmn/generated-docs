---
title: "Гибридный поиск: продвинутая теория"
lang: ru
track: opensearch
kind: recipe
doc: advanced
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-08
---

# Гибридный поиск: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Два способа слияния

```python
def pipeline(name, processor):
    client.transport.perform_request("PUT", "/_search/pipeline/" + name,
                                     body={"phase_results_processors": [processor]})


pipeline("weighted", {"normalization-processor": {
    "normalization": {"technique": "min_max"},
    "combination": {"technique": "arithmetic_mean", "parameters": {"weights": [0.3, 0.7]}}}})
pipeline("rrf", {"score-ranker-processor": {"combination": {"technique": "rrf"}}})

for q in ("E1042", "I cannot remember my login secret", "get my money back"):
    print(q)
    for name in ("weighted", "rrf"):
        print("   ", f"{name:9}", top(hybrid(q), search_pipeline=name))
```

```text
E1042
    weighted  ['e1042', 'refund', 'offline']
    rrf       ['e1042', 'refund', 'offline']
I cannot remember my login secret
    weighted  ['reset', 'lock', 'delete']
    rrf       ['reset', 'lock', 'delete']
get my money back
    weighted  ['refund', 'lock', 'reset']
    rrf       ['refund', 'lock', 'reset']
```

`weighted` приводит оценки каждого подзапроса к шкале 0…1 и берёт взвешенное среднее (веса в порядке подзапросов). `rrf` учитывает только позиции: он устойчив к выбросам, но не различает «чуть лучше» и «намного лучше».

## Фильтры

```python
q = "files without a connection"
body = hybrid(q)
body["hybrid"]["filter"] = {"term": {"product": "mobile"}}
print(top(body, search_pipeline="rrf"))
```

```text
['offline', 'e1042']
```

Фильтр должен действовать на оба подзапроса. Общий `filter` внутри `hybrid` делает это сам; фильтр через `post_filter` применился бы после отбора `k` соседей и мог бы оставить пустую выдачу.

## Измерение качества

```python
judged = {"E1042": "e1042", "I cannot remember my login secret": "reset", "get my money back": "refund",
          "where are my bills": "invoice", "too many wrong passwords": "lock", "remove my profile": "delete"}


def evaluate(search):
    reciprocal, first = 0.0, 0
    for q, wanted in judged.items():
        ids = search(q)
        if wanted in ids:
            reciprocal += 1 / (ids.index(wanted) + 1)
            first += ids[0] == wanted
    return f"MRR@3={reciprocal / len(judged):.2f} first={first}/{len(judged)}"


print("text    ", evaluate(lambda q: top(text_query(q))))
print("vector  ", evaluate(lambda q: top(vector_query(q))))
print("weighted", evaluate(lambda q: top(hybrid(q), search_pipeline="weighted")))
print("rrf     ", evaluate(lambda q: top(hybrid(q), search_pipeline="rrf")))
```

```text
text     MRR@3=0.50 first=3/6
vector   MRR@3=0.92 first=5/6
weighted MRR@3=0.92 first=5/6
rrf      MRR@3=0.89 first=5/6
```

MRR — среднее обратной позиции нужного документа: 1.0 значит, что он всегда первый. Здесь гибрид не обогнал чистый векторный поиск: он не «лучше по умолчанию», его преимущество надо доказать на своих данных. Шесть запросов — это иллюстрация; для решения нужны десятки или сотни реальных запросов, и на другом корпусе лидер может смениться.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Векторный поиск](../../modules/09-vector-search/overview.ru.md)
- [06 · Настройка релевантности](../../modules/06-relevance-tuning/overview.ru.md)
- [Поиск по каталогу товаров](../../recipes/product-search/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/libraries/sentence-transformers/overview.ru.md)
- [LLM: RAG по документации](../../../llm/recipes/rag-over-docs/overview.ru.md)

## Источники

- [Hybrid search](https://docs.opensearch.org/latest/vector-search/ai-search/hybrid-search/index/)
- [Score ranker processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/score-ranker-processor/)
- [Normalization processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/normalization-processor/)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)

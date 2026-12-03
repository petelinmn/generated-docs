---
title: "RAG: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# RAG: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Reranking

Быстрый поиск берёт много кандидатов (например, 20–50), затем более точная модель переупорядочивает их, и в промпт идут лучшие несколько. Это дороже на запрос, но улучшает точность.

## Оценка поиска

Поиск оценивают отдельно от ответа: для набора вопросов с известным верным документом считают долю случаев, когда он в top-k (recall@k):

```python
def recall_at_k(retrieve, cases, k):
    hits = sum(1 for q, gold in cases if gold in retrieve(q)[:k])
    return hits / len(cases)

CORPUS_ANSWERS = {"refund": "d1", "ship": "d2", "password": "d3"}

def fake_retrieve(q):
    # deterministic stand-in ranking: right doc is first for 2 of 3 queries
    order = {"refund": ["d1", "d2"], "ship": ["d3", "d2"], "password": ["d3", "d1"]}
    return order[q]

cases = [(q, d) for q, d in CORPUS_ANSWERS.items()]
print("recall@1:", round(recall_at_k(fake_retrieve, cases, 1), 2))
print("recall@2:", round(recall_at_k(fake_retrieve, cases, 2), 2))
```

```text
recall@1: 0.67
recall@2: 1.0
```

При `k=1` верный документ нашёлся в двух случаях из трёх, при `k=2` — во всех. Если recall низкий, улучшайте чанки, модель эмбеддингов или поиск, а не промпт. Оценку ответа ведут отдельно: верность источникам, полнота, корректные цитаты ([модуль 02](../02-prompt-engineering/advanced.ru.md#итерации-и-оценка)).

## Типичные сбои

| Сбой | Причина | Лечение |
|---|---|---|
| Нужного чанка нет в top-k | плохие чанки или эмбеддинги | менять разбиение, гибридный поиск |
| Чанк есть, ответ неверный | модель проигнорировала источник | явные правила, цитаты |
| Ответ по устаревшим данным | индекс не обновлён | переиндексация |
| Утечка чужих данных | нет фильтра прав | фильтры при поиске |
| Противоречащие чанки | разные версии документа | метаданные и даты |

## Сколько класть в контекст

Больше чанков повышают шанс найти нужное, но разбавляют контекст и стоят токенов ([модуль 01](../01-how-llms-work/advanced.ru.md#контекст-длина-и-внимание)). Подбирайте `k` по метрике.

## Лучшие практики

- Хранить в метаданных источник, дату и права.
- Цитаты со ссылкой на источник.
- Отказ, когда ничего не найдено.
- Регулярная оценка на наборе вопросов.

## Частые ошибки

- ❌ Чинить промптом проблему поиска → ✅ сначала recall.
- ❌ Большой `k` «на всякий случай» → ✅ подбор по метрике.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)

---
title: "RAG через Claude: экспертная теория"
lang: ru
track: claude
kind: recipe
doc: expert
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG через Claude: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Конвейер production

1. Загрузка и извлечение текста (с сохранением структуры и прав).
2. Чанкинг, метаданные: источник, версия, дата, доступ.
3. Эмбеддинги и лексический индекс; инкрементальное обновление и удаление.
4. Запрос: переписывание, фильтры по правам и метаданным.
5. Гибридный поиск, reranking, отсечка по порогу.
6. Сборка запроса: фрагменты, затем вопрос; citations.
7. Проверка ответа и логирование для оценки.

Альтернатива фиксированному конвейеру — **агентный поиск**: поиск становится инструментом, и модель сама уточняет запросы; точнее на сложных вопросах, но дороже и медленнее. Блоки `search_result` позволяют передавать результаты своего поиска с цитированием.

> ⚠️ Проверить: агентный поиск и блоки `search_result` здесь не запускались.

## Оценка

Сначала измеряют поиск: есть ли нужный фрагмент среди первых k.

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
cases = [("how many vacation days", "vacation#1"), ("until when do unused days carry over", "vacation#2"),
         ("work from abroad", "remote#2"), ("how much holiday do we have", "vacation#1")]
for k in (1, 3):
    hits = sum(expected in [c["id"] for c in index.search(q, k=k)] for q, expected in cases)
    print(f"recall@{k}: {hits}/{len(cases)}")
```

```text
recall@1: 3/4
recall@3: 3/4
```

Затем — ответы: опирается ли ответ на источники, полон ли, отказывается ли, когда ответа нет. Набор вопросов должен включать безответные.

## Подвохи

- **Устаревшие документы** в индексе дают уверенные неверные ответы.
- **Удаление права или документа** должно сразу отражаться в индексе и кэшах.
- **Инъекция из документа:** текст базы знаний недоверенный, особенно если его пишут пользователи.
- **Слишком много фрагментов** ухудшает ответ и стоит денег.
- **Citations и structured outputs** вместе не работают.
- **Оценка «на глаз»** не показывает регрессии.

## Вопросы с собеседований

<details><summary>1. Что такое RAG?</summary>

Поиск фрагментов и генерация ответа по ним.

→ [основы](basics.ru.md#документы-и-поиск)

</details>

<details><summary>2. Что делать, если поиск ничего не нашёл?</summary>

Сказать «не знаю», не выдумывать.

→ [основы](basics.ru.md#ответ-с-источниками)

</details>

<details><summary>3. Где фильтровать права доступа?</summary>

До передачи фрагментов модели.

→ [основы](basics.ru.md#права-доступа)

</details>

<details><summary>4. Слабое место поиска по словам?</summary>

Не находит синонимы и перефразировки.

→ [продвинутая](advanced.ru.md#где-ломается-поиск-по-словам)

</details>

<details><summary>5. Что такое гибридный поиск?</summary>

Объединение лексического и семантического.

→ [продвинутая](advanced.ru.md#гибридный-поиск)

</details>

<details><summary>6. Зачем перекрытие фрагментов?</summary>

Не терять факты на границе.

→ [продвинутая](advanced.ru.md#чанкинг)

</details>

<details><summary>7. Когда обойтись без RAG?</summary>

Когда корпус помещается в контекст.

→ [продвинутая](advanced.ru.md#кэш-вместо-поиска)

</details>

<details><summary>8. Что измеряет recall@k?</summary>

Долю вопросов, где нужный фрагмент в первых k.

→ [эксперт](expert.ru.md#оценка)

</details>

<details><summary>9. Зачем безответные вопросы в наборе?</summary>

Проверить, что система не выдумывает.

→ [эксперт](expert.ru.md#оценка)

</details>

<details><summary>10. Почему документы базы — недоверенные?</summary>

В них могут быть инструкции от посторонних.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [LLM: RAG](../../../llm/modules/07-rag/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)

## Источники

- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Search results blocks](https://platform.claude.com/docs/en/build-with-claude/search-results)
- [Embeddings](https://platform.claude.com/docs/en/build-with-claude/embeddings)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)

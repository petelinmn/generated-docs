---
title: "RAG через Claude"
lang: ru
track: claude
kind: recipe
doc: overview
slug: rag-with-claude
part: 3
levels: [1, 2, 3, 4]
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG через Claude

🌐 **Русский** · [English](overview.en.md)

> Рецепт: отвечать на вопросы по своим документам — найти подходящие фрагменты, дать их Claude и показать источники.

## Коротко

**RAG** (retrieval-augmented generation) — это поиск плюс генерация: документы режут на фрагменты, по вопросу отбирают самые подходящие и кладут в запрос, требуя отвечать только по ним. Качество определяет прежде всего **поиск**: если нужного фрагмента нет в запросе, модель не может ответить. Здесь поиск — маленький BM25 на чистом Python, а ответы «модели» заданы заранее; в production вместо него берут поисковый движок и эмбеддинги.

## Ключевые идеи

- Сначала проверьте, нужен ли RAG: небольшой корпус можно целиком положить в контекст и закэшировать.
- Фрагмент должен быть понятен сам по себе (заголовок вместе с абзацем).
- Права доступа фильтруются **до** модели.
- Разрешите ответ «не знаю».
- Источники показывайте пользователю.
- Поиск и ответ оценивайте раздельно.

## Минимальный пример

```python
from answer import answer
from docs import DOCS
from rag import Index, chunk
from fake import FakeAPI, message, text

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
cite = {"type": "char_location", "cited_text": "Employees get 25 days of paid vacation per year.",
        "document_index": 0, "document_title": "vacation#1", "start_char_index": 0, "end_char_index": 48}
api = FakeAPI(message([text("You get 25 days.", citations=[cite])]))
print(answer(api.client(), index, "how many vacation days"))
print([b.get("title", b.get("text")) for b in api.requests[0]["messages"][0]["content"]])
print(answer(api.client(), index, "lunch menu"))
print("requests sent:", len(api.requests))
```

```text
('You get 25 days.', ['vacation#1'])
['vacation#1', 'vacation#2', 'how many vacation days']
("I don't know: nothing relevant was found.", [])
requests sent: 1
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Корпус в десятки страниц | положить целиком + prompt caching |
| Большой или часто меняющийся корпус | RAG |
| Точные факты из таблиц | SQL-инструмент |
| Нужен только поиск документов | поисковый движок без модели |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поиск фрагментов и ответ по ним с источниками |
| [2. Продвинутая теория](advanced.ru.md) | чанкинг, гибридный поиск, citations, кэш, оценка и безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude rag-with-claude level 5` |
| 6. Тесты | пока не создан — `/learn claude rag-with-claude level 6` |

## Связанные материалы

- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [LLM: RAG](../../../llm/modules/07-rag/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)

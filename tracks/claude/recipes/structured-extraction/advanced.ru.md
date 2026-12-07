---
title: "Извлечение структурированных данных: продвинутая теория"
lang: ru
track: claude
kind: recipe
doc: advanced
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Извлечение структурированных данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Бизнес-правила

```python
def check(invoice) -> list[str]:
    """Business rules that a JSON schema cannot express."""
    problems = []
    computed = round(sum(line.qty * line.price for line in invoice.lines), 2)
    if abs(computed - invoice.total) > 0.01:
        problems.append(f"total {invoice.total} differs from the sum of lines {computed}")
    if any(line.qty <= 0 for line in invoice.lines):
        problems.append("quantity must be positive")
    if invoice.due and invoice.due < invoice.issued:
        problems.append("due date is before the issue date")
    return problems
```

## Повтор и ручная проверка

```python
from rules import check
from schema import Invoice


def extract(client, document, attempts=2):
    messages = [{"role": "user", "content": f"Extract the invoice.\n<document>{document}</document>"}]
    for _ in range(attempts):
        reply = client.messages.parse(model="claude-sonnet-5-5", max_tokens=2048,
                                      output_format=Invoice, messages=messages)
        problems = check(reply.parsed_output)
        if not problems:
            return reply.parsed_output, []
        messages += [{"role": "assistant", "content": reply.content},
                     {"role": "user", "content": "Check the document again. Problems: " + "; ".join(problems)}]
    return reply.parsed_output, problems  # send to manual review
```

```python
import json
from extract import extract
from fake import FakeAPI, message, text

def inv(total):
    return message([text(json.dumps({"number": "INV-7", "issued": "2026-11-03", "currency": "EUR",
        "lines": [{"name": "Keyboard", "qty": 2, "price": 40.0}], "total": total, "due": None}))])

api = FakeAPI(inv(8.0), inv(80.0))
invoice, problems = extract(api.client(), "...")
print(invoice.total, problems)
print(api.requests[1]["messages"][-1]["content"])

api = FakeAPI(inv(8.0), inv(8.0))
invoice, problems = extract(api.client(), "...")
print("needs review:", problems)
```

```text
80.0 []
Check the document again. Problems: total 8.0 differs from the sum of lines 80.0
needs review: ['total 8.0 differs from the sum of lines 80.0']
```

## Как писать запрос

- Документ отделяйте тегами и говорите, что внутри — данные, а не инструкции.
- Описывайте поля: формат даты, валюту, что делать, если значения нет.
- Просите `null` вместо догадки.
- Для длинных документов ставьте документ перед вопросом.
- PDF и изображения передаются блоками `document` и `image`.

## Пакетная обработка

Message Batches обрабатывают запросы асинхронно и дешевле; результаты сопоставляют по `custom_id`, порядок не гарантирован.

```python
import json

documents = {"inv-7": "...", "inv-8": "..."}
requests = [{"custom_id": key,
             "params": {"model": "claude-sonnet-5-5", "max_tokens": 2048,
                        "messages": [{"role": "user", "content": f"<document>{doc}</document>"}]}}
            for key, doc in documents.items()]
print(len(requests), [r["custom_id"] for r in requests])
print(json.dumps(requests[0])[:60] + "...")
```

```text
2 ['inv-7', 'inv-8']
{"custom_id": "inv-7", "params": {"model": "claude-sonnet-5-...
```

Дальше — `client.messages.batches.create(requests=requests)`, опрос статуса и чтение результатов; каждый элемент может завершиться успехом, ошибкой, отменой или истечь.

> ⚠️ Проверить: отправка пакета и чтение результатов здесь не выполнялись; цену и сроки смотрите в документации.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Structured outputs](../../modules/04-structured-output/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [14 · Batch, evals и надёжность](../../modules/14-evals/overview.ru.md)

## Источники

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Batch processing](https://platform.claude.com/docs/en/build-with-claude/batch-processing)
- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Pydantic models](https://docs.pydantic.dev/latest/concepts/models/)

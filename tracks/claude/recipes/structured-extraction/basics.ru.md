---
title: "Извлечение структурированных данных: базовая теория"
lang: ru
track: claude
kind: recipe
doc: basics
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Извлечение структурированных данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ключ и сеть не нужны: `FakeAPI` возвращает заготовленные ответы, а настоящий SDK строит схему и разбирает их.

## Схема

```python
from datetime import date
from typing import Literal

from pydantic import BaseModel, ConfigDict


class Line(BaseModel):
    model_config = ConfigDict(extra="forbid")
    name: str
    qty: int
    price: float


class Invoice(BaseModel):
    model_config = ConfigDict(extra="forbid")
    number: str
    issued: date
    currency: Literal["EUR", "USD", "GBP"]
    lines: list[Line]
    total: float
    due: date | None
```

`Literal` ограничивает варианты, `date | None` разрешает отсутствие срока, `extra="forbid"` запрещает лишние поля.

## Извлечение

```python
import json
from schema import Invoice
from fake import FakeAPI, message, text

DOC = "Invoice INV-7 dated 2026-11-03. 2 x Keyboard at 40.00 EUR. Total 80.00 EUR."
answer = {"number": "INV-7", "issued": "2026-11-03", "currency": "EUR",
          "lines": [{"name": "Keyboard", "qty": 2, "price": 40.0}], "total": 80.0, "due": None}

api = FakeAPI(message([text(json.dumps(answer))]))
reply = api.client().messages.parse(
    model="claude-sonnet-5-5", max_tokens=2048, output_format=Invoice,
    messages=[{"role": "user", "content": f"Extract the invoice.\n<document>{DOC}</document>"}])
invoice = reply.parsed_output
print(type(invoice).__name__, invoice.number, invoice.issued, invoice.total)
sent = api.requests[0]["output_config"]["format"]
print(sent["type"], sent["schema"]["required"], sent["schema"]["additionalProperties"])
```

```text
Invoice INV-7 2026-11-03 80.0
json_schema ['number', 'issued', 'currency', 'lines', 'total', 'due'] False
```

SDK отправил схему в `output_config.format` и вернул объект `Invoice` с настоящими типами.

## Обрезанный ответ

```python
import json
import pydantic
from schema import Invoice
from fake import FakeAPI, message, text

api = FakeAPI(message([text('{"number": "INV-7", "issued": "2026-11')], stop_reason="max_tokens"))
try:
    api.client().messages.parse(model="claude-sonnet-5-5", max_tokens=20, output_format=Invoice,
                                messages=[{"role": "user", "content": "extract"}])
except pydantic.ValidationError as e:
    print("ValidationError:", e.errors()[0]["type"])
```

```text
ValidationError: json_invalid
```

При `max_tokens` или отказе (`refusal`) JSON может не соответствовать схеме. Ловите ошибку и проверяйте `stop_reason`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Structured outputs](../../modules/04-structured-output/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [14 · Batch, evals и надёжность](../../modules/14-evals/overview.ru.md)

## Источники

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Batch processing](https://platform.claude.com/docs/en/build-with-claude/batch-processing)
- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Pydantic models](https://docs.pydantic.dev/latest/concepts/models/)

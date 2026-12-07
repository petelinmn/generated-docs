---
title: "Structured data extraction: basics"
lang: en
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

# Structured data extraction: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

No key or network is needed: `FakeAPI` returns prepared replies while the real SDK builds the schema and parses.

## The schema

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

`Literal` restricts the choices, `date | None` allows a missing due date, `extra="forbid"` forbids extra fields.

## Extraction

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

The SDK sent the schema in `output_config.format` and returned an `Invoice` object with real types.

## A truncated reply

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

With `max_tokens` or a `refusal` the JSON may not match the schema. Catch the error and check `stop_reason`.

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Structured outputs](../../modules/04-structured-output/overview.en.md)
- [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md)
- [14 · Batch, evals and reliability](../../modules/14-evals/overview.en.md)

## Sources

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Batch processing](https://platform.claude.com/docs/en/build-with-claude/batch-processing)
- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Pydantic models](https://docs.pydantic.dev/latest/concepts/models/)

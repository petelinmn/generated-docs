---
title: "Structured data extraction"
lang: en
track: claude
kind: recipe
doc: overview
slug: structured-extraction
part: 2
levels: [1, 2, 3, 4]
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Structured data extraction

🌐 [Русский](overview.ru.md) · **English**

> Recipe: turn free text into a validated object with the fields you need.

## In short

**Structured outputs** make the reply conform to a JSON schema; in the Python SDK the schema is a pydantic model and `messages.parse()` returns a ready object. But a schema guarantees **shape**, not **truth**: your code checks sums, dates and references to the document, doubtful cases go to manual review, and quality is measured on a labelled set. The examples run the real SDK with scripted replies.

## Key ideas

- The schema in code is one source of truth for the request and the check.
- Allow `null` so the model need not invent.
- Check `stop_reason`: truncated JSON cannot be parsed.
- Business rules go in a separate function.
- One retry describing the problem, then a human.
- Measure accuracy per field.

## Minimal example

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

## When to use and when not

| Task | Solution |
|---|---|
| Fields from emails, invoices, forms | structured outputs |
| A strictly formal format | an ordinary parser, no model |
| Source references needed | citations (separately from structured outputs) |
| Thousands of documents, not urgent | Message Batches |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a schema, structured outputs, checking the result |
| [2. Advanced theory](advanced.en.md) | rule validation, retrying, citations, batch processing, quality evaluation |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude structured-extraction level 5` |
| 6. Tests | not created yet — `/learn claude structured-extraction level 6` |

## Related materials

- [04 · Structured outputs](../../modules/04-structured-output/overview.en.md)
- [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md)
- [14 · Batch, evals and reliability](../../modules/14-evals/overview.en.md)

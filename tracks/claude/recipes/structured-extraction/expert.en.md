---
title: "Structured data extraction: expert"
lang: en
track: claude
kind: recipe
doc: expert
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Structured data extraction: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Schema limitations

A subset of JSON Schema is supported: basic types, `enum`, `const`, `anyOf`, `required`, `additionalProperties: false`, some `format` values. Recursive schemas and numeric or string constraints (`minimum`, `maxLength`) are not enforced by the API — the SDK removes them from the schema and validates on the client. The first compilation of a new schema adds latency, then it is cached. Structured outputs are incompatible with citations.

> ⚠️ Check: the list of limitations follows the documentation at the time of writing; not verified against the API here.

## Source references

When you must show where a value came from, use citations in a separate request:

```python
from fake import FakeAPI, message, text

citation = {"type": "char_location", "cited_text": "Total 80.00 EUR.", "document_index": 0,
            "document_title": "invoice", "start_char_index": 24, "end_char_index": 40}
api = FakeAPI(message([text("The total is 80 EUR.", citations=[citation])]))
DOC = "Invoice INV-7. 2 items. Total 80.00 EUR."
reply = api.client().messages.create(model="claude-sonnet-5-5", max_tokens=200, messages=[{"role": "user", "content": [
    {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": DOC},
     "title": "invoice", "citations": {"enabled": True}},
    {"type": "text", "text": "What is the total?"}]}])
c = reply.content[0].citations[0]
print(repr(DOC[c.start_char_index:c.end_char_index]), DOC[c.start_char_index:c.end_char_index] == c.cited_text)
```

```text
'Total 80.00 EUR.' True
```

Or add a verbatim quote field to the schema and check that it occurs in the document — a cheap and reliable way to catch invention.

## Evaluating quality

Collect labelled documents, including hard ones, and compute accuracy per field:

```python
expected = [{"number": "INV-7", "total": 80.0}, {"number": "INV-8", "total": 12.5}, {"number": "INV-9", "total": 99.0}]
actual   = [{"number": "INV-7", "total": 80.0}, {"number": "INV-8", "total": 125.0}, {"number": "INV9", "total": 99.0}]

for field in ("number", "total"):
    hits = sum(e[field] == a[field] for e, a in zip(expected, actual))
    print(f"{field}: {hits}/{len(expected)}")
print("whole documents:", sum(e == a for e, a in zip(expected, actual)), "/", len(expected))
```

```text
number: 2/3
total: 2/3
whole documents: 1 / 3
```

Run the set whenever the prompt, schema or model changes.

## Gotchas

- **Valid JSON with an invented value** looks convincing.
- **A required field absent from the document** invites invention.
- **`float` for money** accumulates error: use `Decimal` or minor units after parsing.
- **Dates like `03/04`** are ambiguous — state the format and locale.
- **Instructions inside a document** are an injection attempt.
- **Personal data** in documents needs storage and logging rules.

## Interview questions

<details><summary>1. Why `null` in a schema?</summary>

So the model does not invent a missing value.

→ [basics](basics.en.md#the-schema)

</details>

<details><summary>2. What does `parsed_output` return?</summary>

An instance of the pydantic model.

→ [basics](basics.en.md#extraction)

</details>

<details><summary>3. When may a reply violate the schema?</summary>

When cut by `max_tokens` or refused.

→ [basics](basics.en.md#a-truncated-reply)

</details>

<details><summary>4. What can a schema not check?</summary>

Business rules: sums, date order.

→ [advanced](advanced.en.md#business-rules)

</details>

<details><summary>5. What after a failed check?</summary>

One retry describing the problem, then a human.

→ [advanced](advanced.en.md#retry-and-manual-review)

</details>

<details><summary>6. How to match batch results?</summary>

By `custom_id`.

→ [advanced](advanced.en.md#batch-processing)

</details>

<details><summary>7. Are structured outputs compatible with citations?</summary>

No.

→ [expert](expert.en.md#schema-limitations)

</details>

<details><summary>8. How to catch an invented quote cheaply?</summary>

Check it occurs verbatim in the document.

→ [expert](expert.en.md#source-references)

</details>

<details><summary>9. How to measure quality?</summary>

Per-field accuracy on a labelled set.

→ [expert](expert.en.md#evaluating-quality)

</details>

<details><summary>10. Why not `float` for money?</summary>

Binary fractions introduce errors.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Structured outputs](../../modules/04-structured-output/overview.en.md)
- [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md)
- [14 · Batch, evals and reliability](../../modules/14-evals/overview.en.md)

## Sources

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Batch processing](https://platform.claude.com/docs/en/build-with-claude/batch-processing)
- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Pydantic models](https://docs.pydantic.dev/latest/concepts/models/)

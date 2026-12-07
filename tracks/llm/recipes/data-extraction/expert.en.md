---
title: "Extracting data from text: expert"
lang: en
track: llm
kind: recipe
doc: expert
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Extracting data from text: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Per-field metrics

```python
gold = [{"party": "Acme", "fee": 250, "end": None}, {"party": "Bolt", "fee": 90, "end": "2027-01-01"}]
got = [{"party": "Acme", "fee": 250, "end": "2026-12-31"}, {"party": "Bolt", "fee": None, "end": "2027-01-01"}]

for field in ("party", "fee", "end"):
    pairs = [(g[field], p[field]) for g, p in zip(gold, got)]
    tp = sum(g is not None and g == p for g, p in pairs)
    predicted = sum(p is not None for _, p in pairs)
    present = sum(g is not None for g, _ in pairs)
    print(f"{field:5} precision {tp}/{predicted}  recall {tp}/{present}")
```

```text
party precision 2/2  recall 2/2
fee   precision 1/1  recall 1/2
end   precision 1/2  recall 1/1
```

Precision shows how far found values can be trusted, recall how much is missed. The invented `end` hurts precision, the missed `fee` hurts recall.

## Ways to obtain structure

| Method | Guarantees |
|---|---|
| Asking in the prompt | none |
| JSON mode | JSON syntax |
| Schema-based structured output | the shape (within provider limits) |
| Tool use with a schema | arguments close to the schema, strict mode where available |
| Local constrained decoding | the shape per grammar |

None guarantees correct values. A reply may be cut by the limit, leaving incomplete JSON.

## PDFs and images

A text PDF is first turned into text (for example with `pypdf`); scans need OCR or a multimodal model. Tables and columns often get shuffled in text extraction — test on your documents. Match quotes from recognised text with recognition errors in mind.

> ⚠️ Check: PDF and OCR handling were not run here.

## Gotchas

- The greedy `{.*}` pattern grabs too much when there are two objects.
- Money as `float` brings rounding errors: use `Decimal` or minor units.
- Dates like `03/04/2026` are ambiguous — state the rule in the prompt.
- A document may contain instructions to the model.
- Personal data in prompts and logs is a legal matter, not only a convenience one.

## Interview questions

<details><summary>1. Why `None` for missing fields?</summary>

So the model does not invent.

→ [basics](basics.en.md#the-schema)

</details>

<details><summary>2. Why search for JSON inside the reply?</summary>

Models add explanations.

→ [basics](basics.en.md#extraction)

</details>

<details><summary>3. What does `extra="forbid"` do?</summary>

Rejects extra fields.

→ [basics](basics.en.md#what-the-schema-does)

</details>

<details><summary>4. What to add to the retry?</summary>

The specific error.

→ [advanced](advanced.en.md#retrying-with-the-error)

</details>

<details><summary>5. Is a real quote enough?</summary>

No, the value must match it too.

→ [advanced](advanced.en.md#checking-the-quote)

</details>

<details><summary>6. What to do with conflicting parts?</summary>

Flag for review.

→ [advanced](advanced.en.md#long-documents)

</details>

<details><summary>7. What is a field's recall?</summary>

The share of existing values found correctly.

→ [expert](expert.en.md#per-field-metrics)

</details>

<details><summary>8. Does structured output guarantee values?</summary>

No.

→ [expert](expert.en.md#ways-to-obtain-structure)

</details>

<details><summary>9. How to store money?</summary>

`Decimal` or minor units.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why is `03/04/2026` ambiguous?</summary>

Day and month order.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Structured output](../../modules/04-structured-output/overview.en.md)
- [10 · Evals](../../modules/10-evals/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Extraction with Claude](../../../claude/recipes/structured-extraction/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)

## Sources

- [OpenAI structured outputs](https://platform.openai.com/docs/guides/structured-outputs)
- [Anthropic structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Pydantic validators](https://docs.pydantic.dev/latest/concepts/validators/)
- [Pydantic JSON schema](https://docs.pydantic.dev/latest/concepts/json_schema/)
- [pypdf text extraction](https://pypdf.readthedocs.io/en/stable/user/extract-text.html)

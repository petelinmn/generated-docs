---
title: "Extracting data from text"
lang: en
track: llm
kind: recipe
doc: overview
slug: data-extraction
part: 2
levels: [1, 2, 3, 4]
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Extracting data from text

🌐 [Русский](overview.ru.md) · **English**

> Recipe: turn free text into validated structured data.

## In short

The model extracts fields by a schema and code verifies the result: format, ranges, relations between fields and that the supporting quote really is in the document. An invalid reply is retried with the error text, and what still fails goes to a person. A scripted function stands for the model, so the checks are reproducible.

## Key ideas

- The schema is both contract and instruction.
- Allow `null`: otherwise the model invents.
- Check format and meaning in code.
- Require a verbatim quote.
- Valid JSON does not mean correct.

## Minimal example

```text
document -> prompt with schema -> reply -> parse -> validate -> check evidence -> accept or review
```

## When to use and when not

| Situation | Solution |
|---|---|
| Free text with varied wording | an LLM with a schema |
| A fixed format (logs, CSV) | an ordinary parser |
| The API supports structured output | use it and keep the meaning checks |
| Mistakes are expensive | mandatory human review |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a schema, a prompt, parsing and validating |
| [2. Advanced theory](advanced.en.md) | retrying with errors, long documents, grounding, metrics |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm data-extraction level 5` |
| 6. Tests | not created yet — `/learn llm data-extraction level 6` |

## Related materials

- [04 · Structured output](../../modules/04-structured-output/overview.en.md)
- [10 · Evals](../../modules/10-evals/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Extraction with Claude](../../../claude/recipes/structured-extraction/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)

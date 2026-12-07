---
title: "Extracting data from text: basics"
lang: en
track: llm
kind: recipe
doc: basics
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Extracting data from text: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A schema, a prompt and parsing the reply.

## The schema

```python
# schema.py
from datetime import date

from pydantic import BaseModel, ConfigDict, Field, model_validator


class Contract(BaseModel):
    model_config = ConfigDict(extra="forbid")
    party: str = Field(min_length=1, description="The customer's legal name")
    start: date
    end: date | None = Field(None, description="null when open-ended")
    monthly_fee: float | None = Field(None, ge=0)
    evidence: str = Field(description="A verbatim quote containing the fee or the dates")

    @model_validator(mode="after")
    def ordered(self):
        if self.end and self.end < self.start:
            raise ValueError("end is before start")
        return self
```

## Extraction

```python
# extract.py
import json
import re

from pydantic import ValidationError

from schema import Contract

PROMPT = """Extract the contract as JSON matching this schema. Use null for anything the document does not state.
Schema: {schema}
<document>
{document}
</document>"""


def parse(raw):
    match = re.search(r"\{.*\}", raw, re.DOTALL)        # tolerate text around the JSON
    if not match:
        raise ValueError("no JSON object in the reply")
    return Contract.model_validate_json(match.group())


def squash(text):
    return " ".join(text.split()).lower()


def extract(document, model, attempts=2):
    prompt = PROMPT.format(schema=json.dumps(Contract.model_json_schema()), document=document)
    errors = []
    for _ in range(attempts):
        raw = model(prompt if not errors else f"{prompt}\nYour previous reply was invalid: {errors[-1]}")
        try:
            result = parse(raw)
            if squash(result.evidence) not in squash(document):
                raise ValueError("evidence is not a quote from the document")
            return result, errors
        except (ValueError, ValidationError) as e:
            errors.append(str(e).splitlines()[0] if not isinstance(e, ValidationError)
                          else f"{e.errors()[0]['loc']}: {e.errors()[0]['msg']}")
    return None, errors
```

```python
# stub.py
DOC = """Service agreement with Acme Ltd.
The service starts on 2026-01-15 and costs 250 EUR per month."""

GOOD = ('{"party": "Acme Ltd", "start": "2026-01-15", "end": null, "monthly_fee": 250, '
        '"evidence": "costs 250 EUR per month"}')


def scripted(*replies):
    queue, seen = list(replies), []

    def model(prompt):
        seen.append(prompt)
        return queue.pop(0)

    model.seen = seen
    return model
```

```python
from extract import extract
from stub import DOC, GOOD, scripted

result, errors = extract(DOC, scripted("Here is the data:\n```json\n" + GOOD + "\n```"))
print(result.party, result.start, result.end, result.monthly_fee)
print(errors)
```

```text
Acme Ltd 2026-01-15 None 250.0
[]
```

Models often wrap JSON in explanations and a code block — the parser tolerates that.

## What the schema does

| Element | Protects against |
|---|---|
| types and `date` | "15 January" instead of a date |
| `ge=0`, `min_length` | a negative fee, an empty name |
| `extra="forbid"` | invented fields |
| `None` by default | inventing what is missing |
| `model_validator` | contradictions between fields |

## Related materials

- [Advanced theory](advanced.en.md)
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

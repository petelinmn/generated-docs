---
title: "Structured output"
lang: en
track: llm
kind: module
doc: overview
slug: 04-structured-output
part: 1
levels: [1, 2, 3, 4]
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-07
---

# Structured output

🌐 [Русский](overview.ru.md) · **English**

> If code, not a person, reads the answer, its format must be described, checked and repairable.

## In short

**Structured output** is a model answer in a machine format (usually JSON) following a given schema. A model does not guarantee the format by itself, so the chain is: describe the schema in the prompt or API, get the text, extract the JSON, **validate** it, and on error retry with a description of the problem.

## Key ideas

- **A schema** is a contract: fields, types, required-ness.
- **A format description** in the prompt and an example lower the error rate.
- **API modes** can enforce a schema, but checking in code is still needed.
- **Validation returns a list of errors** instead of failing on the first.
- **Retry with feedback:** the error is shown to the model.
- **Extracting JSON** from surrounding text and code blocks.
- **Simple fields are more reliable than nested ones:** keep the schema minimal.

## Minimal example

```python
import json

SCHEMA = {"name": str, "age": int, "tags": list}

def validate(raw):
    try:
        data = json.loads(raw)
    except json.JSONDecodeError as e:
        return None, [f"invalid JSON: {e.msg}"]
    if not isinstance(data, dict):
        return None, ["top level must be an object"]
    errors = []
    for key, typ in SCHEMA.items():
        if key not in data:
            errors.append(f"missing: {key}")
        elif not isinstance(data[key], typ) or isinstance(data[key], bool):
            errors.append(f"{key}: expected {typ.__name__}")
    return (data if not errors else None), errors

for raw in ['{"name": "Ann", "age": 30, "tags": ["a"]}',
            '{"name": "Ann", "age": "30"}',
            'Sure! Here is the JSON: {"name": "Ann"}',
            '[1, 2]']:
    print(validate(raw))
```

```text
({'name': 'Ann', 'age': 30, 'tags': ['a']}, [])
(None, ['age: expected int', 'missing: tags'])
(None, ['invalid JSON: Expecting value'])
(None, ['top level must be an object'])
```

The check does not just parse JSON but compares fields and types; `bool` is rejected separately because in Python it is a subclass of `int`. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Code reads the answer | a schema and validation |
| A person reads the answer | free text |
| A hard format guarantee is needed | a schema-enforcing mode plus a check |

- ❌ Do not parse an answer with regular expressions if you can demand JSON.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schema, JSON, validation |
| [2. Advanced theory](advanced.en.md) | extraction, retry with feedback, schemas in APIs |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 04-structured-output level 5` |
| 6. Tests | not created yet — `/learn llm 04-structured-output level 6` |

## Related materials

- Before: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md), [03 · Working with the API](../03-llm-apis/overview.en.md)
- Next: [05 · Tool use](../05-tool-use/overview.en.md)
- In the Claude track: [Structured output](../../../claude/modules/04-structured-output/overview.en.md)
- [Recipe: data extraction](../../recipes/data-extraction/overview.en.md)
- [02 · Prompts and structured output (.NET AI)](../../../dotnet-ai/modules/02-prompts-and-structured-output/overview.en.md)

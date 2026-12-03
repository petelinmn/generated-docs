---
title: "Structured output: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Structured output: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-prompt-engineering/overview.en.md). The code was run on Python 3.15, standard library only; schema libraries (Pydantic and similar) were not run here.

## Why

A program needs fields, not a paragraph. Free text has to be parsed with heuristics, which break. JSON with a described schema is parsed by a standard parser.

## A schema

A schema lists the fields, their types and whether they are required. It is given to the model in the prompt (with an example) and used for checking in code:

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

The four cases show typical failures: a wrong type (`age` as a string), a missing field, text around the JSON and a wrong root type. All errors are collected in a list so they can be shown to the model whole.

## Rules for describing

- Name the fields and types, give one example.
- Say to return **only** JSON.
- Define values for "no data" (`null` or an empty list).
- For enumerations list the allowed values.

## Common beginner mistakes

- ❌ Trusting JSON without checking → ✅ validate.
- ❌ A huge nested schema → ✅ a minimal one.
- ❌ Not describing "no data" → ✅ an explicit value.

## Related materials

- Next: [advanced theory](advanced.en.md)
- In the Claude track: [Structured output](../../../claude/modules/04-structured-output/overview.en.md)

## Sources

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [json — Python documentation](https://docs.python.org/3/library/json.html)

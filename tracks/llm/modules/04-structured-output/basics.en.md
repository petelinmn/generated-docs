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
updated: 2026-12-24
---

# Structured output: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-prompt-engineering/overview.en.md). The code was run on Python 3.15, standard library only; schema libraries (Pydantic and similar) were not run here.

## What this module is about

A program needs fields and not a paragraph: an order number, a status, a list of items. Free text has to be parsed with heuristics which break. Structured output is a request to a model to return JSON by a described schema and a mandatory check of the result in code. The module shows how to describe a schema, extract JSON from an answer, validate it and, if the check fails, return the list of errors to the model for correction. The running example is extracting order data from the text of a request. It builds on [module 02](../02-prompt-engineering/basics.en.md) (the answer format in a prompt) and [module 03](../03-llm-apis/basics.en.md) (message history and retries); JSON and exceptions are from the [Python track](../../../python/modules/06-exceptions-and-context-managers/basics.en.md).

By the end of the module the reader can:

- describe an answer schema: fields, types, allowed values, "no data";
- extract JSON from an answer with extra text or a code block;
- validate data and collect all errors in a list;
- build a "request — check — repair" loop with an attempt limit;
- explain why a check in code is needed even with a format guarantee.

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

## An analogy: an application form and a clerk

A schema is a form with fields: "number — a number", "status — one of four words", "items — a list". A model fills in the form and a clerk (the check in code) accepts it only when filled in correctly. If there are errors the clerk returns the form with notes: "the number is written in words, the status "payed" — there is no such word". The applicant corrects and so on up to three times; after that the application is rejected. The clerk is needed even if the applicant promises to fill in correctly.

```mermaid
flowchart TD
    Q[question + schema] --> M[model]
    M --> X[extract_json]
    X -->|JSON error| E[error list]
    X --> V[validate]
    V -->|errors| E
    E -->|attempts left| R["repair request: 'Fix these problems...'"]
    R --> M
    E -->|no attempts| F[fail]
    V -->|ok| D[data for the program]
```

## A scenario: extracting an order with error repair

The schema sets the fields `order_id`, `status` (one of four values), `items` and `note` (a string or `null`). `extract_json` takes the object from an answer, `validate` collects all errors at once and `ask` repeats the request adding to the history the wrong answer and the list of errors. Instead of a model there is a `ScriptedModel` which returns prepared answers: this makes the run reproducible without a network. The script `extract.py` uses only the standard library (Python 3.13):

```python
import json
import re

SCHEMA = {"order_id": int, "status": str, "items": list, "note": (str, type(None))}
STATUSES = {"new", "paid", "shipped", "cancelled"}


class ScriptedModel:
    """A stand-in for a model: returns prepared replies in turn and records what it was sent."""

    def __init__(self, replies):
        self.replies = iter(replies)
        self.received = []

    def __call__(self, messages):
        self.received.append(messages[-1]["content"])
        return next(self.replies)


def extract_json(text):
    """Take the first JSON object from a reply that may contain prose or a code fence."""
    fenced = re.search(r"```(?:json)?\s*(\{.*?\})\s*```", text, re.S)
    candidate = fenced.group(1) if fenced else text[text.find("{"): text.rfind("}") + 1]
    return json.loads(candidate)


def validate(data):
    errors = []
    for key, typ in SCHEMA.items():
        if key not in data:
            errors.append(f"missing field: {key}")
        elif not isinstance(data[key], typ) or (typ is int and isinstance(data[key], bool)):
            errors.append(f"{key}: wrong type {type(data[key]).__name__}")
    if "status" in data and data["status"] not in STATUSES:
        errors.append(f"status: {data['status']!r} is not one of {sorted(STATUSES)}")
    return errors


def ask(model, question, max_attempts=3):
    messages = [{"role": "user", "content": question}]
    for attempt in range(1, max_attempts + 1):
        reply = model(messages)
        try:
            errors = validate(data := extract_json(reply))
        except json.JSONDecodeError as e:
            errors = [f"not valid JSON ({e.msg})"]
        if not errors:
            return data, attempt
        print(f"  attempt {attempt} rejected: {errors}")
        messages += [{"role": "assistant", "content": reply},
                     {"role": "user", "content": "Fix these problems and return only JSON: " + "; ".join(errors)}]
    raise ValueError(f"no valid answer after {max_attempts} attempts")


GOOD = '{"order_id": 1042, "status": "paid", "items": ["mug"], "note": null}'
cases = {
    "prose around JSON": [f"Sure! Here is the JSON you asked for: {GOOD} Hope it helps."],
    "fixed on the 2nd attempt": ['```json\n{"order_id": "1042", "status": "payed", "items": ["mug"]}\n```', GOOD],
    "never valid": ["I cannot say.", "{broken", '{"order_id": 1}'],
}
for name, replies in cases.items():
    model = ScriptedModel(replies)
    print(name)
    try:
        data, attempt = ask(model, "Extract the order from: 'Order 1042 is paid, one mug.'")
        print(f"  ok on attempt {attempt}: {data}")
    except ValueError as e:
        print("  failed:", e)
print("the repair request:", model.received[1][:60])
```

```text
prose around JSON
  ok on attempt 1: {'order_id': 1042, 'status': 'paid', 'items': ['mug'], 'note': None}
fixed on the 2nd attempt
  attempt 1 rejected: ['order_id: wrong type str', 'missing field: note', "status: 'payed' is not one of ['cancelled', 'new', 'paid', 'shipped']"]
  ok on attempt 2: {'order_id': 1042, 'status': 'paid', 'items': ['mug'], 'note': None}
never valid
  attempt 1 rejected: ['not valid JSON (Expecting value)']
  attempt 2 rejected: ['not valid JSON (Expecting value)']
  attempt 3 rejected: ['missing field: status', 'missing field: items', 'missing field: note']
  failed: no valid answer after 3 attempts
the repair request: Fix these problems and return only JSON: not valid JSON (Exp
```

### Walkthrough

- The first case: the model added words around the JSON ("Sure! Here is the JSON..."). `extract_json` takes the text from the first `{` to the last `}` and the answer is accepted on the first attempt. A code block in backticks is handled by a regular expression. Without such extraction an answer with a polite introduction would not be parsed by `json.loads`.
- The second case: on the first attempt one answer has three errors: `order_id` is a string, the field `note` is missing, the status `payed` is not from the list. `validate` returned all three at once — the model gets the full list and corrects in one go. After the request "Fix these problems and return only JSON: ..." the second attempt succeeds (`ok on attempt 2`). Showing the model its own error is more reliable than just repeating the request.
- The third case: the model fails three times (`I cannot say.`, `{broken`, an incomplete object) and after three attempts `ask` throws `ValueError`. An attempt limit is mandatory: otherwise the loop costs money endlessly and the program must have a fallback path (pass the request to a human, write it to a queue for review). The last output line is the text of the repair request which went to the model in this case.
- The type check makes an exception for `bool`: in Python `True` is an `int` and without a special check the field `order_id: true` would pass. This is an example of why a schema is written and checked carefully. In real projects such checking is given to libraries (in Python Pydantic, in TypeScript Zod: [module 13](../../../typescript/modules/13-errors-and-validation/basics.en.md)) and some APIs can themselves constrain generation by a schema. But even then the check on the program side is kept: a schema guarantees the form but not the meaning (an order number may be formally right but nonexistent).

## When to use what

| Approach | Format reliability | When |
|---|---|---|
| a "return JSON" request in the prompt | medium, a check is needed | prototypes |
| an example in the prompt + check and retry | high with an attempt limit | the main way |
| constraining generation by a schema on the API side | the form is guaranteed | where supported |
| a tool call with an argument schema | the form is guaranteed for arguments | data extraction, [module 05](../05-tool-use/basics.en.md) |
| regular expressions over free text | low | do not use for a model answer |

Comparison: check and retry is the same technique as server-side form validation that returns errors to a user, only the "user" here is a model. Regular expressions suit strictly fixed formats but not text that a model words differently every time. For exchange between services strict schemas (JSON Schema, Protobuf) are better and a model should be used where the input is unstructured text.

## Try it yourself

1. Pass to `validate` the status `"PAID"` and `order_id: True`. What is returned?
2. Set `max_attempts=1` for the case "fixed on the 2nd attempt". How does it end?
3. Pass `note: 5` instead of a string or `null`. What does `validate` show?

<details>
<summary>Answers</summary>

1. `['order_id: wrong type bool', "status: 'PAID' is not one of [...]"]`: `bool` is rejected explicitly and value comparison is case-sensitive.
2. `attempt 1 rejected: ['order_id: wrong type str']` and `ValueError: no valid answer after 1 attempts`: the repair has no time to happen.
3. `['note: wrong type int']`: the field allows only `str` or `None`.

</details>

## Summary

- A schema lists fields, types, allowed values and the representation of "no data".
- JSON is taken from an answer by extraction and then validated: a model's form cannot be trusted without a check.
- All errors are collected in a list and returned to the model; the number of attempts is limited.
- A fallback path is needed when there is no valid answer.
- A schema guarantees the form and not the meaning.

**Next:** so far a model only returned data. How to let it act — call program functions (find an order, compute a total) and receive their result — is in the module [Tool use](../05-tool-use/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- In the Claude track: [Structured output](../../../claude/modules/04-structured-output/overview.en.md)

## Sources

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [json — Python documentation](https://docs.python.org/3/library/json.html)

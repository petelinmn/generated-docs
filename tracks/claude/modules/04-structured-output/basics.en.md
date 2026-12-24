---
title: "Structured outputs: basics"
lang: en
track: claude
kind: module
doc: basics
slug: 04-structured-output
part: 1
tags: [claude, structured-outputs, json-schema, pydantic, output-config, stop-reason]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Structured outputs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md), [Python](../../../python/overview.en.md) · **Time:** ~1 h

## What this module is about

A request "return JSON" in the text of a prompt does not always work: explanations, extra fields or broken JSON get into the answer. Structured output moves the requirement from the text into the request parameter `output_config.format` and the program gets an answer of a given form. The module analyzes a schema in a request, the helper `messages.parse` with Pydantic, manual parsing via `json.loads` and the check of `stop_reason`; the through scenario in Python builds a strict schema from a class, checks answers for conformity to the schema and shows why a truncated answer must not be parsed. It builds on [module 02](../02-messages-api/basics.en.md) (answer blocks and `stop_reason`) and [module 03](../03-prompt-engineering/basics.en.md) (tags in text give structure without a guarantee — here it is fixed by the API).

By the end of the module the reader can:

- set an answer schema in `output_config.format`;
- build a schema from a class and explain `additionalProperties: false`;
- check an answer with the second line of defense — validation;
- not parse an answer truncated by `max_tokens` or a refusal.

## How the code was checked

There was no API key during preparation, so the code was run against a **local mock server** (as in [module 02](../02-messages-api/basics.en.md)): it accepts requests from the `anthropic` 2.13.0 SDK, saves the body and returns JSON that matches the schema. What was checked is what the SDK does (building and transforming the schema, the request shape, parsing into Pydantic) and your code; **the replies of real models and the real constrained decoding were not checked**. The facts about schemas and limitations come from the documentation pages "Structured outputs" and "Strict tool use"; part of these pages was read in an abridged summary.

## Why it matters

Asking "return JSON" in a prompt does not always work: the reply may contain an explanation, extra fields or broken JSON. Structured outputs move the requirement from the text into a request parameter and give a reply of the given form that code can parse at once.

## The schema in output_config.format

The reply format is set by the `output_config.format` parameter with the type `json_schema` and the schema itself:

```json
"output_config": {"format": {"type": "json_schema", "schema": {"type": "object", "properties": {...}, "required": [...], "additionalProperties": false}}}
```

The old `output_format` parameter is deprecated: use `output_config.format` (a beta header is no longer needed).

## messages.parse and Pydantic

In the Python SDK it is most convenient to describe the structure with a Pydantic model and call `client.messages.parse(...)`:

```python
from pydantic import BaseModel
import anthropic

class ContactInfo(BaseModel):
    name: str
    email: str
    plan_interest: str
    demo_requested: bool

client = anthropic.Anthropic()
r = client.messages.parse(
    model="claude-opus-5-5", max_tokens=1024,
    messages=[{"role": "user", "content": "Extract: John Smith (john@example.com) wants Enterprise and a demo."}],
    output_format=ContactInfo,
)
print(type(r.parsed_output).__name__, r.parsed_output, r.stop_reason)
```

```text
ContactInfo name='John Smith' email='john@example.com' plan_interest='Enterprise' demo_requested=True end_turn
```

- The class is passed as **`output_format=ContactInfo`** (exactly this argument of `parse`), and the result is read from **`r.parsed_output`** — it is already a `ContactInfo` object, not a dictionary.
- The SDK built the schema itself and sent it in `output_config.format`: in the experiment the request body had `{"format": {"schema": {"type": "object", "title": "ContactInfo", "properties": {…}, "additionalProperties": false, "required": ["name", "email", "plan_interest", "demo_requested"]}, …}}`; there was no `output_format` field in the body.
- `"additionalProperties": false` and a `required` list with all the model's fields were added to the schema: the SDK brings the schema to an acceptable form.

## messages.create and json.loads

Without the helper you pass the schema as a dictionary, and the JSON arrives as **text** in a `text` block; you parse and validate it yourself:

```python
import json
schema = {"type": "object",
          "properties": {"name": {"type": "string"}, "email": {"type": "string"},
                         "plan_interest": {"type": "string"}, "demo_requested": {"type": "boolean"}},
          "required": ["name", "email", "plan_interest", "demo_requested"],
          "additionalProperties": False}
m = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
                           messages=[{"role": "user", "content": "x"}],
                           output_config={"format": {"type": "json_schema", "schema": schema}})
text = next(b.text for b in m.content if b.type == "text")
print(json.loads(text)["name"], ContactInfo.model_validate_json(text))
```

```text
John Smith name='John Smith' email='john@example.com' plan_interest='Enterprise' demo_requested=True
```

`ContactInfo.model_validate_json(text)` not only parses the JSON but also checks the model's types and constraints: it is the second line of defense after the schema.

## Check stop_reason

The guarantee of matching the schema applies to a **finished** reply. If generation is cut by `max_tokens` or the model refused (`refusal`), the text may be incomplete and not fit the schema:

```python
m = client.messages.create(model="claude-opus-5-5", max_tokens=5, messages=[{"role": "user", "content": "x"}],
                           output_config={"format": {"type": "json_schema", "schema": schema}})
print(m.stop_reason)
```

```text
max_tokens
```

In the experiment the mock returned a truncated text `{"name": "John"` for a small limit: `json.loads` gave a `JSONDecodeError`, and `model_validate_json` a `ValidationError`. So the order is: check `stop_reason`, then parse and validate. On `max_tokens` repeat the request with a bigger limit (leave headroom for structured replies), on `refusal` the reply is not fit for parsing although the HTTP code is 200.

## Beginner mistakes

- ❌ Asking for "only JSON" in the prompt instead of a schema → ✅ `output_config.format`.
- ❌ Reading `content[0].text` as a ready object → ✅ `json.loads` or `parse` + `parsed_output`.
- ❌ Not checking `stop_reason` → ✅ `max_tokens` and `refusal`.
- ❌ Considering "valid JSON" to be "the right meaning" → ✅ check the values (Pydantic, domain rules).
- ❌ Passing `output_format` as a dictionary → ✅ `output_config.format` (a dictionary `output_format` is deprecated).
- ❌ Too small a `max_tokens` → ✅ headroom for the full JSON.

## An analogy: a form instead of a free letter

A free letter can be written any way and then the needed figures have to be hunted for. A form with fields makes one fill in exactly these fields and the office enters it into a database at once. But if the form is cut off halfway (the pen ran out) it must not be entered: first it is checked that it is written to the end.

```mermaid
flowchart LR
  C[class ContactInfo] --> S[strict JSON schema]
  S --> R[request: output_config.format]
  R --> A[reply text]
  A --> K{stop_reason == end_turn?}
  K -->|no| X[do not parse]
  K -->|yes| V[json.loads + validate] --> O[typed object]
```

## A scenario: a schema from a class and checking answers

`schema_of` builds a strict schema from a `dataclass` (as the SDK helper does with Pydantic): all fields are required and extra ones are forbidden. `validate` is a simplified conformity check, `handle` first looks at `stop_reason`, then parses the JSON and checks it. The real guarantee of the format is provided by the server with constrained generation and validation on the client is a second line of defense. The script `schema.py` uses only the standard library (Python 3.13):

```python
import json
from dataclasses import dataclass, fields

@dataclass
class ContactInfo:
    name: str
    email: str
    plan_interest: str
    demo_requested: bool

TYPES = {str: "string", bool: "boolean", int: "integer", float: "number"}

def schema_of(cls):
    """What an SDK helper does: build a strict schema from a class."""
    return {"type": "object", "title": cls.__name__,
            "properties": {f.name: {"type": TYPES[f.type]} for f in fields(cls)},
            "required": [f.name for f in fields(cls)], "additionalProperties": False}

PY = {"string": str, "boolean": bool, "integer": int, "number": (int, float)}

def validate(data, schema):
    errors = [f"missing: {k}" for k in schema["required"] if k not in data]
    if not schema.get("additionalProperties", True):
        errors += [f"unexpected: {k}" for k in data if k not in schema["properties"]]
    for k, spec in schema["properties"].items():
        if k in data:
            ok = isinstance(data[k], PY[spec["type"]]) and not (spec["type"] != "boolean" and isinstance(data[k], bool))
            if not ok:
                errors.append(f"{k}: expected {spec['type']}")
    return errors

def handle(text, stop_reason, schema):
    """Guarantee applies only to a FINISHED reply: check stop_reason before parsing."""
    if stop_reason != "end_turn":
        return f"not parsed: stop_reason={stop_reason}"
    data = json.loads(text)
    return validate(data, schema) or ContactInfo(**data)

schema = schema_of(ContactInfo)
print(json.dumps(schema)[:100], "...")
good = '{"name": "John Smith", "email": "john@example.com", "plan_interest": "Enterprise", "demo_requested": true}'
print("good     :", handle(good, "end_turn", schema))
print("truncated:", handle(good[:50], "max_tokens", schema))
print("refusal  :", handle("", "refusal", schema))
print("bad type :", handle(good.replace("true", '"yes"'), "end_turn", schema))
print("extra key:", handle(good[:-1] + ', "vip": true}', "end_turn", schema))
print("missing  :", handle('{"name": "A"}', "end_turn", schema))
try: json.loads(good[:50])
except json.JSONDecodeError as e: print("parsing the truncated text fails:", type(e).__name__)
```

```text
{"type": "object", "title": "ContactInfo", "properties": {"name": {"type": "string"}, "email": {"typ ...
good     : ContactInfo(name='John Smith', email='john@example.com', plan_interest='Enterprise', demo_requested=True)
truncated: not parsed: stop_reason=max_tokens
refusal  : not parsed: stop_reason=refusal
bad type : ['demo_requested: expected boolean']
extra key: ['unexpected: vip']
missing  : ['missing: email', 'missing: plan_interest', 'missing: demo_requested']
parsing the truncated text fails: JSONDecodeError
```

### Walkthrough

- The schema: from the four fields of the class an object with properties, a list of required fields and `additionalProperties: false` was obtained; such a schema is sent by the SDK in `output_config.format`. A correct answer became a typed object `ContactInfo`.
- Unfinished answers: with `max_tokens` and `refusal` the text is not parsed (`not parsed`) — the guarantee of the schema applies only to a finished answer and a cut string causes `JSONDecodeError`. `stop_reason` must be checked before `json.loads`.
- Validation: a wrong type (`"yes"` instead of a boolean), an extra key `vip` and missing fields give a list of errors. In practice the server observes the schema but a client check protects from a change of schema, from manual tests and from answers obtained in other ways.

## When to use what

| Way | Suits | Does not suit, better |
|---|---|---|
| structured output (`output_config.format`) | the result is parsed by a program | free text for a person |
| tags in a prompt ([module 03](../03-prompt-engineering/basics.en.md)) | soft structure suffices | a strict format with types |
| a tool with `input_schema` ([module 07](../07-tool-use/basics.en.md)) | an action is needed and not only data | extracting data only |
| `messages.parse` + Pydantic | a typed result in Python | other languages: a schema as a dictionary |

Comparison: a schema guarantees the form but not the truth of the content: a model may fill a field with a wrong value so values (for example ranges and enumerations) are checked by business rules and [evaluations](../14-evals/basics.en.md). JSON Schema is described in general in the [LLM](../../../llm/modules/04-structured-output/basics.en.md) track.

## Try it yourself

1. Change the type of `demo_requested` in `good` to the string `"true"`. What does `handle` return?
2. Call `handle(good, "max_tokens", schema)` giving the full text. Will it be parsed?
3. What does `additionalProperties: false` give?

<details>
<summary>Answers</summary>

1. A list with the error `demo_requested: expected boolean`: a string is not a boolean.
2. No: the function first looks at `stop_reason` and refuses to parse any answer not finished as `end_turn` even if the text is complete. The decision is deliberate: a full text with `max_tokens` does not mean the end of the JSON.
3. It forbids any fields not described in the schema: an answer cannot be "extended" by unexpected keys and the parser gets nothing extra.

</details>

## Summary

- Structured output demands the form of an answer by a request parameter and not by a plea in text.
- The schema is strict: all fields are required and extra ones are forbidden.
- The guarantee applies to a finished answer: `stop_reason` is checked first.
- Client validation is a second line of defense; the meaning of values is checked separately.

**Next:** structure guarantees the data format; how to cache the repeating part of a request so as not to pay for it every time is in the module [Prompt caching](../05-prompt-caching/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — schema limitations, `enum`, `strict` on tools, the schema cache
- Earlier: [03 · Prompt engineering](../03-prompt-engineering/basics.en.md#output-format)
- Parallels: [Python](../../../python/overview.en.md) · [LLM](../../../llm/overview.en.md)

## Sources

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Strict tool use](https://platform.claude.com/docs/en/agents-and-tools/tool-use/strict-tool-use)
- [Python SDK](https://platform.claude.com/docs/en/cli-sdks-libraries/sdks/python)

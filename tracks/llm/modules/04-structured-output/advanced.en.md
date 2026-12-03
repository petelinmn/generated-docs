---
title: "Structured output: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Structured output: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Extracting JSON and retrying

A model often wraps JSON in explanations or code blocks. We take the outermost object, and on failure retry the request adding the reason:

```python
import json

def extract_json(text):
    # models often wrap JSON in prose or code fences; take the outermost object
    start, end = text.find("{"), text.rfind("}")
    if start == -1 or end < start:
        raise ValueError("no JSON object found")
    return json.loads(text[start:end + 1])

def ask_with_retry(model, prompt, attempts=3):
    last = None
    for n in range(attempts):
        text = model(prompt if last is None else f"{prompt}\nPrevious answer was invalid: {last}")
        try:
            return extract_json(text), n + 1
        except ValueError as e:
            last = str(e)
    raise RuntimeError("gave up")

answers = iter(["Sorry, I cannot.", 'Here you go:\n```json\n{"ok": true}\n```'])
print(ask_with_retry(lambda p: next(answers), "give json"))
```

```text
({'ok': True}, 2)
```

The stub first refused, on the second attempt returned JSON in a block; the function returned the result and the number of attempts. Limit the number of attempts ([module 03](../03-llm-apis/advanced.en.md#retries-and-limits)).

## Schema enforcement in an API

Many providers let you pass a schema and get a conforming answer, either through a JSON mode or through a tool call ([module 05](../05-tool-use/overview.en.md)). This sharply reduces errors, but the supported subset of the schema and the parameter names depend on the provider: check the documentation ([Claude](../../../claude/modules/04-structured-output/overview.en.md)). A check in code remains: values may be formally right but meaningless.

## What to check besides types

- ranges and formats (a date, an e-mail);
- allowed values of enumerations;
- consistency of fields with each other;
- that the answer was not cut by the token limit.

## Best practices

- The schema is minimal and flat.
- Validation errors are shown to the model verbatim.
- The number of retries is limited.
- Tests check the validator on bad answers.

## Common mistakes

- ❌ Endless retries → ✅ a limit.
- ❌ Checking only JSON syntax → ✅ meaning as well.
- ❌ Ignoring a truncated answer → ✅ check the stop reason.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [Structured outputs — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/structured-outputs)

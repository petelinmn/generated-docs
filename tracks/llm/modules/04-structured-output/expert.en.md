---
title: "Structured output: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Structured output: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Schema capabilities differ among providers: consult the documentation.

## Reference

| Way to get structure | Pros | Cons |
|---|---|---|
| A format description in the prompt | simple, works everywhere | no guarantee |
| JSON mode | syntax guaranteed | schema not guaranteed |
| A schema in the API | format guaranteed within the supported subset | schema limits |
| A tool call as a format | one mechanism ([module 05](../05-tool-use/overview.en.md)) | service blocks |
| Post-processing and validation | works with anything | retries needed |

## Internals

- Schema enforcement usually restricts the token choice so that the output stays valid; implementation details depend on the provider.
- A constraint guarantees the form, not the truth of the values.
- Truncation by `max_tokens` can leave the JSON unclosed even with enforcement.

## Gotchas

### 1. Valid JSON is not a correct answer

Verified: `{"name": "Ann", "age": "30"}` parses, but the `age` field is a string and the validator catches it.

### 2. `bool` and `int`

`isinstance(True, int)` is true; without a separate check a boolean passes as a number.

### 3. Text around the JSON

The answer `Sure! Here is the JSON: {...}` does not parse directly (verified), extraction is needed.

### 4. An endless repair loop

Without a retry limit money and time are wasted.

## Trade-offs and alternatives

- **Enforcement or retry:** enforcement is more reliable, retry is more universal.
- **A rich schema or a flat one:** rich is more expressive, flat is more reliable.
- **A schema library or manual checks:** a library is more convenient, manual is simple for small cases.

## Interview questions

<details><summary>1. Why validate JSON if the API enforces a schema?</summary>

Values may be formally right but meaningless; truncation and schema limits also need checking.

→ [Advanced theory](advanced.en.md#schema-enforcement-in-an-api)

</details>

<details><summary>2. Why is `bool` rejected separately?</summary>

In Python `bool` is a subclass of `int`, and `True` would pass an `int` check.

→ [Basics](basics.en.md#a-schema)

</details>

<details><summary>3. How do you repair an invalid answer?</summary>

Retry showing the model the list of errors, with an attempt limit.

→ [Advanced theory](advanced.en.md#extracting-json-and-retrying)

</details>

<details><summary>4. How do you extract JSON from an answer with explanations?</summary>

Take the substring from the first `{` to the last `}` and parse it.

→ [Advanced theory](advanced.en.md#extracting-json-and-retrying)

</details>

<details><summary>5. Why should a schema be flat?</summary>

The deeper the nesting, the higher the chance of errors and the costlier the answer.

→ [Basics](basics.en.md#rules-for-describing)

</details>

<details><summary>6. What does "collect all errors" mean?</summary>

The validator returns a list so all problems can be shown to the model in one retry.

→ [Basics](basics.en.md#a-schema)

</details>

<details><summary>7. What besides types should be checked?</summary>

Ranges, enumerations, consistency of fields and truncation.

→ [Advanced theory](advanced.en.md#what-to-check-besides-types)

</details>

<details><summary>8. Gotcha: valid JSON means a correct answer?</summary>

No: the syntax is right, the meaning may be invented.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. When is free text better?</summary>

When a person reads the answer and no hard structure is needed.

→ [Overview](overview.en.md)

</details>

<details><summary>10. How do you test a validator?</summary>

With a set of bad answers: wrong types, gaps, surrounding text, wrong root.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [05 · Tool use](../05-tool-use/overview.en.md)

## Sources

- [Structured outputs — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/structured-outputs)
- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)

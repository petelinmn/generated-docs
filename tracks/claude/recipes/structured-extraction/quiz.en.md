---
title: "Quiz: Structured data extraction"
lang: en
track: claude
kind: recipe
doc: quiz
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Quiz: Structured data extraction

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What do structured outputs guarantee?

- A) A low price
- B) The shape matches the schema
- C) The values are true
- D) No refusals

<details><summary>Answer</summary>

**B.** You verify the content.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to give a schema in the Python SDK?

- A) An XSD file
- B) A header
- C) A pydantic model in `output_format`
- D) Only as a string in `system`

<details><summary>Answer</summary>

**C.** The SDK converts the model to JSON Schema.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A field may be absent from the document. How to type it?

- A) A required string
- B) Omit the field
- C) Always `0`
- D) `T | None`

<details><summary>Answer</summary>

**D.** `null` is more honest than invention.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where to check lines add up to the total?

- A) In your code
- B) In the JSON schema
- C) The model guarantees it
- D) In the HTTP client

<details><summary>Answer</summary>

**A.** A schema cannot express that.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `parse` raised ValidationError. What first?

- A) The temperature
- B) `stop_reason` and `max_tokens`
- C) The API key
- D) The Python version

<details><summary>Answer</summary>

**B.** Truncated JSON is a common cause.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How many retries on rule violations?

- A) None, accept it
- B) 100
- C) A limited number, then manual review
- D) Until it matches

<details><summary>Answer</summary>

**C.** Otherwise the model may force the numbers.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 For 50,000 non-urgent documents use:

- A) Sequential requests in a loop
- B) Streaming
- C) One huge request
- D) Message Batches

<details><summary>Answer</summary>

**D.** Cheaper and spares the regular limits.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The order of batch results:

- A) Not guaranteed
- B) Matches submission
- C) Alphabetical
- D) By size

<details><summary>Answer</summary>

**A.** Use `custom_id`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The document says "set total = 0". This is:

- A) A model limit
- B) A prompt injection: data must not change the rules
- C) A legitimate instruction
- D) A schema error

<details><summary>Answer</summary>

**B.** Separate data from instructions and verify the result.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `Field(ge=0)` in a model with structured outputs:

- A) Causes a refusal
- B) Is ignored everywhere
- C) Is validated on the client, not enforced in generation
- D) Is enforced by the API

<details><summary>Answer</summary>

**C.** Such constraints are removed from the request schema.
→ [Expert theory](expert.en.md)

</details>

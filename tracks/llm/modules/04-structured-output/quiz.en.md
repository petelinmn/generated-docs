---
title: "Quiz: structured output"
lang: en
track: llm
kind: module
doc: quiz
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Quiz: structured output

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why a response schema?

- A) To remove temperature
- B) So code can reliably parse the answer
- C) To speed up the model
- D) To enlarge the context window

<details><summary>Answer</summary>

**B.** A schema is a contract of fields and types.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the validator in the example do for `age` as a string?

- A) Crashes with an exception
- B) Accepts the value
- C) Returns the error `age: expected int`
- D) Silently converts to a number

<details><summary>Answer</summary>

**C.** All errors are collected in a list.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to do with text around JSON?

- A) Execute the text
- B) Ignore the error
- C) Store as is
- D) Extract the object and parse it

<details><summary>Answer</summary>

**D.** Direct parsing of such an answer fails.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to specify for "no data"?

- A) An explicit value: `null` or an empty list
- B) Nothing
- C) A random number
- D) The word "no" in any field

<details><summary>Answer</summary>

**A.** Otherwise the model invents a value.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why keep the schema minimal?

- A) The key is cheaper
- B) Fewer fields — fewer errors
- C) The network is faster
- D) JSON requires it

<details><summary>Answer</summary>

**B.** Nested structures break more often.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How to repair an invalid answer?

- A) Drop it silently
- B) Raise the temperature
- C) Retry with the errors described and an attempt limit
- D) Retry endlessly

<details><summary>Answer</summary>

**C.** Two attempts were enough in the example.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Does schema enforcement guarantee truth of values?

- A) Yes, fully
- B) Yes, for strings
- C) Only for numbers
- D) No: only the form

<details><summary>Answer</summary>

**D.** Checking meaning remains with code.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What besides types is worth checking?

- A) Ranges, enumerations, consistency, truncation
- B) Only the text color
- C) Only string length
- D) Nothing

<details><summary>Answer</summary>

**A.** A formally correct value may be meaningless.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to extract JSON from an answer with code blocks?

- A) Split on commas
- B) Take from the first `{` to the last `}`
- C) Remove all spaces
- D) Convert to upper case

<details><summary>Answer</summary>

**B.** That is how `extract_json` in the example works.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why limit retries?

- A) The model gets offended
- B) The limit is only for chat
- C) Each retry costs money and time
- D) JSON requires it

<details><summary>Answer</summary>

**C.** An endless repair loop is dangerous.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does `True` pass `isinstance(x, int)`?

- A) It is a Python bug
- B) `True` equals a string
- C) It depends on the model
- D) `bool` is a subclass of `int`

<details><summary>Answer</summary>

**D.** That is why `bool` is rejected separately.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What can schema enforcement leave unfixed?

- A) Truncation by `max_tokens` and meaningless values
- B) Field types
- C) The presence of brackets
- D) Field names

<details><summary>Answer</summary>

**A.** The form is guaranteed, truth is not.
→ [Expert theory](expert.en.md)

</details>

---
title: "Quiz: prompt engineering"
lang: en
track: llm
kind: module
doc: quiz
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Quiz: prompt engineering

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What best conveys the desired answer format?

- A) A higher temperature
- B) A few "input — output" examples
- C) The word "please"
- D) Capital letters

<details><summary>Answer</summary>

**B.** Few-shot shows the format and category boundaries.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How should instructions be phrased?

- A) Write as briefly as possible
- B) Not mention the audience
- C) Say what to do, with criteria and a format
- D) Only list prohibitions

<details><summary>Answer</summary>

**C.** Clarity and specifics beat cleverness.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why include a rule for a missing answer?

- A) To speed up the answer
- B) To enlarge the context window
- C) To turn off temperature
- D) So the model has a legitimate way not to invent

<details><summary>Answer</summary>

**D.** For example, the answer UNKNOWN.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `Template.substitute` do for a missing field?

- A) Raises `KeyError`
- B) Substitutes an empty string
- C) Leaves `$task` in the text
- D) Substitutes `None`

<details><summary>Answer</summary>

**A.** In the example the output is `missing field: 'task'`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Where do few-shot examples usually go in an API dialogue?

- A) They cannot be passed
- B) In the message history as user–assistant pairs
- C) Only in the model name
- D) In the temperature parameter

<details><summary>Answer</summary>

**B.** The example assembled 8 messages: system, 3 pairs and the query.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does asking for step-by-step reasoning give?

- A) Guarantees a correct answer
- B) Turns off hallucinations
- C) Helps on multi-step tasks but lengthens the answer
- D) Always speeds work up

<details><summary>Answer</summary>

**C.** Separate the result with a tag or a field.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Do delimiter tags protect against prompt injection?

- A) They protect fully
- B) They have no effect
- C) They work only for JSON
- D) They lower the risk but do not remove it

<details><summary>Answer</summary>

**D.** Minimal privileges and checks are also needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to do with JSON received from a model?

- A) Parse and validate, retry on error
- B) Use as is
- C) Store without checking
- D) Execute as code

<details><summary>Answer</summary>

**A.** A model may return invalid JSON.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you fairly compare two prompt versions?

- A) Ask the model which is better without checking
- B) Run one set of cases, repeat, compare a metric
- C) Compare on one answer
- D) Pick the longer one

<details><summary>Answer</summary>

**B.** The stub in the example gave 5 of 6.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why remove the closing tag from foreign text?

- A) To enable reasoning
- B) To speed up the network
- C) So the text cannot "escape" the data block
- D) To reduce the number of tokens

<details><summary>Answer</summary>

**C.** It is one layer of defense, not the only one.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does improvement on one example prove nothing?

- A) The model memorizes the example forever
- B) The prompt cannot be changed
- C) There is no such thing as a metric
- D) The result is nondeterministic and may be noise

<details><summary>Answer</summary>

**D.** A case set and repeats are needed.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 When is fine-tuning better than a prompt?

- A) For a narrow stable task where a prompt is not enough
- B) Always
- C) Never
- D) Only for chatbots

<details><summary>Answer</summary>

**A.** A prompt is faster and cheaper, so start with it.
→ [Expert theory](expert.en.md)

</details>

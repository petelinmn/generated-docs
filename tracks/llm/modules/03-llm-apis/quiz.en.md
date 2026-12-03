---
title: "Quiz: working with LLM APIs"
lang: en
track: llm
kind: module
doc: quiz
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Quiz: working with LLM APIs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does it mean that an LLM API is stateless?

- A) The key changes on every request
- B) The client sends the whole dialogue history in every request
- C) The server stores the dialogue forever
- D) The model is fine-tuned on every request

<details><summary>Answer</summary>

**B.** The client adds the assistant's answer to the history itself.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where should an API key be kept?

- A) In a public repository
- B) In web page code
- C) In an environment variable or a secrets manager
- D) In source code

<details><summary>Answer</summary>

**C.** Call the API from a server.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does the Anthropic Messages API style differ from OpenAI Chat Completions in the system message?

- A) There is no difference
- B) Anthropic has none at all
- C) For OpenAI it is in a header
- D) For Anthropic it is a separate field, for OpenAI the first message

<details><summary>Answer</summary>

**D.** These fields are visible in the JSON of the comparison example.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `max_tokens` set?

- A) The limit of the answer length
- B) The size of the context window
- C) The number of retries
- D) The temperature

<details><summary>Answer</summary>

**A.** Hitting the limit cuts the answer off.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why are real APIs not called in tests?

- A) There are no tests for LLMs
- B) A test should be fast, deterministic and free
- C) The API forbids tests
- D) A stub is more accurate than a model

<details><summary>Answer</summary>

**B.** The client is replaced by a stub.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How should a request be retried on 429?

- A) Endlessly without delay
- B) Change the key
- C) Exponential backoff with jitter, respecting `retry-after`
- D) Immediately in a loop

<details><summary>Answer</summary>

**C.** In the example the first pause came from the server's hint.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which statuses are reasonable to retry?

- A) 400 and 401
- B) Any 4xx
- C) Only 200
- D) 429 and 5xx

<details><summary>Answer</summary>

**D.** Client errors will not fix themselves by retrying.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is SSE?

- A) An event stream over HTTP: `data:` lines
- B) An encryption format
- C) A database protocol
- D) A model type

<details><summary>Answer</summary>

**A.** It delivers an answer in parts.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does a dialogue get more expensive faster than the number of turns?

- A) Output tokens get cheaper
- B) The history is sent again, input tokens accumulate
- C) The token price grows
- D) The provider charges per turn

<details><summary>Answer</summary>

**B.** In the example 20 turns cost 3.59 times more than 20 single ones.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why jitter in the delay?

- A) To bypass the limit
- B) To encrypt the request
- C) So clients do not retry at the same moment
- D) To speed up the retry

<details><summary>Answer</summary>

**C.** It lowers load peaks.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is dangerous about retrying a state-changing request?

- A) The key becomes invalid
- B) The answer gets shorter
- C) Nothing
- D) The action may run twice without idempotency

<details><summary>Answer</summary>

**D.** An idempotency key or a check is needed.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How do you notice an answer was cut by the token limit?

- A) Check the stop reason in the response
- B) By the text length in characters
- C) There is no way
- D) By the temperature

<details><summary>Answer</summary>

**A.** Otherwise the cut-off goes unnoticed.
→ [Expert theory](expert.en.md)

</details>

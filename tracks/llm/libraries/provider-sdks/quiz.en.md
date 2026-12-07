---
title: "Quiz: Provider SDKs"
lang: en
track: llm
kind: library
doc: quiz
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: Provider SDKs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does the SDK get the key by default?

- A) From the browser
- B) From an environment variable
- C) From `config.py`
- D) From git config

<details><summary>Answer</summary>

**B.** The key must not be in code.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Is `max_tokens` required in Anthropic Messages?

- A) Only when streaming
- B) Only with tools
- C) Yes
- D) No

<details><summary>Answer</summary>

**C.** Without it the request is invalid.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which convenience property holds the text in OpenAI Responses?

- A) `content[0]`
- B) `completion`
- C) `answer`
- D) `output_text`

<details><summary>Answer</summary>

**D.** It is an SDK property.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `base_url`?

- A) The API address: may point at a gateway or local server
- B) The docs address
- C) A pip proxy
- D) A path to the model

<details><summary>Answer</summary>

**A.** This is how compatible servers are used.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The server returned 429 with default `max_retries`. What does the SDK do?

- A) Switches the model
- B) Retries up to twice
- C) Raises at once
- D) Retries forever

<details><summary>Answer</summary>

**B.** Two retries by default.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 And on a 400?

- A) Fixes the request
- B) Returns an empty reply
- C) An exception with no retries
- D) Two retries

<details><summary>Answer</summary>

**C.** Retrying would not help.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What should an adapter even out?

- A) Every parameter of every provider
- B) Prices
- C) Model behaviour
- D) What the application uses

<details><summary>Answer</summary>

**D.** Behaviour cannot be evened out.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why a semaphore with `gather`?

- A) To cap simultaneous requests
- B) To speed up replies
- C) To keep order
- D) To retry errors

<details><summary>Answer</summary>

**A.** `gather` keeps order anyway.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Your loop makes 3 attempts and the SDK 2 retries. The maximum number of requests?

- A) 6
- B) 9
- C) 5
- D) 3

<details><summary>Answer</summary>

**B.** Three attempts of three requests.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is needed before switching providers in production?

- A) Raise the timeout
- B) Disable retries
- C) Run evals on your own tasks
- D) Only change `base_url`

<details><summary>Answer</summary>

**C.** Behaviour differs.
→ [Expert theory](expert.en.md)

</details>

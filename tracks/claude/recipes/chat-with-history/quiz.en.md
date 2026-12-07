---
title: "Quiz: Chat with Claude"
lang: en
track: claude
kind: recipe
doc: quiz
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Quiz: Chat with Claude

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to send on the second turn?

- A) Only the previous answer
- B) The whole history and the new question
- C) Only the new question
- D) A session ID

<details><summary>Answer</summary>

**B.** The API is stateless.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is the text in a reply?

- A) In `choices[0]`
- B) In `completion`
- C) In `content` blocks of type `text`
- D) In the message's `text` field

<details><summary>Answer</summary>

**C.** `content` is a list of blocks.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to give the assistant standing instructions?

- A) A message with `role: admin`
- B) An HTTP header
- C) The model name
- D) With the `system` parameter

<details><summary>Answer</summary>

**D.** `system` is separate from `messages`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why stream?

- A) To show the answer as it is generated
- B) Cheaper tokens
- C) More context
- D) To store history

<details><summary>Answer</summary>

**A.** The cost is the same.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `stop_reason == "max_tokens"` means:

- A) All is fine
- B) The answer is incomplete
- C) The context overflowed
- D) A key error

<details><summary>Answer</summary>

**B.** The window case is `model_context_window_exceeded`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A call failed after the question was appended. What matters?

- A) Switch the model
- B) Raise `max_tokens`
- C) Not to leave an unanswered question by mistake
- D) Clear the whole history

<details><summary>Answer</summary>

**C.** Roll back or retry.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 When does the prompt cache hit?

- A) Always
- B) Only when streaming
- C) If the question repeats anywhere
- D) The request prefix is unchanged and not expired

<details><summary>Answer</summary>

**D.** The beginning of the request is compared.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `count_tokens` count?

- A) Input tokens of a prospective request
- B) Output tokens
- C) The remaining quota
- D) The price

<details><summary>Answer</summary>

**A.** No reply is generated yet.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The history has a `tool_use`. What must trimming avoid?

- A) Counting tokens
- B) Removing it without its `tool_result` or vice versa
- C) Removing both
- D) Removing the oldest

<details><summary>Answer</summary>

**B.** The API rejects a broken pair.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A stream broke midway. What is correct?

- A) Delete the history
- B) Raise the budget
- C) Not treating the partial text as a finished reply
- D) Append as is and go on

<details><summary>Answer</summary>

**C.** Retry the turn.
→ [Expert theory](expert.en.md)

</details>

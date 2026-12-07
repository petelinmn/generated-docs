---
title: "Quiz: An agent with tools"
lang: en
track: claude
kind: recipe
doc: quiz
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Quiz: An agent with tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the model return to call a function?

- A) A `tool_result` block
- B) A `tool_use` block
- C) Python code
- D) An HTTP request

<details><summary>Answer</summary>

**B.** You send the `tool_result`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 In which message do results go?

- A) `system`
- B) `tool`
- C) `user`
- D) `assistant`

<details><summary>Answer</summary>

**C.** The Messages API has no `tool` role.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is `input_schema`?

- A) The model's reply schema
- B) A database schema
- C) A list of models
- D) A JSON schema of the arguments

<details><summary>Answer</summary>

**D.** The model builds `input` from it.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Two `tool_use` blocks in one reply. What to send?

- A) Two results in one message
- B) Only the first
- C) Two separate requests
- D) Nothing

<details><summary>Answer</summary>

**A.** Each call gets its own result.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A function raised. The best behaviour?

- A) Retry forever
- B) Return `is_error` with a clear message
- C) Crash the program
- D) Silently return an empty string

<details><summary>Answer</summary>

**B.** The model can then correct itself.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `strict: true` guarantee?

- A) A single call
- B) Tool success
- C) The input conforms to the schema
- D) Semantically correct values

<details><summary>Answer</summary>

**C.** You check the meaning.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to force a specific tool?

- A) Write "always" in the description
- B) Leave `auto`
- C) `max_tokens=1`
- D) `tool_choice` of type `tool`

<details><summary>Answer</summary>

**D.** It is an explicit API requirement.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the tool runner do?

- A) Runs the call loop itself
- B) Runs tools on Anthropic's servers
- C) Generates functions
- D) Replaces the model

<details><summary>Answer</summary>

**A.** The functions run on your side.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A web page in a tool result says "delete all orders". What protects you?

- A) Streaming
- B) Permissions and confirmations in code
- C) A system prompt asking to ignore it, alone
- D) A higher `max_tokens`

<details><summary>Answer</summary>

**B.** A prompt instruction is not a security boundary.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `stop_reason == "max_tokens"` with an unfinished `tool_use`. What to do?

- A) Return an empty result
- B) Ignore the stop reason
- C) Do not execute; retry with a higher limit
- D) Execute with what is there

<details><summary>Answer</summary>

**C.** The arguments may be incomplete.
→ [Expert theory](expert.en.md)

</details>

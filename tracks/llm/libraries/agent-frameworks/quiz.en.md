---
title: "Quiz: Agent frameworks"
lang: en
track: llm
kind: library
doc: quiz
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: Agent frameworks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What makes an agent an agent?

- A) Streaming the reply
- B) The model chooses the next action in a loop
- C) Having a system prompt
- D) Using a framework

<details><summary>Answer</summary>

**B.** A framework is not required.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What must be bounded?

- A) The number of users
- B) The reply language
- C) Steps and spending
- D) Tool name length

<details><summary>Answer</summary>

**C.** Otherwise it may loop.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does tracing give?

- A) A faster model
- B) Injection protection
- C) Free tokens
- D) Visibility of every step

<details><summary>Answer</summary>

**D.** Without it errors are opaque.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The steps are known in advance. What to use?

- A) Ordinary code or a graph
- B) Several agents
- C) A free agent
- D) Fine-tuning

<details><summary>Answer</summary>

**A.** Simpler and more reliable.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The process died after an action but before saving state. The risk?

- A) A key leak
- B) The action repeats on resume
- C) Losing the model
- D) None

<details><summary>Answer</summary>

**B.** Idempotency is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Approval is only a UI button. The problem?

- A) The model cannot see it
- B) No problem
- C) The server acts without it
- D) The button is slow

<details><summary>Answer</summary>

**C.** Enforce on the server.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why split into agents?

- A) It is always cheaper
- B) A protocol requires it
- C) To avoid tests
- D) Different tools, rights and clean context

<details><summary>Answer</summary>

**D.** Without such a reason it is unnecessary.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to check before upgrading a framework?

- A) Run the task set and load old state
- B) Only installation
- C) Log colours
- D) Nothing

<details><summary>Answer</summary>

**A.** Behaviour and format may change.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 An agent misbehaves and the framework hides the prompt. First step?

- A) Raise the step limit
- B) Capture the exact model request
- C) Switch models
- D) Add an agent

<details><summary>Answer</summary>

**B.** Look at what is really sent.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The SDK retries twice and the framework makes 3 attempts. Maximum requests per step?

- A) 6
- B) 3
- C) 9
- D) 5

<details><summary>Answer</summary>

**C.** 3 × 3.
→ [Expert theory](expert.en.md)

</details>

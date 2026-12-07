---
title: "Quiz: An agent with tools"
lang: en
track: llm
kind: recipe
doc: quiz
slug: agent-with-tools
part: 2
tags: [agents, tool-use, sandbox, path-traversal, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: An agent with tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who executes a tool?

- A) The user's browser
- B) Your code
- C) The model
- D) The provider, always

<details><summary>Answer</summary>

**B.** The model only asks.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What to return to the model on an exception?

- A) Nothing; kill the process
- B) The old result
- C) An error description marked as such
- D) An empty string

<details><summary>Answer</summary>

**C.** It can recover.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A safe way to evaluate an expression:

- A) `eval`
- B) `exec`
- C) `os.system`
- D) AST walking with an allow list

<details><summary>Answer</summary>

**D.** Allowed nodes only.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which tool is most dangerous?

- A) An arbitrary shell command
- B) An allow-listed calculator
- C) Reading one directory
- D) Searching notes

<details><summary>Answer</summary>

**A.** Unbounded power.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The check `str(path).startswith("/data/ws")`. What slips through?

- A) Nothing
- B) `/data/ws-secret/key`
- C) `/etc/passwd`
- D) `/data/ws/a`

<details><summary>Answer</summary>

**B.** Compare paths, not strings.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A mail in a tool result says to delete files. A reliable defence?

- A) Lower temperature
- B) Shorter mails
- C) Permissions and approvals in code
- D) A line in the system prompt

<details><summary>Answer</summary>

**C.** Models can be fooled.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why return short results?

- A) Models cannot read long ones
- B) A protocol requirement
- C) For path safety
- D) They occupy context on every later step

<details><summary>Answer</summary>

**D.** Cost grows each step.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is an idempotent tool?

- A) A repeat call changes nothing further
- B) Called once ever
- C) Takes no arguments
- D) Never errors

<details><summary>Answer</summary>

**A.** It matters with retries.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The agent must run code it wrote. The minimum protection?

- A) Asking it not to write harmful code
- B) An isolated environment without secrets or needless network, with limits
- C) A regex check of the code
- D) `try/except`

<details><summary>Answer</summary>

**B.** Text filters are bypassed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The approval says "save a report" while the call is `rm`. The design flaw:

- A) No streaming
- B) Wrong language
- C) A retelling is shown instead of the actual call
- D) Too few steps

<details><summary>Answer</summary>

**C.** Show the name and arguments.
→ [Expert theory](expert.en.md)

</details>

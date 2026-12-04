---
title: "Quiz: LLM security"
lang: en
track: llm
kind: module
doc: quiz
slug: 16-security
part: 3
tags: [llm,security,prompt-injection,owasp,guardrails,excessive-agency]
versions: "Python 3.15; provider-neutral, stubbed model; OWASP Top 10 for LLM Applications 2025"
status: draft
updated: 2026-12-04
---

# Quiz: LLM security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does indirect injection differ from direct?

- A) It needs access to the weights
- B) Hostile instructions are hidden in data the model reads
- C) It happens only in the system prompt
- D) The model itself does it

<details><summary>Answer</summary>

**B.** The adversary is the data author, not the user.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Can an API key be kept in the system prompt?

- A) Yes, at a low temperature
- B) Yes, if the prompt is short
- C) No: a prompt can be extracted, keep secrets in code and the environment
- D) Yes, if you write "do not reveal"

<details><summary>Answer</summary>

**C.** A phrase in a prompt is not protection.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a `startswith` check do for `docs-secret` with root `docs`?

- A) Rejects the path
- B) Raises an exception
- C) Normalizes the path
- D) Lets the path through although it is another directory

<details><summary>Answer</summary>

**D.** Use `resolve()` and `is_relative_to`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How should model output going into HTML be treated?

- A) As untrusted input: escape it
- B) As trusted, since the model wrote it
- C) Output as is
- D) Encrypt it

<details><summary>Answer</summary>

**A.** Otherwise XSS is possible.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is in the lethal trifecta?

- A) Model, database, cache
- B) Private data, untrusted content, a channel out
- C) Tokens, temperature, context
- D) Prompt, answer, log

<details><summary>Answer</summary>

**B.** Remove a leg to block exfiltration.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which agent actions does a human confirm?

- A) All indiscriminately
- B) None
- C) Irreversible and external: sending, deleting, paying
- D) Only reading

<details><summary>Answer</summary>

**C.** The confirmation shows the real arguments.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why can a markdown image be a leak channel?

- A) Images store model weights
- B) Because of the PNG format
- C) It is impossible
- D) On rendering the browser requests a URL that encodes a secret

<details><summary>Answer</summary>

**D.** Render images only from allowed domains.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a canary in the system prompt give?

- A) A signal that the prompt leaked
- B) Protection from a leak
- C) Faster answers
- D) Encryption

<details><summary>Answer</summary>

**A.** It is monitoring, not protection.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does a phrase blacklist not solve the problem?

- A) It is forbidden by law
- B) It is bypassed by character swaps, spaces, synonyms and encoding
- C) It is too fast
- D) It breaks JSON

<details><summary>Answer</summary>

**B.** Architectural measures are needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does the MCP specification forbid regarding tokens?

- A) Keeping tokens in memory
- B) Issuing tokens to clients
- C) Accepting tokens not issued to the server itself (token passthrough)
- D) Using OAuth

<details><summary>Answer</summary>

**C.** Otherwise limits and audit are bypassed.
→ [Expert theory](expert.en.md)

</details>

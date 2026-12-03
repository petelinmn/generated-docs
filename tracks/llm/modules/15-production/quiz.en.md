---
title: "Quiz: LLMs in production"
lang: en
track: llm
kind: module
doc: quiz
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Quiz: LLMs in production

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 When should a budget refuse?

- A) Once a month
- B) Before spending
- C) After spending
- D) Never

<details><summary>Answer</summary>

**B.** In the example the third request was blocked at 0.8 spent.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why look at percentiles rather than the mean?

- A) Percentiles are simpler
- B) No difference
- C) The mean hides the tail of slow requests
- D) The mean is miscalculated

<details><summary>Answer</summary>

**C.** Mean 1.85 s, p95 9.5 s.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to write to logs?

- A) Whole prompts
- B) API keys
- C) Passwords
- D) Identifier, model, tokens, latency, status

<details><summary>Answer</summary>

**D.** Without secrets and personal data.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What lowers cost?

- A) Short prompts, prefix cache, a small model for simple tasks
- B) More retries
- C) More history
- D) Always more examples

<details><summary>Answer</summary>

**A.** And a `max_tokens` limit.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What improves the feeling of speed for long answers?

- A) Nothing
- B) Streaming
- C) More temperature
- D) More tokens

<details><summary>Answer</summary>

**B.** The time to first token matters.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What goes first on failure?

- A) Stopping
- B) Changing the key
- C) Retries with backoff, then a fallback model
- D) Straight to the fallback

<details><summary>Answer</summary>

**C.** The fallback is verified by an eval.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `redact` do in the example?

- A) Encrypts the text
- B) Deletes everything
- C) Translates
- D) Replaces email addresses with a label

<details><summary>Answer</summary>

**D.** Result: `Write to [email] or [email]`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Do simple rules fully protect against injection?

- A) No: they catch only the obvious
- B) Yes
- C) Yes, for JSON
- D) Only for code

<details><summary>Answer</summary>

**A.** Rights and confirmations are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to roll out a prompt change safely?

- A) Only in the evening
- B) An eval in CI, gradual rollout, rollback
- C) To everyone at once
- D) Without checks

<details><summary>Answer</summary>

**B.** Version the prompts.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What to do about provider limits?

- A) Retry instantly
- B) Change the key
- C) Queues and limiting concurrency
- D) Ignore

<details><summary>Answer</summary>

**C.** Watch for 429 responses.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is p95 on 10 measurements by nearest rank?

- A) The mean
- B) The smallest
- C) The median
- D) The largest value

<details><summary>Answer</summary>

**D.** k = ceil(0.95·10) = 10.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What is dangerous about a fallback model?

- A) It answers differently in format and quality
- B) Nothing
- C) It is free
- D) It is always faster

<details><summary>Answer</summary>

**A.** Run an eval on it.
→ [Expert theory](expert.en.md)

</details>

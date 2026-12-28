---
title: "Quiz: Harness engineering"
lang: en
track: llm
kind: module
doc: quiz
slug: 12a-harness-engineering
part: 2
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Harness engineering

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is an agent harness?

- A) Only the system prompt
- B) Everything in the agent except the model
- C) The model weights
- D) A test suite and nothing else

<details><summary>Answer</summary>

**B.** The prompt and the tests are parts of the harness, not the whole.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which of these is a sensor rather than a guide?

- A) The instruction file
- B) A tool description
- C) An example in the prompt
- D) Running tests after a change

<details><summary>Answer</summary>

**D.** A sensor acts after an action and gives feedback.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 The agent must not delete the database. What gives a guarantee?

- A) A request in the prompt
- B) A reminder in every message
- C) No permission for the action
- D) Choosing a stronger model

<details><summary>Answer</summary>

**C.** Only a restriction enforced by code is independent of model behaviour.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 The agent made the same mistake twice. What to do?

- A) Change the harness so the mistake does not recur
- B) Ask again
- C) Raise the temperature
- D) Disable the tests

<details><summary>Answer</summary>

**A.** That is the improvement loop: find the cause in the trace, then add a means.

→ [Basics](basics.en.md)

</details>

## 5. 🟢 Which check is computational?

- A) Review by another model
- B) A linter
- C) Style grading by an LLM judge
- D) The builder's view of its own work

<details><summary>Answer</summary>

**B.** A linter gives the same result every time and uses no model.

→ [Basics](basics.en.md)

</details>

## 6. 🟡 What helps continue a long task in a new session? (several answers)

- A) A progress file
- B) The git history
- C) The model's memory of the previous call
- D) A task list with statuses

<details><summary>Answer</summary>

**A, B, D.** The model keeps no state between calls.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does a context reset differ from compaction?

- A) Not at all
- B) A reset fine-tunes the model
- C) A reset starts a clean session and passes state through files
- D) Compaction deletes the repository

<details><summary>Answer</summary>

**C.** Compaction keeps the session with a digest of the history.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why a separate evaluator?

- A) It is always right
- B) A model tends to overrate its own work
- C) It is cheaper than one agent
- D) It replaces tests

<details><summary>Answer</summary>

**B.** An evaluator is easier to make strict, but it also errs and costs money.

→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is better in the instruction file of a large project?

- A) The whole documentation
- B) The history of all decisions in one file
- C) An empty file
- D) A short table of contents linking to details

<details><summary>Answer</summary>

**D.** A big file takes up context and goes stale.

→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What should a sensor message addressed to an agent contain?

- A) What is wrong and how to fix it
- B) Only an error code
- C) An apology
- D) The whole build log

<details><summary>Answer</summary>

**A.** The model reads the text: a hint cuts the number of attempts.

→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 The tests turned green after the agent's change. What does it prove?

- A) The task is done
- B) The code is secure
- C) The checks that were run pass
- D) The tests were not changed

<details><summary>Answer</summary>

**C.** A test may have been weakened and uncovered behaviour broken.

→ [Expert](expert.en.md)

</details>

## 12. 🔴 A sensor has not fired for three months. What to do?

- A) Consider quality perfect
- B) Introduce an error on purpose and check that it is caught
- C) Delete all sensors
- D) Change the model

<details><summary>Answer</summary>

**B.** Silence may mean the check checks nothing.

→ [Expert](expert.en.md)

</details>

## 13. 🔴 Open question: a stronger model is out. What to do with the harness?

<details><summary>Answer</summary>

Neither assume the old harness is right nor throw it away: on an unchanged task set switch components off one at a time and compare result and price. Access restrictions stay: they guard against consequences rather than compensate for model weakness.

→ [Expert](expert.en.md)

</details>

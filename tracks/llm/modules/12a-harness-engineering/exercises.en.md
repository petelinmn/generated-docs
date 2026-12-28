---
title: "Exercises: Harness engineering"
lang: en
track: llm
kind: module
doc: exercises
slug: 12a-harness-engineering
part: 2
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Harness engineering

🌐 [Русский](exercises.ru.md) · **English**

Design tasks: no code needed, the answer is a table or a list of measures.

## 1. 🟢 Guide or sensor

Sort these and mark which are computational and which inferential: a) a conventions file; b) a type check; c) review by a second agent; d) an example of a good commit message; e) a response time test.

<details><summary>Hint</summary>

Ask about each: does it act before or after? Is a model needed to get the result?

</details>

<details><summary>Solution</summary>

a) guide; b) computational sensor; c) inferential sensor; d) guide; e) computational sensor.

</details>

## 2. 🟡 From a mistake to a measure

A support agent promised a customer a refund that the rules do not allow. Propose three measures of different reliability.

<details><summary>Hint</summary>

One measure is information, another a check, a third permissions.

</details>

<details><summary>Solution</summary>

Guide: the rule and a link to the refund terms in the instructions. Sensor: a check of the answer for payment promises against the result of a tool that computes refund eligibility. Restriction: money is refunded only by a tool that checks the terms in code, and amounts above a threshold are approved by an employee. The third measure protects the money but not the wording of a promise, so the first two are needed too.

</details>

## 3. 🟡 A long task

An agent has to move 300 files to a new version of a library. Describe the state on disk, the order of a session and the definition of done.

<details><summary>Hint</summary>

What must a new session learn while remembering nothing?

</details>

<details><summary>Solution</summary>

State: a file list with statuses, a progress file with decisions taken, git. Session: read the state, make sure the build passes, take a small batch, migrate, run tests, commit, update statuses. Done: no files left in the list, search finds no old API, build and tests pass.

</details>

## 4. 🔴 Checking the benefit

The team added an evaluator agent. The cost of a task tripled. How do you decide whether to keep it?

<details><summary>Hint</summary>

What exactly does it catch that tests do not?

</details>

<details><summary>Solution</summary>

A task set, several runs with and without the evaluator, the model unchanged. Compare the share of solved tasks, false "done", cost and time. Go through the evaluator's remarks: what a test could catch moves into a test. Keep it for tasks where the gain justifies the price, and recheck when the model changes.

</details>

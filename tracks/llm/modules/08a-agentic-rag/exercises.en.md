---
title: "Exercises: Agentic RAG"
lang: en
track: llm
kind: module
doc: exercises
slug: 08a-agentic-rag
part: 2
tags: [llm, agentic-rag, rag, agents, retrieval]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Agentic RAG

🌐 [Русский](exercises.ru.md) · **English**

Design tasks: no code needed, the answer is a scheme, a table or a trace.

## 1. 🟢 Routing

The sources are: the shop rules base, the order database, the parcel tracking service. For each question name the sources and their order: a) "How many days do I have to return?"; b) "Where is my order A-101?"; c) "Am I owed compensation for the delay of order A-101?"; d) "Good evening!"

<details><summary>Hint</summary>

Which question depends both on a fact about the order and on a rule?

</details>

<details><summary>Solution</summary>

a) rules. b) order (shipment number), then tracking. c) order → tracking (how late) → compensation rules. d) no search.

</details>

## 2. 🟡 Reading a trace

```text
question: Is express delivery to Berlin refunded if it was late?
step 1  search("express delivery") -> [D-1] Express delivery takes 1-2 days.
step 2  search("express delivery") -> [D-1] Express delivery takes 1-2 days.
step 3  search("express delivery") -> [D-1] Express delivery takes 1-2 days.
step 4  answer: Yes, late express delivery is refunded.
```

Name all the problems and describe what the agent should have done.

<details><summary>Hint</summary>

Look at the queries, at what D-1 says and at what the answer rests on.

</details>

<details><summary>Solution</summary>

Three identical queries; the query lost the words about refunds and delay; D-1 says nothing about compensation; the answer is not supported by a source. Needed: forbid repeats, rewrite ("compensation for late express delivery"), and on failure say honestly that the condition was not found.

</details>

## 3. 🟡 Evaluation set

Write six check questions, one per type: simple, compound, multi-step, without an answer in the corpus, needing no search, with an outdated document. Record the expected behaviour for each.

<details><summary>Hint</summary>

Expected behaviour is not only the answer but the actions: which searches should or should not happen.

</details>

<details><summary>Solution</summary>

| Type | Question | Expectation |
|---|---|---|
| simple | return period | one search, a link to the rule |
| compound | how a return differs from an exchange | two queries, both rules |
| multi-step | can the headphones from the order be returned | order, rule, exception |
| no answer | a pensioner discount in Norway that is not in the base | say it was not found |
| no search | a thank-you | zero searches |
| outdated | return period when two versions exist | only the current one |

</details>

## 4. 🔴 Adoption decision

The help desk gets 100,000 questions a day, 85% of them simple. Plain RAG answers the simple ones well and the rest poorly. Propose an architecture and a way to check that it pays off.

<details><summary>Hint</summary>

Not all questions have to take the same path.

</details>

<details><summary>Solution</summary>

Route by complexity first: simple questions take the pipeline, the rest a loop with a step limit. On a labelled set measure routing errors, quality by type, and cost and latency of both branches. A fallback: if the pipeline did not find enough data, the question goes to the loop. Payback is the gain in correct answers on 15% of questions compared with the added cost.

</details>

---
title: "Quiz: Agentic RAG"
lang: en
track: llm
kind: module
doc: quiz
slug: 08a-agentic-rag
part: 2
tags: [llm, agentic-rag, rag, agents, retrieval]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Agentic RAG

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What distinguishes agentic RAG from plain RAG?

- A) A larger vector database
- B) The model controls retrieval at run time
- C) No prompt
- D) Mandatory fine-tuning

<details><summary>Answer</summary>

**B.** The model decides whether to search, where, what to ask and whether to repeat. The database and training are unrelated.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 A customer writes "thanks, all clear". What is reasonable?

- A) Search for that phrase
- B) Run three searches
- C) Reply without searching
- D) Start subagents

<details><summary>Answer</summary>

**C.** It is not a question about data; search would only add random fragments and cost.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which question most needs multi-step retrieval?

- A) "What is the return period?"
- B) "Where is the pickup point?"
- C) "Hello"
- D) "Does an exception to the return rules apply to my order?"

<details><summary>Answer</summary>

**D.** It needs the order, the rule and the exception, and the next query depends on what was found.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Who sets the limit on the number of steps?

- A) The application code
- B) The model while working
- C) The vector database
- D) The user in every question

<details><summary>Answer</summary>

**A.** The model may decide the data suffices, but the limit must hold independently of it.

→ [Basics](basics.en.md)

</details>

## 5. 🟢 Three fragments are on topic but lack the condition that matters. What does this mean?

- A) Answer: everything is relevant
- B) Relevant but not sufficient
- C) The rule does not exist
- D) Search is broken

<details><summary>Answer</summary>

**B.** Relevance and sufficiency are different checks.

→ [Basics](basics.en.md)

</details>

## 6. 🟡 Which set of grades does CRAG use?

- A) Good, Bad, Empty
- B) IsRel, IsSup, IsUse
- C) Correct, Incorrect, Ambiguous
- D) Low, Medium, High

<details><summary>Answer</summary>

**C.** IsRel, IsSup, IsUse are Self-RAG tokens, not CRAG grades.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the classifier in Adaptive-RAG choose?

- A) The embedding model
- B) The chunk size
- C) The answer language
- D) No search, one step or several steps

<details><summary>Answer</summary>

**D.** The strategy is matched to question complexity.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does the next search query come from in IRCoT?

- A) From the latest sentence of reasoning
- B) Always from the original question
- C) From a document title
- D) The user types it

<details><summary>Answer</summary>

**A.** Reasoning and retrieval alternate: the new sentence becomes the query.

→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How should agentic RAG be compared with plain RAG? (several answers)

- A) Separately by question type
- B) By one successful example only
- C) Including latency and cost
- D) Including questions with no answer in the corpus

<details><summary>Answer</summary>

**A, C, D.** One example proves nothing, especially with non-determinism.

→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Where are document permissions checked?

- A) In the prompt: "do not show others' data"
- B) In the search tool's code
- C) In the model's answer
- D) Nowhere if the database is internal

<details><summary>Answer</summary>

**B.** A plea in the prompt can be bypassed, a filter in code cannot.

→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 The constant part is 2,000 tokens, each step adds 1,500. How many times larger is the total input over 10 calls than over 5?

- A) 1.5
- B) 2
- C) 3.5
- D) 10

<details><summary>Answer</summary>

**C.** 87,500 against 25,000: the history is resent at every step.

→ [Expert](expert.en.md)

</details>

## 12. 🔴 Search returned nothing. Which conclusion is correct?

- A) There is no such rule
- B) The model knows the answer itself
- C) Repeat the same query until it works
- D) This query found nothing in this source

<details><summary>Answer</summary>

**D.** Absence from the results does not prove absence of the fact.

→ [Expert](expert.en.md)

</details>

## 13. 🔴 Open question: plain RAG often finds an outdated version of the rules. Will agentic RAG help?

<details><summary>Answer</summary>

Not by itself: the loop will find both versions and may choose either. It needs dates and versions in metadata, a filter for the current version and removal of old ones from the index.

→ [Expert](expert.en.md)

</details>

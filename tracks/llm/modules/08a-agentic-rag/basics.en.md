---
title: "Agentic RAG: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 08a-agentic-rag
part: 2
tags: [llm, agentic-rag, rag, agents, retrieval]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Agentic RAG: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** modules [07 · RAG](../07-rag/basics.en.md) and [08 · Agents](../08-agents/basics.en.md) · **Time:** ~1 h

## What this module is about

In the [RAG module](../07-rag/basics.en.md) the help desk of an online shop answers from documents: it searches for fragments by the question, puts them into the prompt and asks the model to answer with sources. This works while the answer sits in one fragment and the question resembles the document text. A customer, however, asks: "Can I return the headphones from my order?" This needs the order data, the general return rule and an exception to it, and the need to look for the exception becomes known only after the first search.

In the [agents module](../08-agents/basics.en.md) the model already chooses the next step from the results of the previous ones. Agentic RAG joins the two ideas.

By the end of the module the reader can:

- explain how agentic RAG differs from plain RAG;
- name the decisions the model makes in it;
- tell from a trace at which step retrieval went wrong;
- decide whether the extra cost is justified for a task.

## What is wrong with a single search

Plain RAG is a pipeline with fixed steps: question → search → a few nearest fragments → answer. It has four typical failures.

| Situation | What happens |
|---|---|
| The question has two parts | the fragments found answer only one |
| The question is worded differently from the document | "my parcel never arrived" misses the section "Breach of delivery times" |
| The needed fact depends on another fact | the second query cannot be written without the first result |
| No search is needed | for "thanks!" the pipeline still searches and mixes in random fragments |

The pipeline does not notice the failure: the model gets whatever was found and answers from it. The result is a confident, incomplete answer.

## Analogy: an information desk and a researcher

Plain RAG resembles an information desk clerk with one rule: open the index by the words of the question, hand out the top three pages and answer from them. Agentic RAG resembles a researcher: they work out what has to be learned, choose where to look, read, notice a gap, write a new query and stop when the answer is supported. The researcher handles harder questions but works longer, costs more and can get carried away.

## How the loop works

```mermaid
flowchart TD
    Q[question] --> P{search needed?}
    P -->|no| A[answer]
    P -->|yes| R[choose a source and write a query]
    R --> S[search]
    S --> G{relevant and sufficient?}
    G -->|no, limit not reached| R
    G -->|no, limit reached| F[say what is missing]
    G -->|yes| A
```

On the outside this is the same [agent loop](../08-agents/basics.en.md): decide, run a tool, look at the result, repeat. The difference is that the main tools here are search tools: vector search ([module 06](../06-embeddings/basics.en.md)), full-text search, a database query, web search, reading a file. Retrieval in agentic RAG does not have to be vector search.

## Decisions the model makes

### Search or not

A greeting, a request to change the answer format or a recalculation of known numbers needs no search. The opposite mistake is more dangerous: the model decides it knows the answer and replies without documents. So for questions about company rules, search is usually made mandatory in the instructions and checked in code.

### Where to search

This is **routing**: return rules live in the knowledge base, order contents in the order database, parcel status in the delivery service. The model chooses a tool by its description, so descriptions must state clearly what the source holds and what it does not.

### What to ask

- **Query rewriting:** "my parcel never arrived" becomes "breach of delivery times, compensation".
- **Query decomposition:** "how do return and exchange terms differ" becomes two queries.
- **Refinement from a result:** an exception for hygiene goods was found, and the next query asks which headphones belong to it.

### Is the result sufficient

The model, or a separate checking component, asks two questions: is a fragment related to the question, and are all fragments together enough to answer. These differ: three fragments can be on topic and still lack the condition that matters.

### When to stop

Stopping because the data suffices is the model's decision, while the limit on steps, time and cost is set by code. When the limit is reached, the right result is to say what was learned and what is missing, not to invent the rest.

## Scenario: returning headphones

The trace shows what happens step by step. Tools: `get_order` reads an order, `search_policies` searches the shop rules.

```text
question: Can I return the headphones from order A-101?

step 1  get_order(A-101)
        -> item: headphones, model H-20, delivered 20 days ago
step 2  search_policies("return period headphones")
        -> [P-3] Goods can be returned within 30 days.
        -> [P-7] Hygiene goods are excluded from returns.
step 3  search_policies("are headphones hygiene goods")
        -> [P-8] In-ear headphones are hygiene goods. Over-ear ones are not.
step 4  get_product(H-20)
        -> type: over-ear
step 5  answer: return is allowed, 10 days left [P-3][P-8]
```

### Walk-through

- Step 1 runs before searching the rules: without the order the product and the date are unknown.
- Step 2 returned two on-topic fragments. Plain RAG would stop here and could answer "no" because of P-7 or "yes" because of P-3.
- Step 3 comes from the content of P-7. This query could not be written in advance: that is multi-step retrieval.
- Step 4 again goes to the product catalogue rather than text search: the headphone type is a field, not a paragraph.
- The answer cites fragments, and the remaining period (30 − 20 = 10 days) can be checked against them.

## When to use

| Approach | Fits | Does not fit |
|---|---|---|
| plain RAG ([module 07](../07-rag/basics.en.md)) | one source, the answer in one or two fragments, cost and latency matter | compound and dependent questions |
| RAG with fixed improvements (rewriting, hybrid search, reranking) | search misses because of wording | the next query depends on what was found |
| agentic RAG | several sources, multi-step questions, research | simple high-volume questions |
| whole corpus in context ([module 12](../12-context-engineering/basics.en.md)) | few documents that rarely change | the corpus does not fit the window or is too costly per request |

A practical order: first plain RAG and a set of check questions ([module 10](../10-evals/basics.en.md)); then fixed improvements; agentic RAG when measurements show that the failures come from the single pass. The two can be combined: simple questions take the short path, hard ones go into the loop.

## Try it yourself

1. The headphones in the order turn out to be in-ear. At which step of the trace does the result change and what is the answer?
2. The `get_product` tool is removed from the trace. What should the agent answer?
3. The customer writes "thanks, all clear". How many searches are needed?

<details>
<summary>Answers</summary>

1. At step 4: the type is "in-ear", and P-8 forbids the return. Steps 1–3 do not change.
2. Say that the answer depends on the headphone type, and ask the customer or hand the question to an employee. Guessing the type from the model name is not acceptable.
3. None: it is not a question about data.

</details>

## Beginner mistakes

- ❌ Starting with an agent → ✅ measure plain RAG first.
- ❌ Searching forever until it "feels enough" → ✅ a limit in code and an honest refusal.
- ❌ Describing tools as "search over data" → ✅ say what exactly the source holds.
- ❌ Judging only the final answer → ✅ read the trace: which queries and which fragments.

## Summary

- Agentic RAG is RAG in which the model controls retrieval.
- The main decisions: whether to search, where, what to ask, whether it is enough, when to stop.
- The gain shows on compound and dependent questions.
- The price is more calls, higher latency and more variable results.
- Limits and checks are set by code, not by the model.

**Next:** which architectures and studied self-check methods exist, and how to tell that the loop really helps — in [advanced theory](advanced.en.md).

## Related materials

- Earlier: [07 · RAG](../07-rag/basics.en.md), [08 · Agents](../08-agents/basics.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Agentic Retrieval-Augmented Generation: A Survey on Agentic RAG (Singh et al.)](https://arxiv.org/abs/2501.09136)
- [Interleaving Retrieval with Chain-of-Thought Reasoning (Trivedi et al., IRCoT)](https://arxiv.org/abs/2212.10509)

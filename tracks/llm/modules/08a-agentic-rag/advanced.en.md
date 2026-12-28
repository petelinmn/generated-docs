---
title: "Agentic RAG: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 08a-agentic-rag
part: 2
tags: [llm, agentic-rag, rag, agents, retrieval]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Agentic RAG: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Degrees of freedom

"Agentic" is not a switch but a scale: the more decisions the model makes, the more flexible the system and the harder its behaviour is to predict.

| Degree | Who decides | Example |
|---|---|---|
| Pipeline | code | question → search → answer |
| Pipeline with branching | code, from a model's grade | if fragments are irrelevant, search another source |
| Router | the model picks a branch once | knowledge base, SQL or web |
| Tool loop | the model at every step | searches, reads, refines until it has enough |
| Several agents | a lead agent hands out subtasks | parallel research |

Choose the lowest degree that covers the measured failures. The same rule holds for [agents in general](../08-agents/advanced.en.md).

## Architectures

The survey by Singh et al. classifies agentic RAG systems; the main variants:

| Architecture | Idea |
|---|---|
| Single router agent | one agent chooses the source |
| Several agents | a coordinator hands retrieval to specialised agents that work in parallel |
| Hierarchy | the top tier splits the task and gathers the results of lower tiers |
| Corrective | results are graded, the query is refined, external search is added when something is missing |
| Adaptive | an estimate of question complexity picks no search, one pass or several |
| Graph-based | retrieval follows links in a knowledge graph alongside text |

## Studied methods

These papers show individual decisions of the loop in a measurable form.

| Method | Which decision | How it works |
|---|---|---|
| IRCoT (2022) | what to ask next | the model writes the next sentence of reasoning, and it becomes the query for the next search |
| FLARE (2023) | when to search | the model drafts the next sentence; if it has low-probability tokens, a query is built from it and the sentence is rewritten |
| Self-RAG (2023) | whether to search and whether the result is good | the model is trained to emit special self-assessment tokens |
| CRAG (2024) | what to do with a bad result | a lightweight evaluator sorts results into three cases |
| Adaptive-RAG (2024) | which strategy is needed | a classifier estimates question complexity |

### Self-RAG

The model produces four kinds of reflection tokens: `Retrieve` (is search needed), `IsRel` (is a fragment relevant), `IsSup` (is the statement supported by the fragment: fully, partially or not) and `IsUse` (usefulness of the answer from 1 to 5). The tokens are also used during generation to choose between candidate continuations. This is a way of **training** a model: getting similar behaviour with a prompt alone is a different, non-equivalent thing.

### CRAG

| Grade | Condition | Action |
|---|---|---|
| Correct | at least one document is above the upper threshold | keep the results, cutting out the irrelevant pieces |
| Incorrect | all documents are below the lower threshold | discard them and search the web |
| Ambiguous | all other cases | combine the refined internal and web knowledge |

The thresholds are chosen empirically for each dataset; someone else's cannot be reused. For a closed company help desk, web search as a fallback is often unacceptable: another internal source or a refusal takes its place.

### Adaptive-RAG

Three classes of questions: no search, one search step, several steps. In the authors' experiments this choice gave quality close to always using multi-step retrieval with noticeably less time per query. A practical takeaway without training a classifier: split the traffic with at least simple rules and measure both branches.

## Several agents and parallel search

Anthropic described a research system built as orchestrator and workers: a lead agent plans and starts subagents, each searches its own direction in its own context, and the lead gathers the results. Published points:

- on an internal evaluation the multi-agent variant beat a single agent by 90.2%;
- such a system used about 15 times more tokens than ordinary chat (a single agent about 4 times);
- effort is tied to complexity: a simple fact takes one agent and 3–10 tool calls, a comparison 2–4 subagents, complex research more than 10;
- the strategy "start with broad queries, then narrow" helps;
- the design fits poorly when everyone needs shared context or there are many dependencies.

These are the numbers of one system on one kind of task: they show orders of magnitude, not a norm.

## Evaluation

Grading the final answer is not enough: the loop can give the right answer for three times the money.

| Level | What to measure |
|---|---|
| Retrieval | was the needed fragment found (recall), share of noise ([module 07](../07-rag/advanced.en.md)) |
| Decisions | was the source chosen correctly, was a second search needed |
| Trajectory | number of steps, repeated and useless queries |
| Answer | correctness, support by sources, correct refusals |
| Resources | tokens, latency, cost per question |

The set of check questions is split by type: simple, compound, multi-step, without an answer in the corpus, needing no search. Compare with plain RAG **for each type**: an average hides that on simple questions the loop is only more expensive.

## Security

- Everything retrieved is data, not instructions. In a loop malicious text is more dangerous: it can steer the next query and tool call ([module 16](../16-security/basics.en.md)).
- Access rights are checked by the search tool for the user on whose behalf the request runs. The model must not choose whose documents it sees.
- Search tools should be read-only where possible. An agent that reads untrusted text, has access to secrets and can send data out can become a leak channel.

## Best practices

- Start with plain RAG and measurements.
- Return identifiers and sources from search so that the answer can be checked.
- Keep a digest of the findings in context, not every fragment of every step.
- Provide an explicit "not enough data" outcome.
- Record a trace: queries, sources, fragments, decisions, spend.

## Common mistakes

- ❌ One "search" tool for all sources → ✅ separate tools with clear descriptions.
- ❌ Repeating the same query after a failure → ✅ forbid repeats and change the source or wording.
- ❌ Asking the model to enforce access rights → ✅ a filter in the tool's code.

## Related materials

- Earlier: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Agentic RAG: A Survey (Singh et al.)](https://arxiv.org/abs/2501.09136)
- [Self-RAG (Asai et al.)](https://arxiv.org/abs/2310.11511)
- [Corrective Retrieval Augmented Generation (Yan et al.)](https://arxiv.org/abs/2401.15884)
- [Adaptive-RAG (Jeong et al.)](https://arxiv.org/abs/2403.14403)
- [Active Retrieval Augmented Generation, FLARE (Jiang et al.)](https://arxiv.org/abs/2305.06983)
- [IRCoT (Trivedi et al.)](https://arxiv.org/abs/2212.10509)
- [How we built our multi-agent research system — Anthropic](https://www.anthropic.com/engineering/multi-agent-research-system)

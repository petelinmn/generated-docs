---
title: "Context engineering"
lang: en
track: llm
kind: module
doc: overview
slug: 12-context-engineering
part: 2
levels: [1, 2, 3, 4]
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-28
---

# Context engineering

🌐 [Русский](overview.ru.md) · **English**

> Context engineering is deciding what exactly, in what order and in what volume goes into the model's window at each step.

## In short

A model sees only the contents of the context window ([module 01](../01-how-llms-work/overview.en.md)). **Context engineering** is managing those contents: a token budget among instructions, documents, history and examples; compressing long dialogues; an order of parts that benefits from **prompt caching**; removing duplicates and noise. The best context is not the largest but the most relevant.

## Key ideas

- **Budget:** the window is divided among parts, a part is reserved for the answer.
- **Priorities:** when space is short, the least important is sacrificed.
- **Compression:** old history is replaced by a summary.
- **Caching:** a stable beginning of a request costs less on repeat.
- **Order:** static first, changing last.
- **Relevance:** the extra is not neutral, it dilutes attention.
- **Measurement:** tokens and cost are logged.

## Minimal example

```python
def allocate(window, reserve_answer, parts):
    # parts: list of (name, tokens, priority); lower priority number is kept first
    budget = window - reserve_answer
    kept, dropped = [], []
    for name, tokens, _ in sorted(parts, key=lambda p: p[2]):
        if tokens <= budget:
            kept.append(name)
            budget -= tokens
        else:
            dropped.append(name)
    return kept, dropped, budget

parts = [("system", 200, 0), ("question", 50, 0), ("docs", 900, 1), ("history", 600, 2), ("examples", 300, 3)]
print(allocate(2000, 500, parts))
print(allocate(1000, 500, parts))
```

```text
(['system', 'question', 'docs', 'examples'], ['history'], 50)
(['system', 'question'], ['docs', 'history', 'examples'], 250)
```

With a window of 2000 and 500 reserved for the answer the history did not fit; with a window of 1000 only the system and the question remained. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Long dialogues and documents | budget and compression |
| The same beginning in many requests | prompt caching |
| A short one-off request | do not overcomplicate |

- ❌ Do not put "everything just in case" into the window.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | budget, priorities, history |
| [2. Advanced theory](advanced.en.md) | caching, compression, deduplication |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 12-context-engineering level 5` |
| 6. Tests | not created yet — `/learn llm 12-context-engineering level 6` |

## Related materials

- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [07 · RAG](../07-rag/overview.en.md), [08 · Agents](../08-agents/overview.en.md)
- In the Claude track: [Prompt caching](../../../claude/modules/05-prompt-caching/overview.en.md), [Long context](../../../claude/modules/13-long-context/overview.en.md)
- [Recipe: a chatbot with history](../../recipes/chat-with-history/overview.en.md)
- Next: [12a · Harness engineering](../12a-harness-engineering/overview.en.md), [08a · Agentic RAG](../08a-agentic-rag/overview.en.md)

---
title: "Context engineering: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Context engineering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/basics.en.md#the-context-window). The code was run on Python 3.15; the token counts in the examples are set by hand.

## What goes into the window

| Part | Feature |
|---|---|
| System instructions | stable, high priority |
| Tool definitions | stable, take tokens every request |
| Documents and search results | large, changing |
| History | grows with every turn |
| Examples | useful but costly |
| Reserve for the answer | mandatory |

## Budget and priorities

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

The parts are sorted by priority: system and question are always kept; then documents, history, examples. In the first run the history (600) did not fit, but the lower-priority examples (300) fit into the remainder. Decide whether that is acceptable: sometimes it is better to truncate than to skip entirely.

## History

History is the main source of growth. Options: keep the last N turns, compress old ones into a summary ([module 08](../08-agents/basics.en.md#memory)), move facts into external storage and pull them by search ([module 07](../07-rag/overview.en.md)).

## Common beginner mistakes

- ❌ Not leaving a reserve for the answer → ✅ subtract it from the window.
- ❌ Counting words, not tokens → ✅ use the provider's token counter.
- ❌ Accumulating history without limit → ✅ a trimming policy.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [11 · Local models](../11-local-models/overview.en.md)

## Sources

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)

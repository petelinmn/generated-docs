---
title: "Context engineering: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Context engineering: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Prompt caching

Providers may cache the **prefix** of a request: a repeat request with the same beginning is processed cheaper and faster. The gain exists only if the beginning matches verbatim, so stable parts go first and changing ones last:

```python
def common_prefix_len(a, b):
    n = 0
    for x, y in zip(a, b):
        if x != y:
            break
        n += 1
    return n

STATIC = ["system rules", "tool definitions", "reference doc"]

def build(dynamic, order):
    return STATIC + dynamic if order == "static-first" else dynamic + STATIC

r1, r2 = ["question one"], ["question two"]
print("static first:", common_prefix_len(build(r1, "static-first"), build(r2, "static-first")))
print("dynamic first:", common_prefix_len(build(r1, "dynamic-first"), build(r2, "dynamic-first")))
```

```text
static first: 3
dynamic first: 0
```

With the "static first" order the common prefix is 3 items, with "changing first" it is 0: the cache would not work. The conditions, prices and cache lifetimes depend on the provider ([caching in Claude](../../../claude/modules/05-prompt-caching/overview.en.md)).

## Compression and deduplication

Repeats in the history are noise. Simple deduplication removes duplicates by normalized text:

```python
def dedupe_messages(messages):
    seen, out = set(), []
    for m in messages:
        key = (m["role"], m["content"].strip().lower())
        if key not in seen:
            seen.add(key)
            out.append(m)
    return out

msgs = [{"role": "user", "content": "Hi"}, {"role": "user", "content": " hi "},
        {"role": "assistant", "content": "Hello"}, {"role": "user", "content": "Hi"}]
print(len(msgs), "->", len(dedupe_messages(msgs)))
```

```text
4 -> 2
```

Of four messages two remained; messages of different roles with the same text are not counted as duplicates. Compression through a summary loses detail ([module 08](../08-agents/expert.en.md#gotchas)): store important facts separately.

## Position in the context

Put the important at the beginning or the end ([Lost in the Middle](../01-how-llms-work/advanced.en.md#context-length-and-attention)); long documents before the question, instructions stable.

## Measurement

Log the number of input and output tokens per request, the cache hit rate, the share of the window taken by each part. That shows what eats the budget.

## Best practices

- Stable at the start, changing at the end.
- A reserve for the answer.
- A history trimming policy.
- Only relevant documents.

## Common mistakes

- ❌ A dynamic timestamp at the start of the prompt → ✅ at the end or removed.
- ❌ Summaries without checking losses → ✅ keep key facts.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
